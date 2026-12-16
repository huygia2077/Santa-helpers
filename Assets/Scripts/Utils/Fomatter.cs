using System.Globalization;
public class Fomatter
{

    public static string FromEnumToString(string enumToString)
    {
        if (string.IsNullOrWhiteSpace(enumToString))
            return string.Empty;

        string formatted = enumToString
            .Replace("__", "-")
            .Replace('_', ' ')
            .ToLower();
            
        TextInfo textInfo = CultureInfo.InvariantCulture.TextInfo;
        return textInfo.ToTitleCase(formatted);
    }
}