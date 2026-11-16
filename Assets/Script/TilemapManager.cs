using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapManager : MonoBehaviour
{
    // Singleton instance of the TilemapManager
    public static TilemapManager Instance { get; private set; }

    // References to the different Tilemaps used in the game (background, player, food, and enemy)
    [SerializeField]
    private Tilemap backundTilemap;
    [SerializeField]
    private Tilemap playerTilemap;
    [SerializeField]
    private Tilemap foodTilemap;
    [SerializeField]
    private Tilemap enemyTilemap;

    // The tile that will be drawn on the tilemap (for the background grid)
    [SerializeField]
    private TileBase tile;

    // Initial grid size (width and height of 15x15)
    private int gridWidth = 15;
    private int gridHeight = 15;

    // Called when the script instance is being loaded
    private void Awake()
    {
        // Setup the singleton pattern for this class
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // Center all the tilemaps at the start of the game
        CenterTilemap(backundTilemap);
        CenterTilemap(playerTilemap);
        CenterTilemap(foodTilemap);
        CenterTilemap(enemyTilemap);

        // Draw the initial tilemap (background grid)
        DrawTilemap();
    }

    // Method to center a tilemap in the game view
    public void CenterTilemap(Tilemap tilemap)
    {
        // Calculate the center position for the grid and apply it to the tilemap's transform
        Vector3 centerPosition = new Vector3(-(gridWidth / 2f), -(gridHeight / 2f), 0);
        tilemap.transform.position = centerPosition;
    }

    // Method to draw the background tilemap by filling it with tiles
    void DrawTilemap()
    {
        // Loop through the grid width and height to place tiles in each position
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                // Create a tile position and set the tile in the background tilemap
                Vector3Int tilePosition = new Vector3Int(x, y, 0);
                backundTilemap.SetTile(tilePosition, tile);
            }
        }
    }

    // Method to increase the size of the grid (used when the player eats food)
    public void IncreaseGridSize(int amount)
    {
        // Increase both width and height by the specified amount
        gridWidth += amount;
        gridHeight += amount;

        // Clear the existing tiles and redraw the tilemap with the new size
        backundTilemap.ClearAllTiles();
        CenterTilemap(backundTilemap);
        CenterTilemap(playerTilemap);
        CenterTilemap(foodTilemap);
        CenterTilemap(enemyTilemap);
        DrawTilemap();
    }
}
