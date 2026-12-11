using UnityEngine;
using System.Collections.Generic;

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
}

