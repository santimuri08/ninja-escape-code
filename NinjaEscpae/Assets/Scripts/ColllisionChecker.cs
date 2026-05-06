using UnityEngine;
public class CollisionChecker : MonoBehaviour
{
    public static CollisionChecker instance;
    private int[] itemTiles = new int[]
    { 8, 11, 14, 23, 27, 33, 36, 41, 46 };
    void Awake()
    {
        instance = this;
    }
    public bool IsItemTile(int tileIndex)
    {
        foreach (int tile in itemTiles)
        {
            if (tile == tileIndex) return true;
        }
        return false;
    }
    public bool IsSafeTile(int tileIndex)
    {
        return IsItemTile(tileIndex);
    }
    public bool IsGuardOnTile(int tileIndex)
    {
        Guard[] allGuards = FindObjectsByType<Guard>
            (FindObjectsSortMode.None);
        foreach (Guard guard in allGuards)
        {
            if (guard.GetCurrentTile() == tileIndex)
                return true;
        }
        return false;
    }
}