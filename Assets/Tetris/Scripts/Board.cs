using UnityEngine;

public class Board : MonoBehaviour
{
    [Header("Board")]
    public int width = 10;
    public int height = 20;
    public Vector2Int origin = Vector2Int.zero;

    private Transform[,] grid;

    private void Awake()
    {
        grid = new Transform[width, height];
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        return transform.position + new Vector3(origin.x + cell.x, origin.y + cell.y, 0f);
    }

    public bool IsInside(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < width && cell.y >= 0 && cell.y < height;
    }

    public bool IsOccupied(Vector2Int cell)
    {
        if (!IsInside(cell)) return false;
        return grid[cell.x, cell.y] != null;
    }

    public bool IsValidPosition(Tetromino piece, Vector3Int position, int rotationIndex)
    {
        var cells = TetrominoData.GetCells(piece.Id, rotationIndex);
        foreach (var cell in cells)
        {
            var boardCell = new Vector2Int(position.x + cell.x, position.y + cell.y);
            if (!IsInside(boardCell))
            {
                return false;
            }

            if (IsOccupied(boardCell))
            {
                return false;
            }
        }

        return true;
    }

    public void Set(Tetromino piece)
    {
        if (piece == null || piece.Blocks == null)
        {
            return;
        }

        var cells = TetrominoData.GetCells(piece.Id, piece.RotationIndex);
        for (int i = 0; i < cells.Length; i++)
        {
            var boardCell = new Vector2Int(piece.Position.x + cells[i].x, piece.Position.y + cells[i].y);
            if (!IsInside(boardCell))
            {
                continue;
            }

            if (i >= piece.Blocks.Length)
            {
                continue;
            }

            var block = piece.Blocks[i];
            if (block == null)
            {
                continue;
            }

            block.SetParent(transform, true);
            grid[boardCell.x, boardCell.y] = block;
        }
    }

    public int ClearLines()
    {
        int cleared = 0;

        for (int y = 0; y < height; y++)
        {
            if (IsLineFull(y))
            {
                ClearLine(y);
                DropLinesAbove(y + 1);
                y--;
                cleared++;
            }
        }

        return cleared;
    }

    private bool IsLineFull(int y)
    {
        for (int x = 0; x < width; x++)
        {
            if (grid[x, y] == null)
            {
                return false;
            }
        }

        return true;
    }

    private void ClearLine(int y)
    {
        for (int x = 0; x < width; x++)
        {
            var block = grid[x, y];
            if (block != null)
            {
                Destroy(block.gameObject);
                grid[x, y] = null;
            }
        }
    }

    private void DropLinesAbove(int startY)
    {
        for (int y = startY; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var block = grid[x, y];
                if (block == null) continue;

                grid[x, y] = null;
                grid[x, y - 1] = block;
                block.position += Vector3.down;
            }
        }
    }
}
