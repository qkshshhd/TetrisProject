using Unity.VisualScripting;
using UnityEditor.ShaderGraph;
using UnityEditor.ShortcutManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using FixedUpdate = UnityEngine.PlayerLoop.FixedUpdate;

public class Board : MonoBehaviour
{
    public Tilemap boardTilemap;
    public Tilemap pieceTilemap;
    public Tilemap ghostTilemap;
    public TetrominoData[] tetrominoes;
    public Vector2Int boardSize = new Vector2Int(10, 20);
    public Vector2Int spawnPosition = new Vector2Int(3, 18);

    private Piece _activePiece;

    public RectInt Bounds => new RectInt(
        new Vector2Int(-boardSize.x / 2, -boardSize.y / 2),
        boardSize
        );

    void Awake()
    {
        _activePiece = GetComponent<Piece>();
    }

    void Start()
    {
        SpawnPiece();
    }

    public void SpawnPiece()
    {
        var random = Random.Range(0, tetrominoes.Length);
        var tetromino = tetrominoes[random];
        
        _activePiece.Initialize(this, spawnPosition, tetromino);
        
        if (!IsValidPosition(_activePiece, spawnPosition))
        {
            GameOver();
            return;
        }

        SetPiece(_activePiece);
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
        RectInt bounds = Bounds;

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
        foreach (var cell in piece.cells)
        {
            var tilePos = (Vector3Int)(cell + piece.position);
            boardTilemap.SetTile(tilePos, null);
        }

        ClearLines();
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
            }
        }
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

    private void GameOver()
    {
        boardTilemap.ClearAllTiles();
        
        //애니메이션 넣는 것도 좋음
        //todo 그리고 게임 매니저한테 끝났다고 하기
    }
}
