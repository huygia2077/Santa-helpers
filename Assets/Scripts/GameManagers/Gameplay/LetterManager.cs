using System.Collections.Generic;
using System.Text;
using Mirror;
using UnityEngine;

public class LetterManager : NetworkBehaviour
{
    public static LetterManager instance { get; private set; }

    [Header("Templates")]
    [SerializeField] private List<LetterTemplate> templates = new List<LetterTemplate>();
    [SerializeField] private int lettersPerBatch = 3;

    // Mỗi phần tử là 1 lá thư: "Văn bản UI|TOY:sns,COOKIE:DYNAMIC_VANI:DYNAMIC_SQUARE"
    public readonly SyncList<string> activeLetters = new SyncList<string>();

    private static readonly ItemName[] Flavors = { ItemName.DYNAMIC_CHOCOLATE, ItemName.DYNAMIC_VANI, ItemName.DYNAMIC_COFFEE };
    private static readonly ItemName[] Shapes = { ItemName.DYNAMIC_ROUND, ItemName.DYNAMIC_SQUARE, ItemName.DYNAMIC_HUMAN__SHAPED };

    private void Awake() => instance = this;

    private void Start()
    {
        // LoadTemplates();
    }

    #region 1. Khởi tạo & Đồng bộ UI

    private void LoadTemplates()
    {
        LetterTemplate[] loaded = Resources.LoadAll<LetterTemplate>("LetterTemplate");
        templates = new List<LetterTemplate>(loaded);

        if (templates.Count == 0)
        {
            Debug.LogWarning("Không tìm thấy LetterTemplate nào trong thư mục Resources/LetterTemplate!");
        }
    }

    #endregion

    #region 2. Điều phối tạo thư & Đẩy sang Dropper (Hàm lắp ghép)

    [Server]
    public void GenerateLetters()
    {
        if (templates == null || templates.Count == 0) return;

        activeLetters.Clear();
        if (OnlineUIManager.instance != null) OnlineUIManager.instance.ClearLettersUI();

        List<LetterTemplate> pool = new List<LetterTemplate>(templates);

        for (int i = 0; i < lettersPerBatch; i++)
        {
            LetterTemplate tpl = PickNextTemplate(pool);
            string letterData = BuildSingleLetter(tpl);
            activeLetters.Add(letterData);

            // Server tự Spawn UI lá thư và đồng bộ sang toàn bộ Client
            if (OnlineUIManager.instance != null)
            {
                OnlineUIManager.instance.AddLetterUI(ExtractUIText(letterData));
            }
        }

        lettersPerBatch += (lettersPerBatch < Config.maxLettersPerBatchPerPlayer*NetworkServer.connections.Count) ? 1 : 0;

        PushRequiredToysToDropper();
    }

    [Server]
    private void PushRequiredToysToDropper()
    {
        if (Dropper.instance == null) return;

        List<ToyObject> requiredToys = GetRequiredToys();
        string dropChain = BuildDropChain(requiredToys);

        if (!string.IsNullOrEmpty(dropChain))
        {
            Dropper.instance.PushDropChain(dropChain); // Đổi thành AddDropChain nếu hàm bên Dropper của bạn tên vậy
        }
    }

    private string BuildSingleLetter(LetterTemplate tpl)
    {
        string text = tpl.templateText;
        List<string> requiredCodes = new List<string>();

        text = PopulateToysInLetter(text, tpl.toySlotCount, requiredCodes);
        text = PopulateCookiesInLetter(text, tpl.cookieSlotCount, requiredCodes);

        return $"{text}|{string.Join(",", requiredCodes)}";
    }

    #endregion

    #region 3. Các hàm nhỏ xử lý từng phần nội dung thư

    private LetterTemplate PickNextTemplate(List<LetterTemplate> pool)
    {
        if (pool.Count == 0)
        {
            pool.AddRange(templates);
        }

        int randIdx = Random.Range(0, pool.Count);
        LetterTemplate chosen = pool[randIdx];
        pool.RemoveAt(randIdx);
        return chosen;
    }

    private string PopulateToysInLetter(string text, int slotCount, List<string> requiredCodes)
    {
        List<ToyObject> usedToys = new List<ToyObject>();

        for (int t = 0; t < slotCount; t++)
        {
            ToyObject toy = GetRandomToy(usedToys);
            if (toy == null) continue;

            usedToys.Add(toy);
            string display = $"{GetArticle(toy.toyNameString)} {toy.toyNameString}";
            text = text.Replace($"{{toy{t}}}", display);
            requiredCodes.Add($"TOY:{toy.code}");
        }

        return text;
    }

    private string PopulateCookiesInLetter(string text, int slotCount, List<string> requiredCodes)
    {
        List<string> usedKeys = new List<string>();

        for (int c = 0; c < slotCount; c++)
        {
            if (!TryPickUniqueCookieKey(usedKeys, out ItemName flavor, out ItemName shape, out string key))
            {
                continue;
            }

            int amount = Random.Range(1, Mathf.Max(1, Config.maxCookiePerRQM) + 1);
            string display = FormatCookieDisplay(flavor, shape, amount);
            text = text.Replace($"{{cookie{c}}}", display);

            for (int k = 0; k < amount; k++)
            {
                requiredCodes.Add($"COOKIE:{key}");
            }
        }

        return text;
    }

    private bool TryPickUniqueCookieKey(List<string> usedKeys, out ItemName flavor, out ItemName shape, out string key)
    {
        flavor = Flavors[Random.Range(0, Flavors.Length)];
        shape = Shapes[Random.Range(0, Shapes.Length)];
        key = $"{flavor}:{shape}";

        // Tránh lặp vô hạn nếu số slot vượt quá tổng tổ hợp Flavor x Shape
        int maxCombinations = Flavors.Length * Shapes.Length;
        int attempts = 0;
        while (usedKeys.Contains(key) && attempts < maxCombinations * 2)
        {
            flavor = Flavors[Random.Range(0, Flavors.Length)];
            shape = Shapes[Random.Range(0, Shapes.Length)];
            key = $"{flavor}:{shape}";
            attempts++;
        }

        if (usedKeys.Contains(key)) return false;

        usedKeys.Add(key);
        return true;
    }

    private string FormatCookieDisplay(ItemName flavor, ItemName shape, int amount)
    {
        string shapeStr = Formatter.FromEnumToString(shape.ToString().Replace("DYNAMIC_", ""));
        string flavorStr = Formatter.FromEnumToString(flavor.ToString().Replace("DYNAMIC_", ""));
        string label = $"{shapeStr} {flavorStr} cookie";

        return amount == 1 ? $"{GetArticle(label)} {label}" : $"{amount} {label}s";
    }

    private ToyObject GetRandomToy(List<ToyObject> excluded)
    {
        if (CraftingManager.instance == null) return null;
        var pool = CraftingManager.instance.craftGuide.FindAll(x => x != null && !excluded.Contains(x));
        return pool.Count > 0 ? pool[Random.Range(0, pool.Count)] : null;
    }

    private string GetArticle(string word)
    {
        if (string.IsNullOrEmpty(word)) return "a";
        char first = char.ToLowerInvariant(word[0]);
        return (first == 'a' || first == 'e' || first == 'i' || first == 'o' || first == 'u') ? "an" : "a";
    }

    #endregion

    #region 4. Truy xuất dữ liệu từ thư & Tạo DropChain

    public List<ToyObject> GetRequiredToys()
    {
        List<ToyObject> result = new List<ToyObject>();
        if (CraftingManager.instance == null) return result;

        foreach (string raw in activeLetters)
        {
            foreach (string entry in ExtractCodeEntries(raw))
            {
                if (!entry.StartsWith("TOY:")) continue;

                ToyObject toy = FindToyByCode(entry.Substring(4));
                if (toy != null) result.Add(toy);
            }
        }

        return result;
    }

    public string BuildDropChain(List<ToyObject> toys)
    {
        if (toys == null || toys.Count == 0) return string.Empty;

        StringBuilder sb = new StringBuilder();
        foreach (ToyObject toy in toys)
        {
            if (toy != null && !string.IsNullOrEmpty(toy.code))
            {
                sb.Append(toy.code);
            }
        }
        return sb.ToString();
    }

    private ToyObject FindToyByCode(string code)
    {
        return CraftingManager.instance.craftGuide.Find(t => t != null && t.code == code);
    }

    private string ExtractUIText(string rawLetter)
    {
        return rawLetter.Split('|')[0];
    }

    private string[] ExtractCodeEntries(string rawLetter)
    {
        string[] parts = rawLetter.Split('|');
        return parts.Length >= 2 ? parts[1].Split(',') : System.Array.Empty<string>();
    }

    #endregion

    #region 5. Kiểm tra & Giao hộp quà

    [Server]
    public bool TryDeliverGiftBox(GiftBox box)
    {
        if (box == null || !box.IsPackaged()) return false;

        string serializedBox = SerializeGiftBox(box);
        int matchedIndex = FindMatchingLetterIndex(serializedBox);

        if (matchedIndex < 0) return false;

        activeLetters.RemoveAt(matchedIndex);

        // Server tự Destroy UI lá thư tương ứng trên mọi Client
        if (OnlineUIManager.instance != null)
        {
            OnlineUIManager.instance.RemoveLetterUI(matchedIndex);
        }

        return true;
    }

    private string SerializeGiftBox(GiftBox box)
    {
        List<string> boxCodes = new List<string>();
        foreach (HoldableItem item in box.GetStoredItems())
        {
            if (item is CraftPiece piece)
                boxCodes.Add($"TOY:{piece.craftCode}");
            else if (item is Dough dough && dough.IsCooked() && !dough.IsOvercooked())
                boxCodes.Add($"COOKIE:{dough.GetFlavor()}:{dough.GetShape()}");
        }
        boxCodes.Sort();
        return string.Join(",", boxCodes);
    }

    private int FindMatchingLetterIndex(string serializedBox)
    {
        for (int i = 0; i < activeLetters.Count; i++)
        {
            List<string> letterCodes = new List<string>(ExtractCodeEntries(activeLetters[i]));
            if (letterCodes.Count == 0) continue;

            letterCodes.Sort();
            if (serializedBox == string.Join(",", letterCodes))
            {
                return i;
            }
        }
        return -1;
    }

    #endregion
}