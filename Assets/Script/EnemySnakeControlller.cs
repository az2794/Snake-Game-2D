using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// Controller class for the enemy snake that moves autonomously
public class EnemySnakeControlller : MonoBehaviour
{
    // Singleton instance of the EnemySnakeControlller
    public static EnemySnakeControlller Instance { get; private set; }

    // Serialized Tilemap references and tiles for the snake's body and head
    [SerializeField]
    private Tilemap enemySnakeTilemap;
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

    // List to store all segments of the enemy snake
    private List<SnakeSegment> snakeSegments = new List<SnakeSegment>();

    // Direction the snake is moving (starts moving to the right)
    private Vector3Int direction = Vector3Int.right;

    // Initial position of the snake in the grid
    private Vector3Int initialPosition = new Vector3Int(6, 11, 0);

    // Snake movement delay and timer to control movement speed
    private float moveDelay = 0.25f;
    private float moveTimer;

    private void Awake()
    {
        // Initialize the singleton instance
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Create the enemy snake at the start of the game
        CreateEnemySnake();
    }

    void Update()
    {
        // Update the move timer
        moveTimer += Time.deltaTime;

        // Move the enemy snake based on the timer
        if (moveTimer >= moveDelay)
        {
            MoveEnemySnake();
            moveTimer = 0f;
        }
    }

    // Creates the initial snake with a head and two body segments
    void CreateEnemySnake()
    {
        // Add head segment
        snakeSegments.Add(new SnakeSegment(initialPosition, snakeHeadTileRight));
        enemySnakeTilemap.SetTile(initialPosition, snakeHeadTileRight);

        // Add body segments
        snakeSegments.Add(new SnakeSegment(initialPosition + new Vector3Int(-1, 0, 0), snakeBodyTile));
        enemySnakeTilemap.SetTile(initialPosition + new Vector3Int(-1, 0, 0), snakeBodyTile);

        snakeSegments.Add(new SnakeSegment(initialPosition + new Vector3Int(-2, 0, 0), snakeBodyTile));
        enemySnakeTilemap.SetTile(initialPosition + new Vector3Int(-2, 0, 0), snakeBodyTile);
    }

    // Handles moving the enemy snake toward the nearest food
    void MoveEnemySnake()
    {
        // Get the list of food items from the game handler
        List<Foods> foods = GameHandler.Instance.GetFoodsList();

        // Find the closest food item
        Vector3Int closestFoodPosition = FindClosestFood(foods);

        // Calculate the new head position based on the current direction
        Vector3Int newHeadPosition = snakeSegments[0].position + direction;

        // Determine the direction towards the closest food
        int gridwith = GameHandler.Instance.GetGridwith();
        direction = GetDirectionToFood(closestFoodPosition, gridwith);

        // Update the head direction tile based on movement direction
        SnakeHeadDirection();

        // Update new head position based on the calculated direction
        newHeadPosition = snakeSegments[0].position + direction;

        // Move all snake segments (shift positions)
        for (int i = snakeSegments.Count - 1; i > 0; i--)
        {
            snakeSegments[i].position = snakeSegments[i - 1].position;
        }

        // Update the new position for the snake's head
        snakeSegments[0].position = newHeadPosition;

        // Update the tilemap to reflect the new positions of the snake
        UpdateEnemySnakeTilemap();
    }

    // Finds the closest food to the enemy snake's head
    Vector3Int FindClosestFood(List<Foods> foods)
    {
        Vector3Int closestFoodPosition = Vector3Int.zero;
        float minDistance = Mathf.Infinity;

        // Loop through all food items and find the closest one
        foreach (var food in foods)
        {
            float distance = Vector3Int.Distance(snakeSegments[0].position, food.position);

            if (distance < minDistance)
            {
                closestFoodPosition = food.position;
                minDistance = distance;
            }
        }

        return closestFoodPosition;
    }

    // Calculates the direction for the snake to move toward the closest food
    Vector3Int GetDirectionToFood(Vector3Int foodPosition, int gridWith)
    {
        Vector3Int snakeHeadPosition = snakeSegments[0].position;
        Vector3Int previousDirection = direction;

        // Determines if the snake can move to a specific position
        bool CanMove(Vector3Int targetPosition)
        {
            // Check if the position is within the grid boundaries
            if (targetPosition.x <= 0 || targetPosition.x >= gridWith || targetPosition.y <= 0 || targetPosition.y >= gridWith)
            {
                return false;
            }

            // Ensure the snake isn't colliding with itself
            foreach (var segment in snakeSegments)
            {
                if (segment.position == targetPosition)
                    return false;
            }
            return true;
        }

        // Horizontal movement logic toward the food
        if (snakeHeadPosition.x != foodPosition.x)
        {
            if (foodPosition.x > snakeHeadPosition.x && direction != Vector3Int.left)
            {
                Vector3Int newRightPosition = snakeHeadPosition + Vector3Int.right;
                if (CanMove(newRightPosition))
                {
                    return Vector3Int.right;
                }
            }
            else if (foodPosition.x < snakeHeadPosition.x && direction != Vector3Int.right)
            {
                Vector3Int newLeftPosition = snakeHeadPosition + Vector3Int.left;
                if (CanMove(newLeftPosition))
                {
                    return Vector3Int.left;
                }
            }
        }

        // Vertical movement logic toward the food
        if (snakeHeadPosition.y != foodPosition.y)
        {
            if (foodPosition.y > snakeHeadPosition.y && direction != Vector3Int.down)
            {
                Vector3Int newUpPosition = snakeHeadPosition + Vector3Int.up;
                if (CanMove(newUpPosition))
                {
                    return Vector3Int.up;
                }
            }
            else if (foodPosition.y < snakeHeadPosition.y && direction != Vector3Int.up)
            {
                Vector3Int newDownPosition = snakeHeadPosition + Vector3Int.down;
                if (CanMove(newDownPosition))
                {
                    return Vector3Int.down;
                }
            }
        }

        // Fallback direction logic if no valid move is found
        Vector3Int newPosition = snakeHeadPosition + previousDirection;
        if (!CanMove(newPosition))
        {
            if (direction == Vector3Int.right) return Vector3Int.left;
            if (direction == Vector3Int.left) return Vector3Int.right;
            if (direction == Vector3Int.up) return Vector3Int.down;
            if (direction == Vector3Int.down) return Vector3Int.up;
        }

        return previousDirection;
    }

    // Updates the tilemap to reflect the current state of the enemy snake
    void UpdateEnemySnakeTilemap()
    {
        // Clear the entire tilemap before updating
        enemySnakeTilemap.ClearAllTiles();

        // Set each tile for the snake's segments
        foreach (var segment in snakeSegments)
        {
            enemySnakeTilemap.SetTile(segment.position, segment.tile);
        }
    }

    // Returns the current list of snake segments
    public List<SnakeSegment> GetSnakeSegments()
    {
        return snakeSegments;
    }

    // Adds a new segment to the snake's body (grows the snake)
    public void GrowSnake()
    {
        SnakeSegment newSegment = new SnakeSegment(snakeSegments[snakeSegments.Count - 1].position - direction, snakeBodyTile);
        enemySnakeTilemap.SetTile(newSegment.position, newSegment.tile);
        snakeSegments.Add(newSegment);
    }

    // Updates the snake's head tile based on the current movement direction
    void SnakeHeadDirection()
    {
        if (direction == Vector3Int.right)
        {
            snakeSegments[0].tile = snakeHeadTileRight;
        }
        if (direction == Vector3Int.left)
        {
            snakeSegments[0].tile = snakeHeadTileLeft;
        }
        if (direction == Vector3Int.up)
        {
            snakeSegments[0].tile = snakeHeadTileUp;
        }
        if (direction == Vector3Int.down)
        {
            snakeSegments[0].tile = snakeHeadTileDown;
        }
    }
}
