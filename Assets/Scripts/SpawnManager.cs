using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameConfig gameConfig;
    public List<Kid> allKids;          // Player های 01 تا 10 به ترتیب
    public Transform centerPoint;
    public List<Kid> activeKids = new List<Kid>();

    void Start()
    {
        activeKids = new List<Kid>(allKids);
        ArrangeKidsInCircle();

        foreach (Kid kid in allKids.OrderBy(k => Random.value).Take(gameConfig.initialGoldenShoesCount))
            kid.GiveGoldenShoes();
    }

    public void ArrangeKidsInCircle()
    {
        int count = activeKids.Count;
        for (int i = 0; i < count; i++)
        {
            float angle = i * (360f / count) * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * gameConfig.circleRadius;
            activeKids[i].transform.position = centerPoint.position + offset;
            activeKids[i].transform.rotation = Quaternion.LookRotation(-offset);
        }
    }

    public Kid GetLeftNeighbor(Kid kid) => Neighbor(kid, -1);
    public Kid GetRightNeighbor(Kid kid) => Neighbor(kid, 1);

    private Kid Neighbor(Kid kid, int step)
    {
        int i = activeKids.IndexOf(kid);
        if (i < 0 || activeKids.Count < 2) return null;
        return activeKids[(i + step + activeKids.Count) % activeKids.Count];
    }

    public void RebuildCircle()
    {
        activeKids.RemoveAll(k => k.isEliminated);
        ArrangeKidsInCircle();
    }
}
