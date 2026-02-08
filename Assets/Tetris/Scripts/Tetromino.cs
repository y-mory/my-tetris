using UnityEngine;

public class Tetromino : MonoBehaviour
{
    public TetrominoId Id { get; private set; }
    public Vector3Int Position { get; private set; }
    public int RotationIndex { get; private set; }
    public Transform[] Blocks { get; private set; }

    private Board board;
    private GameObject blockPrefab;

    public void Initialize(TetrominoId id, Board boardRef, GameObject blockPrefabRef)
    {
        Id = id;
        board = boardRef;
        blockPrefab = blockPrefabRef;
        RotationIndex = 0;
        CreateBlocks();
        UpdateBlocks();
    }

    public void SetPosition(Vector3Int position)
    {
        Position = position;
        UpdateBlocks();
    }

    public void Rotate(int direction)
    {
        RotationIndex = WrapRotation(RotationIndex + direction);
        UpdateBlocks();
    }

    public void SetRotation(int rotationIndex)
    {
        RotationIndex = WrapRotation(rotationIndex);
        UpdateBlocks();
    }

    private int WrapRotation(int rotationIndex)
    {
        if (rotationIndex < 0) return rotationIndex + 4;
        if (rotationIndex > 3) return rotationIndex - 4;
        return rotationIndex;
    }

    private void CreateBlocks()
    {
        Blocks = new Transform[4];
        for (int i = 0; i < Blocks.Length; i++)
        {
            var block = Instantiate(blockPrefab, transform);
            block.name = $"Block_{i}";
            Blocks[i] = block.transform;
        }
    }

    private void UpdateBlocks()
    {
        var cells = TetrominoData.GetCells(Id, RotationIndex);
        for (int i = 0; i < cells.Length; i++)
        {
            var cell = new Vector2Int(Position.x + cells[i].x, Position.y + cells[i].y);
            Blocks[i].position = board.CellToWorld(cell);
        }
    }
}
