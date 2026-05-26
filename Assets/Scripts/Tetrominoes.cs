using UnityEngine;
using System.Collections.Generic;

public static class Tetrominoes
{

    public static readonly Dictionary<Tetromino, Vector2Int[]> Cells = new Dictionary<Tetromino, Vector2Int[]>
    {
        { Tetromino.I, new[] { new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(2,0) } },
        { Tetromino.J, new[] { new Vector2Int(-1,1), new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0) } },
        { Tetromino.L, new[] { new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(1,1) } },
        { Tetromino.O, new[] { new Vector2Int(0,1),  new Vector2Int(1,1), new Vector2Int(0,0), new Vector2Int(1,0) } },
        { Tetromino.S, new[] { new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(0,1), new Vector2Int(1,1) } },
        { Tetromino.T, new[] { new Vector2Int(-1,0), new Vector2Int(0,0), new Vector2Int(1,0), new Vector2Int(0,1) } },
        { Tetromino.Z, new[] { new Vector2Int(-1,1), new Vector2Int(0,1), new Vector2Int(0,0), new Vector2Int(1,0) } },
    };


    private static readonly Vector2Int[,] WallKicksJLSTZ = {
        // 0→1
        { new(0,0), new(-1,0), new(-1,1), new(0,-2), new(-1,-2) },
        // 1→0
        { new(0,0), new(1,0),  new(1,-1), new(0,2),  new(1,2)  },
        // 1→2
        { new(0,0), new(1,0),  new(1,-1), new(0,2),  new(1,2)  },
        // 2→1
        { new(0,0), new(-1,0), new(-1,1), new(0,-2), new(-1,-2) },
        // 2→3
        { new(0,0), new(1,0),  new(1,1),  new(0,-2), new(1,-2) },
        // 3→2
        { new(0,0), new(-1,0), new(-1,-1), new(0,2), new(-1,2) },
        // 3→0
        { new(0,0), new(-1,0), new(-1,-1), new(0,2), new(-1,2) },
        // 0→3
        { new(0,0), new(1,0),  new(1,1),  new(0,-2), new(1,-2) },
    };

    private static readonly Vector2Int[,] WallKicksI = {
        // 0→1
        { new(0,0), new(-2,0), new(1,0),  new(-2,-1), new(1,2)  },
        // 1→0
        { new(0,0), new(2,0),  new(-1,0), new(2,1),   new(-1,-2) },
        // 1→2
        { new(0,0), new(-1,0), new(2,0),  new(-1,2),  new(2,-1) },
        // 2→1
        { new(0,0), new(1,0),  new(-2,0), new(1,-2),  new(-2,1) },
        // 2→3
        { new(0,0), new(2,0),  new(-1,0), new(2,1),   new(-1,-2) },
        // 3→2
        { new(0,0), new(-2,0), new(1,0),  new(-2,-1), new(1,2)  },
        // 3→0
        { new(0,0), new(1,0),  new(-2,0), new(1,-2),  new(-2,1) },
        // 0→3
        { new(0,0), new(-1,0), new(2,0),  new(-1,2),  new(2,-1) },
    };

    private static readonly Vector2Int[,] WallKicksO = {
        { new(0,0), new(0,0), new(0,0), new(0,0), new(0,0) },
        { new(0,0), new(0,0), new(0,0), new(0,0), new(0,0) },
        { new(0,0), new(0,0), new(0,0), new(0,0), new(0,0) },
        { new(0,0), new(0,0), new(0,0), new(0,0), new(0,0) },
        { new(0,0), new(0,0), new(0,0), new(0,0), new(0,0) },
        { new(0,0), new(0,0), new(0,0), new(0,0), new(0,0) },
        { new(0,0), new(0,0), new(0,0), new(0,0), new(0,0) },
        { new(0,0), new(0,0), new(0,0), new(0,0), new(0,0) },
    };

    public static readonly Dictionary<Tetromino, Vector2Int[,]> WallKicks = new Dictionary<Tetromino, Vector2Int[,]>
    {
        { Tetromino.I, WallKicksI    },
        { Tetromino.J, WallKicksJLSTZ },
        { Tetromino.L, WallKicksJLSTZ },
        { Tetromino.O, WallKicksO    },
        { Tetromino.S, WallKicksJLSTZ },
        { Tetromino.T, WallKicksJLSTZ },
        { Tetromino.Z, WallKicksJLSTZ },
    };
}