using System.Collections.Generic;
using UnityEngine;

public enum TetrominoId
{
    I, O, T, S, Z, J, L
}

public static class TetrominoData
{
    private static readonly Dictionary<TetrominoId, Vector2Int[][]> Cells = new()
    {
        {
            TetrominoId.I,
            new[]
            {
                new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(2, 0) },
                new[] { new Vector2Int(1, -1), new Vector2Int(1, 0), new Vector2Int(1, 1), new Vector2Int(1, 2) },
                new[] { new Vector2Int(-1, 1), new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(2, 1) },
                new[] { new Vector2Int(0, -1), new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(0, 2) },
            }
        },
        {
            TetrominoId.O,
            new[]
            {
                new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
                new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
                new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
                new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
            }
        },
        {
            TetrominoId.T,
            new[]
            {
                new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1) },
                new[] { new Vector2Int(0, -1), new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(1, 0) },
                new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, -1) },
                new[] { new Vector2Int(0, -1), new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(-1, 0) },
            }
        },
        {
            TetrominoId.S,
            new[]
            {
                new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-1, 1), new Vector2Int(0, 1) },
                new[] { new Vector2Int(0, -1), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, 1) },
                new[] { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-1, 1), new Vector2Int(0, 1) },
                new[] { new Vector2Int(0, -1), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, 1) },
            }
        },
        {
            TetrominoId.Z,
            new[]
            {
                new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
                new[] { new Vector2Int(1, -1), new Vector2Int(1, 0), new Vector2Int(0, 0), new Vector2Int(0, 1) },
                new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
                new[] { new Vector2Int(1, -1), new Vector2Int(1, 0), new Vector2Int(0, 0), new Vector2Int(0, 1) },
            }
        },
        {
            TetrominoId.J,
            new[]
            {
                new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-1, 1) },
                new[] { new Vector2Int(0, -1), new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(1, 1) },
                new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, -1) },
                new[] { new Vector2Int(0, -1), new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(-1, -1) },
            }
        },
        {
            TetrominoId.L,
            new[]
            {
                new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(1, 1) },
                new[] { new Vector2Int(0, -1), new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(1, -1) },
                new[] { new Vector2Int(-1, 0), new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(-1, -1) },
                new[] { new Vector2Int(0, -1), new Vector2Int(0, 0), new Vector2Int(0, 1), new Vector2Int(-1, 1) },
            }
        }
    };

    private static readonly Dictionary<TetrominoId, Color> Colors = new()
    {
        { TetrominoId.I, new Color(0.3f, 0.9f, 0.9f) },
        { TetrominoId.O, new Color(0.95f, 0.85f, 0.2f) },
        { TetrominoId.T, new Color(0.7f, 0.4f, 0.9f) },
        { TetrominoId.S, new Color(0.4f, 0.9f, 0.4f) },
        { TetrominoId.Z, new Color(0.9f, 0.3f, 0.3f) },
        { TetrominoId.J, new Color(0.3f, 0.4f, 0.9f) },
        { TetrominoId.L, new Color(0.95f, 0.6f, 0.2f) },
    };

    public static Vector2Int[] GetCells(TetrominoId id, int rotationIndex)
    {
        var rotations = Cells[id];
        return rotations[Mathf.Abs(rotationIndex) % 4];
    }

    public static Color GetColor(TetrominoId id)
    {
        return Colors[id];
    }

    public static TetrominoId[] AllIds => new[]
    {
        TetrominoId.I, TetrominoId.O, TetrominoId.T, TetrominoId.S, TetrominoId.Z, TetrominoId.J, TetrominoId.L
    };
}
