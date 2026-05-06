using UnityEngine;
using System.Collections.Generic;
public class TrapManager : MonoBehaviour
{
    public static TrapManager instance;
    public GameObject caltropMarkerPrefab;
    public GameObject tripwireMarkerPrefab;
    private Dictionary<int, string> traps = new Dictionary<int, string>();
    private Dictionary<int, PlayerController> trapOwners = new Dictionary<int, PlayerController>();
    private Dictionary<int, GameObject> markers = new Dictionary<int, GameObject>();
    void Awake()
    {
        instance = this;
    }
    public void PlaceTrap(
        int tileIndex, string trapType, PlayerController owner)
    {
        if (traps.ContainsKey(tileIndex))
        {
            Debug.Log("Tile " + tileIndex +
                " already has a trap, skipping");
            return;
        }

        traps.Add(tileIndex, trapType);
        trapOwners.Add(tileIndex, owner);
        Debug.Log(trapType + " placed on tile " + tileIndex +
            " by " + (owner != null ? owner.name : "unknown"));
        GameObject prefab = null;
        if (trapType == "Caltrop") prefab = caltropMarkerPrefab;
        else if (trapType == "Tripwire") prefab = tripwireMarkerPrefab;
        if (prefab != null)
        {
            Vector3 pos = GameTiles.tilePositions[tileIndex];
            pos.z = -0.5f;
            GameObject marker = Instantiate(
                prefab, pos, Quaternion.identity);
            markers[tileIndex] = marker;
        }
        else
        {
            Debug.LogWarning(trapType +
                " marker not assigned in TrapManager " +
                "No visual marker will appear.");
        }
    }
    public bool HasTrap(int tileIndex)
    {
        return traps.ContainsKey(tileIndex);
    }
    public string GetTrapType(int tileIndex)
    {
        if (traps.ContainsKey(tileIndex))
            return traps[tileIndex];
        return "";
    }
    public void RemoveTrap(int tileIndex)
    {
        if (!traps.ContainsKey(tileIndex)) return;
        traps.Remove(tileIndex);
        trapOwners.Remove(tileIndex);
        Debug.Log("Trap removed from tile " + tileIndex);
        if (markers.ContainsKey(tileIndex))
        {
            if (markers[tileIndex] != null)
                Destroy(markers[tileIndex]);
            markers.Remove(tileIndex);
        }
    }
    public void RemoveAllTrapsByOwner(PlayerController owner)
    {
        if (owner == null) return;
        List<int> tilesToRemove = new List<int>();
        foreach (var kv in trapOwners)
            if (kv.Value == owner) tilesToRemove.Add(kv.Key);
        foreach (int tile in tilesToRemove)
            RemoveTrap(tile);
        if (tilesToRemove.Count > 0)
            Debug.Log("Removed " + tilesToRemove.Count +
                " traps placed by " + owner.name);
    }
    public void ClearAll()
    {
        foreach (var kv in markers)
            if (kv.Value != null) Destroy(kv.Value);
        int count = traps.Count;
        traps.Clear();
        trapOwners.Clear();
        markers.Clear();
        if (count > 0)
            Debug.Log("Cleared all " + count + " traps from board");
    }
}