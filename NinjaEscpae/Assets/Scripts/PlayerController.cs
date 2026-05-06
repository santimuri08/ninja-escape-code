using UnityEngine;
using System.Collections.Generic;
public class PlayerController : MonoBehaviour
{
    public int currentTile = 0;
    public List<string> inventory = new List<string>();
    public bool skipNextTurn = false;
    public float playerOffsetX = 0f;
    public float playerOffsetY = 0f;
    void Update()
    {
        Transform body = transform.Find("Body");
        Transform head = transform.Find("Head");

        float bob = Mathf.Sin(Time.time * 3f) * 0.03f;

        if (body != null)
            body.localPosition = new Vector3(0, bob, 0);
        if (head != null)
            head.localPosition = new Vector3(0, 0.3f + bob, 0);
    }
    public void SetPositionForTile(int tileIndex)
    {
        Vector3 pos = GameTiles.tilePositions[tileIndex];
        pos.x += playerOffsetX;
        pos.y += playerOffsetY;
        pos.z = -1;
        transform.position = pos;
    }
    public void MoveToTile(int tileIndex)
    {
        currentTile = tileIndex;
        SetPositionForTile(tileIndex);
    }
    public void AddItem(string itemName)
    {
        inventory.Add(itemName);
        Debug.Log(gameObject.name + " received: " + itemName);
    }
    public bool HasItem(string itemName)
    {
        return inventory.Contains(itemName);
    }
    public int CountItem(string itemName)
    {
        int count = 0;
        foreach (string item in inventory)
            if (item == itemName) count++;
        return count;
    }
    public void RemoveItem(string itemName)
    {
        inventory.Remove(itemName);
        Debug.Log(gameObject.name + " used: " + itemName);
    }
    public void ResetToStart()
    {
        currentTile = 0;
        SetPositionForTile(0);
        Debug.Log(gameObject.name +
            "Player got caught. Reset to Tile 0");
    }
    public string GetInventoryText()
    {
        if (inventory.Count == 0) return "No items";
        return string.Join(", ", inventory);
    }
}