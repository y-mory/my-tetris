using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class TetrisSetupWizard
{
    private const string BasePath = "Assets/Tetris";
    private const string ArtPath = BasePath + "/Art";
    private const string PrefabPath = BasePath + "/Prefabs";
    private const string ScenePath = BasePath + "/Tetris.unity";
    private const string TexturePath = ArtPath + "/white.png";
    private const string SolidTexturePath = ArtPath + "/solid.png";
    private const string BlockPrefabPath = PrefabPath + "/Block.prefab";
    private const string ConfigPath = BasePath + "/TetrisConfig.asset";
    private static readonly Color BlockFillColor = new Color(0.45f, 0.9f, 0.95f, 1f);
    private static readonly Color PlayfieldFillColor = new Color(0.08f, 0.14f, 0.18f, 1f);
    private static readonly Color PlayfieldBorderColor = new Color(0.55f, 0.88f, 0.98f, 1f);

    [MenuItem("Tetris/Setup Scene")]
    public static void SetupScene()
    {
        EnsureFolders();
        var sprite = EnsureSprite();
        var solidSprite = EnsureSolidSprite();
        var blockPrefab = EnsureBlockPrefab(sprite);
        var config = EnsureConfig(blockPrefab);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camera = CreateCamera();
        var board = CreateBoard();
        CreateBoardFrame(board, solidSprite);
        var spawner = CreateSpawner();
        var ghost = CreateGhost(blockPrefab);
        var nextPreview = CreatePreview("NextPreview", blockPrefab, new Vector3(12f, 14f, 0f));
        var holdPreview = CreatePreview("HoldPreview", blockPrefab, new Vector3(12f, 9f, 0f));
        var ui = CreateUI();

        var gameObject = new GameObject("TetrisGame");
        var game = gameObject.AddComponent<TetrisGame>();
        game.board = board;
        game.spawner = spawner;
        game.ghost = ghost;
        game.nextPreview = nextPreview;
        game.holdPreview = holdPreview;
        game.ui = ui;
        game.config = config;

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void EnsureFolders()
    {
        if (!AssetDatabase.IsValidFolder(BasePath))
        {
            AssetDatabase.CreateFolder("Assets", "Tetris");
        }
        if (!AssetDatabase.IsValidFolder(ArtPath))
        {
            AssetDatabase.CreateFolder(BasePath, "Art");
        }
        if (!AssetDatabase.IsValidFolder(PrefabPath))
        {
            AssetDatabase.CreateFolder(BasePath, "Prefabs");
        }
    }

    private static Sprite EnsureSprite()
    {
        const int size = 16;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        var border = new Color32(15, 30, 38, 255);
        var fill = new Color32(255, 255, 255, 255);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool isBorder = x == 0 || y == 0 || x == size - 1 || y == size - 1;
                texture.SetPixel(x, y, isBorder ? border : fill);
            }
        }
        texture.Apply();
        File.WriteAllBytes(TexturePath, texture.EncodeToPNG());

        AssetDatabase.Refresh();
        var importer = AssetImporter.GetAtPath(TexturePath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 16f;
            importer.filterMode = FilterMode.Point;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(TexturePath);
    }

    private static GameObject EnsureBlockPrefab(Sprite sprite)
    {
        var block = new GameObject("Block");
        var renderer = block.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = 2;
        renderer.color = BlockFillColor;

        var prefab = PrefabUtility.SaveAsPrefabAsset(block, BlockPrefabPath);
        Object.DestroyImmediate(block);
        return prefab;
    }

    private static Sprite EnsureSolidSprite()
    {
        var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        File.WriteAllBytes(SolidTexturePath, texture.EncodeToPNG());

        AssetDatabase.Refresh();
        var importer = AssetImporter.GetAtPath(SolidTexturePath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 1f;
            importer.filterMode = FilterMode.Point;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(SolidTexturePath);
    }

    private static TetrisConfig EnsureConfig(GameObject blockPrefab)
    {
        var config = AssetDatabase.LoadAssetAtPath<TetrisConfig>(ConfigPath);
        if (config == null)
        {
            config = ScriptableObject.CreateInstance<TetrisConfig>();
            AssetDatabase.CreateAsset(config, ConfigPath);
        }

        config.blockPrefab = blockPrefab;
        EditorUtility.SetDirty(config);
        return config;
    }

    private static Camera CreateCamera()
    {
        var cameraObject = new GameObject("Main Camera");
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 11f;
        camera.transform.position = new Vector3(4.5f, 9.5f, -10f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.08f, 0.08f, 0.1f);
        cameraObject.tag = "MainCamera";
        return camera;
    }

    private static Board CreateBoard()
    {
        var boardObject = new GameObject("Board");
        var board = boardObject.AddComponent<Board>();
        board.width = 10;
        board.height = 20;
        board.origin = Vector2Int.zero;
        return board;
    }

    private static Spawner CreateSpawner()
    {
        var spawnerObject = new GameObject("Spawner");
        var spawner = spawnerObject.AddComponent<Spawner>();
        spawner.spawnPosition = new Vector3Int(4, 18, 0);
        return spawner;
    }

    private static void CreateBoardFrame(Board board, Sprite solidSprite)
    {
        var frameRoot = new GameObject("BoardFrame");
        const float thickness = 0.2f;

        float left = board.transform.position.x + board.origin.x - 0.5f;
        float right = left + board.width;
        float bottom = board.transform.position.y + board.origin.y - 0.5f;
        float top = bottom + board.height;
        float centerX = (left + right) * 0.5f;
        float centerY = (bottom + top) * 0.5f;

        CreateRect("PlayfieldBackground", frameRoot.transform, solidSprite, new Vector3(centerX, centerY, 0f), new Vector2(board.width, board.height), PlayfieldFillColor, 0);
        CreateRect("BorderLeft", frameRoot.transform, solidSprite, new Vector3(left - thickness * 0.5f, centerY, 0f), new Vector2(thickness, board.height + thickness), PlayfieldBorderColor, 1);
        CreateRect("BorderRight", frameRoot.transform, solidSprite, new Vector3(right + thickness * 0.5f, centerY, 0f), new Vector2(thickness, board.height + thickness), PlayfieldBorderColor, 1);
        CreateRect("BorderBottom", frameRoot.transform, solidSprite, new Vector3(centerX, bottom - thickness * 0.5f, 0f), new Vector2(board.width + thickness * 2f, thickness), PlayfieldBorderColor, 1);
    }

    private static void CreateRect(string name, Transform parent, Sprite sprite, Vector3 position, Vector2 scale, Color color, int order)
    {
        var element = new GameObject(name);
        element.transform.SetParent(parent);
        element.transform.position = position;
        element.transform.localScale = new Vector3(scale.x, scale.y, 1f);

        var renderer = element.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = order;
    }

    private static GhostPiece CreateGhost(GameObject blockPrefab)
    {
        var ghostObject = new GameObject("Ghost");
        var ghost = ghostObject.AddComponent<GhostPiece>();
        ghost.blockPrefab = blockPrefab;
        return ghost;
    }

    private static PreviewRenderer CreatePreview(string name, GameObject blockPrefab, Vector3 position)
    {
        var previewObject = new GameObject(name);
        previewObject.transform.position = position;
        previewObject.transform.localScale = Vector3.one * 0.8f;
        var preview = previewObject.AddComponent<PreviewRenderer>();
        preview.blockPrefab = blockPrefab;
        return preview;
    }

    private static UIController CreateUI()
    {
        var canvasObject = new GameObject("UI");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        var ui = canvasObject.AddComponent<UIController>();

        ui.scoreText = CreateText("ScoreText", canvas.transform, new Vector2(0.85f, 0.85f), "SCORE\n0");
        ui.levelText = CreateText("LevelText", canvas.transform, new Vector2(0.85f, 0.7f), "LEVEL\n1");
        ui.linesText = CreateText("LinesText", canvas.transform, new Vector2(0.85f, 0.55f), "LINES\n0");

        return ui;
    }

    private static Text CreateText(string name, Transform parent, Vector2 anchor, string text)
    {
        var textObject = new GameObject(name);
        textObject.transform.SetParent(parent);
        var uiText = textObject.AddComponent<Text>();
        uiText.text = text;
        uiText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        uiText.fontSize = 24;
        uiText.alignment = TextAnchor.MiddleCenter;
        uiText.color = Color.white;

        var rect = uiText.rectTransform;
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(160f, 80f);
        rect.anchoredPosition = Vector2.zero;

        return uiText;
    }
}
