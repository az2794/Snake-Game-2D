using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerSnakeController : MonoBehaviour
{
    // Singleton instance to access the player's snake controller globally
    public static PlayerSnakeController Instance { get; private set; }

    // References to various Tilemaps used in the game
    [SerializeField]
    private Tilemap playerSnakeTilemap;
    [SerializeField]
    private Tilemap backgroundTilemap;
    [SerializeField]
    private Tilemap foodTilemap;

    // Tiles for snake body, head, and food
    [SerializeField]
    private Tile foodTile;
    [SerializeField]
    private Tile snakeBodyTile;
    [SerializeField]
    private Tile snakeHeadTileUp;
    [SerializeField]
    private Tile snakeHeadTileDown;
    [SerializeField]
    private Tile snakeHeadTileLeft;
    [SerializeField]
    private Tile snakeHeadTileRight;

    // Initial starting position of the snake's head
    private Vector3Int initialPosition = new Vector3Int(6, 4, 0);

    // Time delay between snake movements
    private float moveDelay = 0.25f;

    // List to keep track of all snake segments
    private List<SnakeSegment> snakeSegments = new List<SnakeSegment>();

    // The direction the snake is currently moving
    private Vector3Int direction = Vector3Int.right;
    // Timer to track when the snake should move next
    private float moveTimer;

    // Unity's Awake method to handle singleton pattern and initialization
    private void Awake()
    {
        // Ensure that only one instance of the snake controller exists
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);  // Destroy duplicate instance
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        CreateSnake();  // Initialize the snake with its starting segments
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();  // Handle player input for snake movement

        // Move the snake based on a timer (move every 'moveDelay' seconds)
        moveTimer += Time.deltaTime;
        if (moveTimer >= moveDelay)
        {
            MoveSnake();
            moveTimer = 0f;
        }
    }

    // Creates the initial 3-segment snake
    void CreateSnake()
    {
        // Add the snake's head at the initial position and set the appropriate tile
        snakeSegments.Add(new SnakeSegment(initialPosition, snakeHeadTileRight));
        playerSnakeTilemap.SetTile(initialPosition, snakeHeadTileRight);

        // Add two body segments behind the head
        snakeSegments.Add(new SnakeSegment(initialPosition + new Vector3Int(-1, 0, 0), snakeBodyTile));
        playerSnakeTilemap.SetTile(initialPosition + new Vector3Int(-1, 0, 0), snakeBodyTile);

        snakeSegments.Add(new SnakeSegment(initialPosition + new Vector3Int(-2, 0, 0), snakeBodyTile));
        playerSnakeTilemap.SetTile(initialPosition + new Vector3Int(-2, 0, 0), snakeBodyTile);
    }

    // Handles player input to change the snake's direction
    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            // Prevent the snake from turning directly into its own body
            if (direction != Vector3Int.down)
                direction = Vector3Int.up;
            snakeSegments[0].tile = snakeHeadTileUp;  // Update the snake head tile to face up
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (direction != Vector3Int.up)
                direction = Vector3Int.down;
            snakeSegments[0].tile = snakeHeadTileDown;  // Update the snake head tile to face down
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (direction != Vector3Int.right)
                direction = Vector3Int.left;
            snakeSegments[0].tile = snakeHeadTileLeft;  // Update the snake head tile to face left
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (direction != Vector3Int.left)
                direction = Vector3Int.right;
            snakeSegments[0].tile = snakeHeadTileRight;  // Update the snake head tile to face right
        }
    }

    // Moves the snake based on its current direction
    void MoveSnake()
    {
        // Calculate the new position for the snake's head
        Vector3Int newHeadPosition = snakeSegments[0].position + direction;

        // Move the body segments to follow the segment ahead of them
        for (int i = snakeSegments.Count - 1; i > 0; i--)
        {
            snakeSegments[i].position = snakeSegments[i - 1].position;
        }

        // Move the head to the new position
        snakeSegments[0].position = newHeadPosition;

        // Update the tilemap to reflect the new snake position
        UpdateTilemap();
    }

    // Updates the tilemap to reflect the current position of the snake
    void UpdateTilemap()
    {
        // Clear the tilemap before redrawing the snake
        playerSnakeTilemap.ClearAllTiles();

        // Set the tiles for each snake segment
        foreach (var segment in snakeSegments)
        {
            playerSnakeTilemap.SetTile(segment.position, segment.tile);
        }
    }

    // Returns the list of snake segments
    public List<SnakeSegment> GetSnakeSegments()
    {
        return snakeSegments;
    }


    // Adds a new segment to the snake's body when it grows
    public void GrowSnake()
    {
        // Create a new segment behind the last segment of the snake
        SnakeSegment newSegment = new SnakeSegment(snakeSegments[snakeSegments.Count - 1].position - direction, snakeBodyTile);
        playerSnakeTilemap.SetTile(newSegment.position, newSegment.tile);

        // Add the new segment to the snake's segment list
        snakeSegments.Add(newSegment);
    }
}
