using UnityEngine;
using System.Collections.Generic;
public class Config
{

    // Sử dụng để mã hóa dữ liệu XOR
    public static string privateKey   = "Huy&Lowns-Santa's Helpers-2026";

    // File setting của game sẽ lưu trong đây
    public static string settingPackFileName = "setting.dat";


    // GAME CONFIG
    // Bowl
    public static int maxStirTimes = 10;
    // Tray 
    public static Color doughColor = new Color(1,0.5f,0,1);
    // Oven
    public static float cookingCooldown = 10;
    public static float overcookPoint = -5;

    // Letters
    public static int maxCookiePerRQM = 3;
    public static int maxLettersPerBatchPerPlayer = 3;

    // Timer
    public static float timePerLetter = 30;
    public static float timePerLetterReducingPerPlayer = 5;

    // Statistic
    public static int maxPoint = 1000;

}