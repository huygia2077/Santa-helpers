using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class CraftingManager : MonoBehaviour
{
    public static CraftingManager instance { get; private set; }
    void Awake()
    {
        instance = this;
    }

    public List<ToyObject> craftGuide = new List<ToyObject>();

    public ToyObject GetToyFromCode(string code)
    {
        foreach(ToyObject toy in craftGuide)
        {
            if(toy.code.Equals(code))
            {
                return toy;
            }
        }
        return null;
    }

    public string GenerateDropChainCode(List<ToyObject> currentToys)
    {
        string code = "";
        foreach(ToyObject toy in currentToys)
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

