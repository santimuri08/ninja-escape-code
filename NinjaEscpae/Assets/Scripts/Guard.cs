using UnityEngine;
public class Guard : MonoBehaviour
{
    public int[] patrolPath;
    public int currentPathIndex = 0;
    private bool goingForward = true;
    public float guardOffsetX = 0f;
    public float guardOffsetY = 0f;
    void Start()
    {
        if (patrolPath == null || patrolPath.Length == 0)
        {
            Debug.LogError(gameObject.name + "Guard will not move");
            return;
        }
        for (int i = 0; i < patrolPath.Length; i++)
        {
            if (patrolPath[i] < 0 ||
                patrolPath[i] >= GameTiles.tilePositions.Length)
            {
                Debug.LogError(gameObject.name +
                    "patrolPath[" + i + "] = " + patrolPath[i] +(GameTiles.tilePositions.Length - 1) + ")");
                return;
            }
        }
        if (currentPathIndex < 0 ||
            currentPathIndex >= patrolPath.Length)
            currentPathIndex = 0;
        SnapToCurrentTile();
        Debug.Log(gameObject.name + " patrol initialized at tile " + patrolPath[currentPathIndex] + "(path length " + patrolPath.Length + ")");
    }
    public int GetCurrentTile()
    {
        if (patrolPath == null || patrolPath.Length == 0) return -1;
        return patrolPath[currentPathIndex];
    }
    public void ResetToStart()
    {
        if (patrolPath == null || patrolPath.Length == 0) return;
        currentPathIndex = 0;
        goingForward = true;
        SnapToCurrentTile();
    }
    public int PeekNextTile()
    {
        return PeekTileAfterN(1);
    }
    public int PeekTileAfterN(int steps)
    {
        if (patrolPath == null || patrolPath.Length == 0) return -1;
        if (patrolPath.Length == 1)
            return patrolPath[currentPathIndex];
        if (steps <= 0) return patrolPath[currentPathIndex];
        int simIndex = currentPathIndex;
        bool simForward = goingForward;

        for (int i = 0; i < steps; i++)
        {
            if (patrolPath.Length == 4)
            {
                simIndex++;
                if (simIndex >= patrolPath.Length) simIndex = 0;
            }
            else
            {
                if (simForward)
                {
                    if (simIndex >= patrolPath.Length - 1)
                    {
                        simForward = false;
                        simIndex--;
                    }
                    else simIndex++;
                }
                else
                {
                    if (simIndex <= 0)
                    {
                        simForward = true;
                        simIndex++;
                    }
                    else simIndex--;
                }
            }
        }
        return patrolPath[simIndex];
    }
    public void MoveOneStep()
    {
        if (patrolPath == null || patrolPath.Length == 0) return;
        if (patrolPath.Length == 1)
        {
            SnapToCurrentTile();
            return;
        }
        if (patrolPath.Length == 4)
        {
            currentPathIndex++;
            if (currentPathIndex >= patrolPath.Length)
                currentPathIndex = 0;
        }
        else
        {
            if (goingForward)
            {
                if (currentPathIndex >= patrolPath.Length - 1)
                {
                    goingForward = false;
                    currentPathIndex--;
                }
                else
                {
                    currentPathIndex++;
                }
            }
            else
            {
                if (currentPathIndex <= 0)
                {
                    goingForward = true;
                    currentPathIndex++;
                }
                else
                {
                    currentPathIndex--;
                }
            }
        }
        SnapToCurrentTile();
    }
    private void SnapToCurrentTile()
    {
        if (patrolPath == null || patrolPath.Length == 0) return;
        if (currentPathIndex < 0 ||
            currentPathIndex >= patrolPath.Length) return;

        int tileIdx = patrolPath[currentPathIndex];
        if (tileIdx < 0 ||
            tileIdx >= GameTiles.tilePositions.Length) return;

        Vector3 pos = GameTiles.tilePositions[tileIdx];
        pos.x += guardOffsetX;
        pos.y += guardOffsetY;
        pos.z = -1;
        transform.position = pos;
    }
}