using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "Tetris/Tetromino Data")]
public class TetrominoData : ScriptableObject
{
    public Tile tile;
    public Tile ghostTile;
    public Tetromino type;        
    public Vector2Int[] cells;    

    [HideInInspector]
    public Vector2Int[,] wallKicks;
        
    public void Initialize()
    {
        cells = Tetrominoes.Cells[type];
        wallKicks = Tetrominoes.WallKicks[type];
    }
}

public enum Tetromino { I, J, L, O, S, T, Z }