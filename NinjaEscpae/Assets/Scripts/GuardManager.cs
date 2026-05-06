using UnityEngine;
using System.Collections.Generic;
public class GuardManager : MonoBehaviour
{
    public static GuardManager instance;

    public Guard guard1;
    public Guard guard2;
    public Guard guard3;
    public Guard guard4;
    public GameObject nextStepArrowPrefab;
    private List<GameObject> activeArrows = new List<GameObject>();
    private int roundCount = 0;
    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        RefreshNextStepArrows();
    }
    public void MoveAllGuards()
    {
        roundCount++;
        bool doubleMove;
        StepEachGuardOnce();
        RefreshNextStepArrows();
        if (doubleMove)
        {
            StepEachGuardOnce();
            RefreshNextStepArrows();
            Debug.Log("Round " + roundCount +
                " guards moved twice!");
        }
        else
        {
            Debug.Log("Round " + roundCount +
                " guards moved once");
        }
    }
    void StepEachGuardOnce()
    {
        if (guard1 != null) guard1.MoveOneStep();
        if (guard2 != null) guard2.MoveOneStep();
        if (guard3 != null) guard3.MoveOneStep();
        if (guard4 != null) guard4.MoveOneStep();
    }
    public void RefreshNextStepArrows()
    {
        foreach (GameObject arrow in activeArrows)
            if (arrow != null) Destroy(arrow);
        activeArrows.Clear();
        if (nextStepArrowPrefab == null) return;
        int upcomingRound = roundCount + 1;
        bool nextIsDoubleMove = (upcomingRound % 3 == 0);
        int stepsToShow = nextIsDoubleMove ? 2 : 1;

        SpawnArrowsFor(guard1, stepsToShow);
        SpawnArrowsFor(guard2, stepsToShow);
        SpawnArrowsFor(guard3, stepsToShow);
        SpawnArrowsFor(guard4, stepsToShow);
    }
    void SpawnArrowsFor(Guard guard, int stepsToShow)
    {
        if (guard == null) return;
        if (!guard.gameObject.activeSelf) return;
        int fromTile = guard.GetCurrentTile();
        for (int step = 1; step <= stepsToShow; step++)
        {
            int toTile = guard.PeekTileAfterN(step);
            if (toTile < 0 ||
                toTile >= GameTiles.tilePositions.Length) break;
            SpawnSingleArrow(fromTile, toTile);
            fromTile = toTile;
        }
    }
    void SpawnSingleArrow(int fromTile, int toTile)
    {
        if (fromTile < 0 ||
            fromTile >= GameTiles.tilePositions.Length) return;
        if (toTile < 0 ||
            toTile >= GameTiles.tilePositions.Length) return;
        Vector3 fromPos = GameTiles.tilePositions[fromTile];
        Vector3 toPos = GameTiles.tilePositions[toTile];
        float dx = toPos.x - fromPos.x;
        float dy = toPos.y - fromPos.y;
        float rotZ = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
        if (Mathf.Approximately(dx, 0f) &&
            Mathf.Approximately(dy, 0f))
            rotZ = 0f;
        Vector3 pos = toPos;
        pos.z = -0.4f;
        Quaternion rot = Quaternion.Euler(0, 0, rotZ);
        GameObject arrow = Instantiate(
            nextStepArrowPrefab, pos, rot);
        activeArrows.Add(arrow);
    }
    public void ResetRoundCounter()
    {
        roundCount = 0;
        RefreshNextStepArrows();
    }
    public void ResetAllGuards()
    {
        ResetGuard(guard1);
        ResetGuard(guard2);
        ResetGuard(guard3);
        ResetGuard(guard4);
        RefreshNextStepArrows();
    }
    void ResetGuard(Guard g)
    {
        if (g == null) return;
        g.gameObject.SetActive(true);
        g.ResetToStart();
    }
}