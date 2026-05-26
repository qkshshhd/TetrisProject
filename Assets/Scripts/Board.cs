using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Board : MonoBehaviour
{
    public Tilemap boardTilemap;
    public Tilemap pieceTilemap;
    public Tilemap ghostTilemap;
    public Tilemap previewTilemap;
    public Tilemap holdTilemap;
    public TetrominoData[] tetrominoes;
    public Vector2Int boardSize = new Vector2Int(10, 20);
    public Vector2Int spawnPosition = new Vector2Int(3, 18);
    public Vector2Int previewPosition = new Vector2Int(1, 1);
    public Vector2Int holdPosition = new Vector2Int(1, 1);

    private Piece _activePiece;
    private TetrominoData[] _nextTetrominoes = new TetrominoData[3];
    private List<TetrominoData> _bag = new List<TetrominoData>();
    
    private TetrominoData _heldTetromino = null;
    private bool _canHold = true;        

    public RectInt Bounds => new RectInt(
        new Vector2Int(-boardSize.x / 2, -boardSize.y / 2),
        boardSize
        );
    
    void Awake()
    {
        _activePiece = GetComponent<Piece>();
        
        foreach (var tetromino in tetrominoes)
        {
            tetromino.Initialize();
        }
    }

    void Start()
    {
        for (var i = 0; i < 3; i++)
            _nextTetrominoes[i] = GetNextFromBag();
        SpawnPiece(); 
    }
    
    public void ResetBoard()
    {
        boardTilemap.ClearAllTiles();
        pieceTilemap.ClearAllTiles();
        ghostTilemap.ClearAllTiles();
        previewTilemap.ClearAllTiles();
        holdTilemap.ClearAllTiles();
        
        _heldTetromino = null;
        _canHold = true;

        _bag.Clear();
        for (var i = 0; i < 3; i++)
            _nextTetrominoes[i] = GetNextFromBag();

        SpawnPiece();
    }
    
    public void HoldPiece(Piece piece)
    {
        if (!_canHold) return;

        _canHold = false;
        
        ClearPiece(piece);
        ClearGhost();

        if (_heldTetromino == null)
        {
            _heldTetromino = piece.data;
            SpawnPiece();
        }
        else
        {
            var temp = piece.data;
            piece.Initialize(this, spawnPosition, _heldTetromino);
            _heldTetromino = temp;

            if (!IsValidPosition(piece, spawnPosition))
            {
                GameOver();
                return;
            }

            SetPiece(piece);
        }

        ShowHold();
    }
    private void ShowHold()
    {
        holdTilemap.ClearAllTiles();

        if (_heldTetromino == null) return;

        foreach (var cell in _heldTetromino.cells)
        {
            var tilePos = (Vector3Int)(cell + holdPosition);
            holdTilemap.SetTile(tilePos, _heldTetromino.tile);
        }
    }
    
    private TetrominoData GetNextFromBag()
    {
        if (_bag.Count == 0)
        {
            _bag.AddRange(tetrominoes);
            
            for (var i = _bag.Count - 1; i > 0; i--)
            {
                var j = Random.Range(0, i + 1);
                (_bag[i], _bag[j]) = (_bag[j], _bag[i]);
            }
        }

        var next = _bag[0];
        _bag.RemoveAt(0);
        return next;
    }

    public void SpawnPiece()
    {
        var tetromino = _nextTetrominoes[0];
        
        _nextTetrominoes[0] = _nextTetrominoes[1];
        _nextTetrominoes[1] = _nextTetrominoes[2];
        _nextTetrominoes[2] = GetNextFromBag();
        
        ShowPreview();

        _activePiece.Initialize(this, spawnPosition, tetromino);

        if (!IsValidPosition(_activePiece, spawnPosition))
        {
            GameOver();
            return;
        }

        SetPiece(_activePiece);
    }
    
    
    private void ShowPreview()
    {
        previewTilemap.ClearAllTiles();
        
        for (int i = 0; i < 3; i++)
        {
            var data = _nextTetrominoes[i];
            var offset = new Vector2Int(previewPosition.x, previewPosition.y - (i * 3));

            foreach (var cell in data.cells)
            {
                var tilePos = (Vector3Int)(cell + offset);
                previewTilemap.SetTile(tilePos, data.tile);
            }
        }
    }
    public void SetPiece(Piece piece)
    {
        foreach (var cell in piece.cells)
        {
            var tilePos = (Vector3Int)(cell + piece.position);
            pieceTilemap.SetTile(tilePos, piece.data.tile);
        }
    }

    public void ClearPiece(Piece piece)
    {
        foreach (var cell in piece.cells)
        {
            var tilePos = (Vector3Int)(cell + piece.position);
            pieceTilemap.SetTile(tilePos, null);
        }
    }

    public bool IsValidPosition(Piece piece, Vector2Int position)
    {
        var bounds = Bounds;
        
        Debug.Log($"Bounds: {bounds}, spawnPos: {position}, cells 개수: {piece.cells.Length}");
        
        foreach (var cell in piece.cells)
        {
            var tilePos = cell + position;

            if (!bounds.Contains(tilePos)) return false;

            if (boardTilemap.HasTile((Vector3Int)tilePos)) return false;
        }

        return true;
    }

    public void LockPiece(Piece piece)
    {
        _canHold = true;
        
        ClearPiece(piece);
        foreach (var cell in piece.cells)
        {
            var tilePos = (Vector3Int)(cell + piece.position);
            boardTilemap.SetTile(tilePos, piece.data.tile);
        }

        ClearLines();
        SpawnPiece();
    }

    private void ClearLines()
    {
        var bounds = Bounds;
        var linesCleared = 0;

        for (var row = bounds.yMin; row < bounds.yMax; row++)
        {
            if (IsLineFull(row))
            {
                ClearLine(row);
                linesCleared++;
                row--;
            }
        }
        if (linesCleared > 0)
            GameManager.Instance.AddScore(linesCleared);
    }

    private bool IsLineFull(int row)
    {
        var bounds = Bounds;
        for (var col = bounds.xMin; col < bounds.xMax; col++)
        {
            if (!boardTilemap.HasTile((Vector3Int)new Vector2Int(col, row))) return false;
        }

        return true;
    }

    private void ClearLine(int row)
    {
        var bounds = Bounds;

        for (var col = bounds.xMin; col < bounds.xMax; col++)
        {
            boardTilemap.SetTile(new Vector3Int(col, row, 0), null);
        }

        for (var r = row; r < bounds.yMax; r++)
        {
            for (var col = bounds.xMin; col < bounds.xMax; col++)
            {
                var tile = boardTilemap.GetTile(new Vector3Int(col, r + 1, 0));
                boardTilemap.SetTile(new Vector3Int(col, r, 0), tile);
            }
        }
    }
    private Vector2Int GetGhostPosition(Piece piece)
    {
        var ghostPos = piece.position;
        
        while (IsValidPosition(piece, ghostPos + Vector2Int.down))
        {
            ghostPos += Vector2Int.down;
        }

        return ghostPos;
    }
    
    public void SetGhost(Piece piece)
    {
        ClearGhost();

        var ghostPos = GetGhostPosition(piece);
        
        if (ghostPos == piece.position) return;

        foreach (var cell in piece.cells)
        {
            var tilePos = (Vector3Int)(cell + ghostPos);
            ghostTilemap.SetTile(tilePos, piece.data.ghostTile);
        }
    }

    public void ClearGhost()
    {
        ghostTilemap.ClearAllTiles();
    }

    private void GameOver()
    {
        boardTilemap.ClearAllTiles();
        previewTilemap.ClearAllTiles();
        holdTilemap.ClearAllTiles(); 
        _heldTetromino = null;      
        _canHold = true;             
        
        //애니메이션 넣는 것도 좋음
        GameManager.Instance.OnGameOver();
    }
}
