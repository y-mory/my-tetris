using UnityEngine;

public class GhostPiece : MonoBehaviour
{
    public GameObject blockPrefab;
    public Color ghostColor = new Color(0.45f, 0.9f, 0.95f, 0.35f);

    private Transform[] blocks;

    public void Initialize(TetrominoId id)
    {
        if (blocks == null || blocks.Length == 0)
        {
            blocks = new Transform[4];
            for (int i = 0; i < blocks.Length; i++)
            {
                var block = Instantiate(blockPrefab, transform);
                block.name = $"GhostBlock_{i}";
                var renderer = block.GetComponent<SpriteRenderer>();
                if (renderer != null)
                {
                    renderer.color = ghostColor;
                }
                blocks[i] = block.transform;
            }
        }
        UpdateColor();
    }

    public void UpdateGhost(Tetromino active, Board board)
    {
        UpdateColor();

        int rotationIndex = active.RotationIndex;
        var position = active.Position;
        while (board.IsValidPosition(active, position + Vector3Int.down, rotationIndex))
        {
            position += Vector3Int.down;
        }

        var cells = TetrominoData.GetCells(active.Id, rotationIndex);
        for (int i = 0; i < cells.Length; i++)
        {
            var cell = new Vector2Int(position.x + cells[i].x, position.y + cells[i].y);
            blocks[i].position = board.CellToWorld(cell);
        }
    }

    private void UpdateColor()
    {
        if (blocks == null) return;
        foreach (var block in blocks)
        {
            var renderer = block.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.color = ghostColor;
            }
        }
    }
}
