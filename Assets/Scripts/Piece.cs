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
        this.board = board;
        this.position = position;
        this.data = data;
        this.rotationIndex = 0;
        
        cells = new Vector2Int[data.cells.Length];
        Array.Copy(data.cells, cells, data.cells.Length);
        
        _fallCoroutine = StartCoroutine(FallRoutine());
    }

    private bool TryMove(Vector2Int direction)
    {
        var newPos = position + direction;
        if (!board.IsValidPosition(this, newPos)) return false;
        
        board.ClearPiece(this);
        position = newPos;
        board.SetPiece(this);
        return true;
    }
    private IEnumerator FallRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f / _fallSpeed);

            if (TryMove(Vector2Int.down)) continue;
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
        
    }

    private void HardDrop()
    {
        StopAllCoroutines();
        while (TryMove(Vector2Int.down)) { }

        board.LockPiece(this);
    }

    public void Rotate(int direction)
    {
        var originalRotation = rotationIndex;
        rotationIndex = (rotationIndex + direction + 4) % 4;
        
        
    }

    private void ApplyRotation(int direction)
    {
    }


}