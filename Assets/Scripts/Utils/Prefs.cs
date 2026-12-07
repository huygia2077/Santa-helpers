using UnityEngine;

public static class Prefs
{
    public static void SetString(PKey key, string value)
    {
        PlayerPrefs.SetString(key.ToString(), value);
        PlayerPrefs.Save();
    }

    public static string GetString(PKey key, string defaultValue = "")
    {
        return PlayerPrefs.GetString(key.ToString(), defaultValue);
    }

    public static void SetFloat(PKey key, float value)
    {
        PlayerPrefs.SetFloat(key.ToString(), value);
        PlayerPrefs.Save();
    }

    public static float GetFloat(PKey key, float defaultValue = 1f)
    {
        return PlayerPrefs.GetFloat(key.ToString(), defaultValue);
    }

    public static bool HasKey(PKey key)
    {
        return PlayerPrefs.HasKey(key.ToString());
    }
}