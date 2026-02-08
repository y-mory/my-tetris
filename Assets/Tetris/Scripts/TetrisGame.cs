using UnityEngine;

public class TetrisGame : MonoBehaviour
{
    [Header("Scene Links")]
    public Board board;
    public Spawner spawner;
    public GhostPiece ghost;
    public PreviewRenderer nextPreview;
    public PreviewRenderer holdPreview;
    public UIController ui;
    public TetrisConfig config;

    private Tetromino activePiece;
    private HoldPiece holdPiece;

    private float dropTimer;
    private float lockTimer;
    private float leftRepeatTimer;
    private float rightRepeatTimer;
    private float downRepeatTimer;
    private bool leftHeld;
    private bool rightHeld;
    private bool downHeld;

    private int score;
    private int level = 1;
    private int lines;

    private void Start()
    {
        holdPiece = new HoldPiece();
        SpawnNext();
        UpdateUI();
    }

    private void Update()
    {
        if (activePiece == null) return;

        HandleInput();
        HandleAutoDrop();
    }

    private void HandleInput()
    {
        HandleDirectionalRepeat();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            TryRotate(-1);
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            HoldCurrent();
        }
    }

    private void HandleDirectionalRepeat()
    {
        bool leftDown = Input.GetKeyDown(KeyCode.LeftArrow);
        bool rightDown = Input.GetKeyDown(KeyCode.RightArrow);
        bool downDown = Input.GetKeyDown(KeyCode.DownArrow);

        if (leftDown)
        {
            leftHeld = true;
            leftRepeatTimer = 0f;
            TryMove(Vector2Int.left);
        }
        if (rightDown)
        {
            rightHeld = true;
            rightRepeatTimer = 0f;
            TryMove(Vector2Int.right);
        }
        if (downDown)
        {
            downHeld = true;
            downRepeatTimer = 0f;
            TryMove(Vector2Int.down);
        }

        if (Input.GetKeyUp(KeyCode.LeftArrow)) leftHeld = false;
        if (Input.GetKeyUp(KeyCode.RightArrow)) rightHeld = false;
        if (Input.GetKeyUp(KeyCode.DownArrow)) downHeld = false;

        if (leftHeld && !leftDown)
        {
            leftRepeatTimer += Time.deltaTime;
            if (leftRepeatTimer >= config.moveRepeatDelay)
            {
                float interval = config.moveRepeatRate;
                while (leftRepeatTimer >= config.moveRepeatDelay + interval)
                {
                    leftRepeatTimer -= interval;
                    if (!TryMove(Vector2Int.left)) break;
                }
            }
        }

        if (rightHeld && !rightDown)
        {
            rightRepeatTimer += Time.deltaTime;
            if (rightRepeatTimer >= config.moveRepeatDelay)
            {
                float interval = config.moveRepeatRate;
                while (rightRepeatTimer >= config.moveRepeatDelay + interval)
                {
                    rightRepeatTimer -= interval;
                    if (!TryMove(Vector2Int.right)) break;
                }
            }
        }

        if (downHeld && !downDown)
        {
            downRepeatTimer += Time.deltaTime;
            float interval = config.softDropRepeatRate;
            if (downRepeatTimer >= interval)
            {
                while (downRepeatTimer >= interval)
                {
                    downRepeatTimer -= interval;
                    if (!TryMove(Vector2Int.down)) break;
                }
            }
        }
    }

    private void HandleAutoDrop()
    {
        float interval = Mathf.Max(config.minDropInterval, config.baseDropInterval - (level - 1) * config.dropStep);
        dropTimer += Time.deltaTime;

        if (dropTimer >= interval)
        {
            dropTimer = 0f;
            if (!TryMove(Vector2Int.down))
            {
                lockTimer += interval;
                if (lockTimer >= config.lockDelay)
                {
                    LockPiece();
                }
            }
            else
            {
                lockTimer = 0f;
            }
        }
    }

    private void SpawnNext(TetrominoId? forcedId = null)
    {
        var id = forcedId ?? spawner.PopNext();
        var pieceObject = new GameObject("ActivePiece");
        activePiece = pieceObject.AddComponent<Tetromino>();
        activePiece.Initialize(id, board, config.blockPrefab);
        activePiece.SetPosition(spawner.spawnPosition);

        if (!board.IsValidPosition(activePiece, activePiece.Position, activePiece.RotationIndex))
        {
            Destroy(pieceObject);
            activePiece = null;
            return;
        }

        ghost.Initialize(id);
        ghost.UpdateGhost(activePiece, board);

        nextPreview.SetPiece(spawner.PeekNext());
        holdPreview.SetPiece(holdPiece.HeldId);
        holdPiece.ResetHold();
    }

    private bool TryMove(Vector2Int translation)
    {
        var newPos = activePiece.Position + new Vector3Int(translation.x, translation.y, 0);
        if (board.IsValidPosition(activePiece, newPos, activePiece.RotationIndex))
        {
            activePiece.SetPosition(newPos);
            ghost.UpdateGhost(activePiece, board);
            return true;
        }

        return false;
    }

    private void TryRotate(int direction)
    {
        int targetRotation = activePiece.RotationIndex + direction;
        if (board.IsValidPosition(activePiece, activePiece.Position, targetRotation))
        {
            activePiece.SetRotation(targetRotation);
            ghost.UpdateGhost(activePiece, board);
            return;
        }

        var kicks = new[]
        {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1),
        };

        foreach (var kick in kicks)
        {
            var kickedPos = activePiece.Position + new Vector3Int(kick.x, kick.y, 0);
            if (board.IsValidPosition(activePiece, kickedPos, targetRotation))
            {
                activePiece.SetRotation(targetRotation);
                activePiece.SetPosition(kickedPos);
                ghost.UpdateGhost(activePiece, board);
                return;
            }
        }
    }

    private void HardDrop()
    {
        while (TryMove(Vector2Int.down))
        {
        }
        LockPiece();
    }

    private void HoldCurrent()
    {
        if (!holdPiece.TryHold(activePiece.Id, out var swapped))
        {
            return;
        }

        Destroy(activePiece.gameObject);
        activePiece = null;

        if (swapped.HasValue)
        {
            SpawnNext(swapped.Value);
        }
        else
        {
            SpawnNext();
        }

        holdPreview.SetPiece(holdPiece.HeldId);
    }

    private void LockPiece()
    {
        board.Set(activePiece);
        Destroy(activePiece.gameObject);
        activePiece = null;

        int cleared = board.ClearLines();
        if (cleared > 0)
        {
            AddScore(cleared);
            lines += cleared;
            level = 1 + lines / 10;
        }

        SpawnNext();
        UpdateUI();
    }

    private void AddScore(int cleared)
    {
        switch (cleared)
        {
            case 1:
                score += config.singleLine * level;
                break;
            case 2:
                score += config.doubleLine * level;
                break;
            case 3:
                score += config.tripleLine * level;
                break;
            case 4:
                score += config.tetrisLine * level;
                break;
        }
    }

    private void UpdateUI()
    {
        if (ui != null)
        {
            ui.UpdateStats(score, level, lines);
        }
    }
}
