using UnityEngine;

[CreateAssetMenu(menuName = "Crafting/ToyObject")]
public class ToyObject : ScriptableObject
{
    public string toyNameString => Formatter.FromEnumToString(toyName.ToString());
    public string code;
    public ToyName toyName;
    public Sprite sprite;
    public Color color;
}
