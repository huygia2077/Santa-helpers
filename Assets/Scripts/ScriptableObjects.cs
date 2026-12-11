using UnityEngine;

[CreateAssetMenu(menuName = "Crafting/ToyObject")]
public class ToyObject : ScriptableObject
{
    public string code;
    public ToyName toyName;
    public Sprite sprite;
    public Color color;
}
