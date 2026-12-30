using System.Globalization;
using UnityEngine;

public class Formatter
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

    public static string FloatToTimer(float timerValue)
    {
        int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(timerValue));
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        return $"{minutes:00}:{seconds:00}";
    }
}