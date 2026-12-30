using UnityEngine;
using System.Collections.Generic;

public class CraftingManager : MonoBehaviour
{
    public static CraftingManager instance { get; private set; }
    
    public List<ToyObject> craftGuide = new List<ToyObject>();

    void Awake()
    {
        instance = this;
        LoadToyObjects();
    }

    private void LoadToyObjects()
    {
        craftGuide.Clear();

        ToyObject[] level2Toys = Resources.LoadAll<ToyObject>("ToyObject/Level 2");
        ToyObject[] level3Toys = Resources.LoadAll<ToyObject>("ToyObject/Level 3");

        craftGuide.AddRange(level2Toys);
        craftGuide.AddRange(level3Toys);
    }

    public ToyObject GetToyFromCode(string code)
    {
        foreach (ToyObject toy in craftGuide)
        {
            if (toy.code.Equals(code))
            {
                return toy;
            }
        }
        return null;
    }

    public string GenerateDropChainCode(List<ToyObject> currentToys)
    {
        string code = "";
        foreach (ToyObject toy in currentToys)
        {
            code += toy.code;
        }
        return code;
    }

    public List<ToyObject> GenerateToyList(int count)
    {
        List<ToyObject> result = new List<ToyObject>();

        if (craftGuide == null || craftGuide.Count == 0 || count <= 0)
            return result;

        for (int i = 0; i < count; i++)
        {
            int randomIndex = Random.Range(0, craftGuide.Count);
            result.Add(craftGuide[randomIndex]);
        }

        return result;
    }
}
