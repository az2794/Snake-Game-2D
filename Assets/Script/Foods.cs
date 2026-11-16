using UnityEngine;
using UnityEngine.Tilemaps;

// This class represents a single food item on the game grid
public class Foods
{
    // Stores the position of the food item in the game grid
    public Vector3Int position;

    // Stores the tile (visual representation) of the food
    public Tile tile;

    // Constructor that initializes the position and tile for the food item
    public Foods(Vector3Int position, Tile tile)
    {
        this.position = position; // Assigns the position to the food item
        this.tile = tile; // Assigns the tile (visual) to the food item
    }
}
