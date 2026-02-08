using UnityEngine;

[CreateAssetMenu(menuName = "Tetris/Config")]
public class TetrisConfig : ScriptableObject
{
    [Header("Timing")]
    public float baseDropInterval = 0.8f;
    public float dropStep = 0.06f;
    public float minDropInterval = 0.08f;
    public float lockDelay = 0.5f;
    public float moveRepeatDelay = 0.15f;
    public float moveRepeatRate = 0.05f;
    public float softDropRepeatRate = 0.02f;

    [Header("Scoring")]
    public int singleLine = 100;
    public int doubleLine = 300;
    public int tripleLine = 500;
    public int tetrisLine = 800;

    [Header("Prefabs")]
    public GameObject blockPrefab;
}
