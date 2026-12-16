using UnityEngine;

[CreateAssetMenu(fileName = "NewLetterTemplate", menuName = "Santa Helpers/Letter Template")]
public class LetterTemplate : ScriptableObject
{
    [TextArea(3, 6)]
    public string templateText = "Dear Santa, this Christmas I want {toy0} and {cookie0}!";
    
    public int toySlotCount = 1;
    public int cookieSlotCount = 1;
}
