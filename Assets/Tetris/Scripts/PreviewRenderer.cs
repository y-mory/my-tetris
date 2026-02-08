using UnityEngine;

public class PreviewRenderer : MonoBehaviour
{
    public GameObject blockPrefab;

    private Transform[] blocks;

    private void Awake()
    {
        blocks = new Transform[4];
        for (int i = 0; i < blocks.Length; i++)
        {
            var block = Instantiate(blockPrefab, transform);
            block.name = $"PreviewBlock_{i}";
            blocks[i] = block.transform;
        }
    }

    public void SetPiece(TetrominoId? id)
    {
        if (id == null)
        {
            for (int i = 0; i < blocks.Length; i++)
            {
                blocks[i].gameObject.SetActive(false);
            }
            return;
        }

        var pieceId = id.Value;
        var cells = TetrominoData.GetCells(pieceId, 0);

        var min = new Vector2Int(int.MaxValue, int.MaxValue);
        var max = new Vector2Int(int.MinValue, int.MinValue);
        foreach (var cell in cells)
        {
            min = Vector2Int.Min(min, cell);
            max = Vector2Int.Max(max, cell);
        }

        var size = max - min;
        var offset = new Vector2(-(min.x + size.x / 2f), -(min.y + size.y / 2f));

        for (int i = 0; i < blocks.Length; i++)
        {
            var cell = cells[i];
            blocks[i].localPosition = new Vector3(cell.x + offset.x, cell.y + offset.y, 0f);
            blocks[i].gameObject.SetActive(true);
        }
    }
}
