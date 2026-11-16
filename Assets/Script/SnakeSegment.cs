using UnityEngine;
using UnityEngine.Tilemaps;

// This class represents a single segment of the snake (either the head or a body part)
public class SnakeSegment
{
    // Stores the position of the snake segment in the game grid
    public Vector3Int position;

    // Stores the tile (visual representation) of this snake segment
    public Tile tile;

    // Constructor that initializes the position and tile for the snake segment
    public SnakeSegment(Vector3Int position, Tile tile)
    {
        this.position = position; // Assigns the position to the segment
        this.tile = tile; // Assigns the tile (visual) to the segment
    }
}
