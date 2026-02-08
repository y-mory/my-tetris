using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Vector3Int spawnPosition = new Vector3Int(4, 18, 0);

    private readonly Queue<TetrominoId> queue = new();
    private System.Random rng;

    private void Awake()
    {
        rng = new System.Random();
        RefillBag();
        RefillBag();
    }

    public TetrominoId PeekNext()
    {
        if (queue.Count == 0)
        {
            RefillBag();
        }

        return queue.Peek();
    }

    public TetrominoId PopNext()
    {
        if (queue.Count == 0)
        {
            RefillBag();
        }

        var id = queue.Dequeue();
        if (queue.Count < 7)
        {
            RefillBag();
        }
        return id;
    }

    private void RefillBag()
    {
        var list = new List<TetrominoId>(TetrominoData.AllIds);
        for (int i = 0; i < list.Count; i++)
        {
            int swapIndex = rng.Next(i, list.Count);
            (list[i], list[swapIndex]) = (list[swapIndex], list[i]);
        }

        foreach (var id in list)
        {
            queue.Enqueue(id);
        }
    }
}
