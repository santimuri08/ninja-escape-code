using UnityEngine;
using System.Collections.Generic;
public class ItemSystem : MonoBehaviour
{
    public static ItemSystem instance;
    private static readonly HashSet<string> escapeItems = new HashSet<string>
        {
            "Smoke Bomb",
            "Katana Strike",
            "Grappling Hook",
            "Shinobi Dash",
        };
    private static readonly HashSet<string> trapItems =
        new HashSet<string>
        {
            "Caltrop",
            "Tripwire",
        };
    void Awake()
    {
        instance = this;
    }
    private string[] escapeItemNames = new string[]
    {
        "Smoke Bomb",
        "Katana Strike",
        "Grappling Hook",
        "Shinobi Dash",
    };
    private string[] trapItemNames = new string[]
    {
        "Caltrop",
        "Tripwire",
    };
    public string GetRandomItem()
    {
        if (Random.value < 0.65f)
            return escapeItemNames[
                Random.Range(0, escapeItemNames.Length)];
        return trapItemNames[
            Random.Range(0, trapItemNames.Length)];
    }
    public string[] GetTwoRandomItemChoices()
    {
        string first = GetRandomItem();
        string second = GetRandomItem();
        int attempts = 0;
        while (second == first && attempts < 10)
        {
            second = GetRandomItem();
            attempts++;
        }
        if (second == first)
        {
            foreach (string e in escapeItemNames)
                if (e != first) { second = e; break; }
            if (second == first)
                foreach (string t in trapItemNames)
                    if (t != first) { second = t; break; }
        }
        return new string[] { first, second };
    }

    public string GetRandomStartItem()
    {
        string[] startItems = new string[]
        {
            "Smoke Bomb",
            "Shinobi Dash"
        };
        return startItems[Random.Range(0, startItems.Length)];
    }

    public string GetRandomStartTrap()
    {
        string[] startTraps = new string[]
        {
            "Caltrop",
            "Tripwire"
        };
        return startTraps[Random.Range(0, startTraps.Length)];
    }
    public static bool IsEscapeItem(string itemName)
    {
        return escapeItems.Contains(itemName);
    }
    public static bool IsTrapItem(string itemName)
    {
        return trapItems.Contains(itemName);
    }
}