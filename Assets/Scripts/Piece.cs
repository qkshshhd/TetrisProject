using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Piece : MonoBehaviour
{
    public Board board;
    public TetrominoData data;
    public Vector2Int[] cells;
    public Vector2Int position;
    public int rotationIndex;
    
    private const float LockDelay = 0.5f;
    private float _fallSpeed = 1f;

    private Coroutine _fallCoroutine;
    private Coroutine _lockCoroutine;

    public void Initialize(Board board, Vector2Int position, TetrominoData data)
    {
        if (_fallCoroutine != null) StopCoroutine(_fallCoroutine);
        if (_lockCoroutine != null) StopCoroutine(_lockCoroutine);
    
        this.board = board;
        this.position = position;
        this.data = data;
        this.rotationIndex = 0;
    
        cells = new Vector2Int[data.cells.Length];
        Array.Copy(data.cells, cells, data.cells.Length);
    
        _fallCoroutine = StartCoroutine(FallRoutine());
    }
    private void Update()
    {
        if (board == null) return;
        board.ClearGhost();
        
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            board.ClearPiece(this);
            TryMoveAndResetLock(Vector2Int.left);
            board.SetPiece(this);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            board.ClearPiece(this);
            TryMoveAndResetLock(Vector2Int.right);
            board.SetPiece(this);
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            board.ClearPiece(this);
            TryMoveAndResetLock(Vector2Int.down);
            board.SetPiece(this);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            board.ClearPiece(this);
            TryRotateAndResetLock(1);
            board.SetPiece(this);
        }
        else if (Input.GetKeyDown(KeyCode.Z))
        {
            board.ClearPiece(this);
            TryRotateAndResetLock(-1);
            board.SetPiece(this);
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            HardDrop();
        }
        if (Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.LeftShift))
        {
            board.HoldPiece(this);
            return; 
        }
        board.SetGhost(this);
    }

    private bool TryMove(Vector2Int direction)
    {
        var newPos = position + direction;
        if (!board.IsValidPosition(this, newPos)) return false;
        position = newPos;
        return true;
    }
    private IEnumerator FallRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f / _fallSpeed);
            
            board.ClearPiece(this);        
            if (TryMove(Vector2Int.down))  
            {
                board.SetPiece(this);      
                continue;
            }
            board.SetPiece(this);
            StartLockDown();
            yield break;
        }
    }

    private void StartLockDown()
    {
        if (_lockCoroutine != null)
        {
            StopCoroutine(_lockCoroutine);
        }

        _lockCoroutine = StartCoroutine(LockRoutine());
    }

    private IEnumerator LockRoutine()
    {
        yield return new WaitForSeconds(LockDelay);
        board.LockPiece(this);
    }

    private bool CanMoveDown() => board.IsValidPosition(this, position + Vector2Int.down);
    

    private void TryMoveAndResetLock(Vector2Int dir)
    {
        if (!TryMove(dir)) return;

        if (!CanMoveDown())
        {
            StartLockDown();
        }
    }

    private void TryRotateAndResetLock(int dir)
    {
        Rotate(dir);
        if(!CanMoveDown())
            StartLockDown();
    }

    private void HardDrop()
    {
        StopAllCoroutines();
    
        board.ClearPiece(this);
        while (TryMove(Vector2Int.down)) { } 
    
        board.LockPiece(this);
    }

    public void Rotate(int direction)
    {
        var originalRotation = rotationIndex;
        rotationIndex = (rotationIndex + direction + 4) % 4;
        
        ApplyRotation(direction);

        if (!TestWallKicks(rotationIndex, direction))
        {
            rotationIndex = originalRotation;
            ApplyRotation(-direction);
        }
    }

    private void ApplyRotation(int direction)
    {
        for (var i = 0; i < cells.Length; i++)
        {
            float x = cells[i].x;
            float y = cells[i].y;

            if (direction > 0) cells[i] = new Vector2Int(Mathf.RoundToInt(y), Mathf.RoundToInt(-x));
            else cells[i] = new Vector2Int(Mathf.RoundToInt(-y), Mathf.RoundToInt(x));
        }
    }

    private bool TestWallKicks(int rotationIndex, int direction)
    {
        int kickIndex = GetWallKickIndex(rotationIndex, direction);

        for (var i = 0; i < data.wallKicks.GetLength(1); i++)
        {
            var translation = data.wallKicks[kickIndex, i];
            if (TryMove(translation)) return true;
        }

        return false;
    }

    private int GetWallKickIndex(int rotationIndex, int direction)
    {
        var kickIndex = rotationIndex * 2;
        if (direction < 0) kickIndex--;
        return Mathf.Abs(kickIndex % data.wallKicks.GetLength(0));
    }

}