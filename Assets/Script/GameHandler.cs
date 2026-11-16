using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Main game handler class responsible for managing the game's state and logic
public class GameHandler : MonoBehaviour
{
    // Singleton instance of the GameHandler
    public static GameHandler Instance { get; private set; }

    // Tilemaps for the player snake, background, food, and enemy snake
    [SerializeField]
    private Tilemap playerSnakeTilemap;
    [SerializeField]
    private Tilemap backgroundTilemap;
    [SerializeField]
    private Tilemap foodTilemap;
    [SerializeField]
    private Tilemap enemySnakeTilemap;

    // Tile for the food item
    [SerializeField]
    private Tile foodTile;

    // UI elements for displaying score and game over/clear messages
    [SerializeField]
    private Text scoreLabel;
    [SerializeField]
    private GameObject gameOver;
    [SerializeField]
    private GameObject allClear;
    [SerializeField]
    private Button restartButton;

    // Variables to track score and grid size
    private int score;
    private int gridWith = 15;

    // List to store all food items on the grid
    private List<Foods> foods = new List<Foods>();

    private void Awake()
    {
        // Initialize singleton instance
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // Set initial score and UI elements
        score = 0;
        scoreLabel.text = $"Score: {score}";
        gameOver.SetActive(false);
        allClear.SetActive(false);

        // Set up restart button event listener
        restartButton.onClick.AddListener(() =>
        {
            StartCoroutine(RestartScene());
        });
        Time.timeScale = 1;
        restartButton.gameObject.SetActive(false);
    }

    // Coroutine to reload the scene (used for restarting the game)
    private static IEnumerator RestartScene()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
        Time.timeScale = 1f;
    }

    // Start is called before the first frame update
    void Start()
    {
        // Spawn two food items when the game starts
        SpawnFood(gridWith);
        SpawnFood(gridWith);
    }

    // Update is called once per frame
    void Update()
    {
        // Check for food consumption, win condition, and game over condition
        CheckForFoodConsumption();
        CheckWinCondition();
        CheckGameOverCondition();
    }

    // Spawns a food item at a random position within the grid
    public void SpawnFood(int gridWith)
    {
        int spawnGridWith = gridWith - 2;
        Vector3Int randomPosition = new Vector3Int(Random.Range(2, spawnGridWith), Random.Range(2, spawnGridWith), 0);

        // Ensure the food doesn't spawn on a snake or another food item
        while (playerSnakeTilemap.GetTile(randomPosition) != null || foodTilemap.GetTile(randomPosition) != null || enemySnakeTilemap.GetTile(randomPosition) != null)
        {
            randomPosition = new Vector3Int(Random.Range(2, spawnGridWith), Random.Range(2, spawnGridWith), 0);
        }

        // Add the food item to the list and place it on the tilemap
        foods.Add(new Foods(randomPosition, foodTile));
        foodTilemap.SetTile(randomPosition, foodTile);
    }

    // Checks if a player or enemy snake has consumed food
    void CheckForFoodConsumption()
    {
        Vector3Int playerHeadPosition = PlayerSnakeController.Instance.GetSnakeSegments()[0].position;
        Vector3Int enemyHeadPosition = EnemySnakeControlller.Instance.GetSnakeSegments()[0].position;

        // Check each food item to see if it has been consumed
        for (int i = 0; i < foods.Count; i++)
        {
            if (foods[i].position == playerHeadPosition)
            {
                HandleFoodEaten(i, PlayerSnakeController.Instance);
            }
            else if (foods[i].position == enemyHeadPosition)
            {
                HandleFoodEaten(i, EnemySnakeControlller.Instance);
            }
        }
    }

    // Handles the food consumption logic, updating the snake and the game state
    void HandleFoodEaten(int foodIndex, MonoBehaviour snakeController)
    {
        // Remove the food item from the tilemap and the list
        foodTilemap.SetTile(foods[foodIndex].position, null);
        foods.RemoveAt(foodIndex);

        // If the player snake eats the food, grow the snake, update the score, and increase the grid size
        if (snakeController is PlayerSnakeController)
        {
            PlayerSnakeController.Instance.GrowSnake();
            UpdateScore(1);
            TilemapManager.Instance.IncreaseGridSize(1);
            gridWith += 1;
        }
        // If the enemy snake eats the food, grow the enemy snake
        else if (snakeController is EnemySnakeControlller)
        {
            EnemySnakeControlller.Instance.GrowSnake();
        }

        // Spawn a new food item
        SpawnFood(gridWith);
    }

    // Updates the score and refreshes the score label
    internal void UpdateScore(int value)
    {
        score += value;
        scoreLabel.text = $"Score: {score}";
    }

    // Returns the list of food items
    public List<Foods> GetFoodsList()
    {
        return foods;
    }

    // Returns the current grid width
    public int GetGridwith()
    {
        return gridWith;
    }

    // Triggers the game over state and stops the game
    internal void TriggerGameOver(bool failure = true)
    {
        gameOver.SetActive(failure);
        allClear.SetActive(!failure);
        restartButton.gameObject.SetActive(true);

        Time.timeScale = 0f;
    }

    // Checks if the player snake has gone out of bounds or collided with itself or the enemy snake
    void CheckGameOverCondition()
    {
        Vector3Int playerSnakeHeadPos = PlayerSnakeController.Instance.GetSnakeSegments()[0].position;

        // Check if player snake goes out of bounds
        if (playerSnakeHeadPos.x <= 0 || playerSnakeHeadPos.x >= gridWith || playerSnakeHeadPos.y <= 0 || playerSnakeHeadPos.y >= gridWith)
        {
            TriggerGameOver(true);
        }

        // Check if player snake collides with itself
        List<SnakeSegment> playerSnakeBodyList = PlayerSnakeController.Instance.GetSnakeSegments();
        for (int i = 1; i < playerSnakeBodyList.Count; i++)
        {
            if (playerSnakeHeadPos == playerSnakeBodyList[i].position)
            {
                TriggerGameOver();
            }
        }

        // Check if player snake collides with the enemy snake
        List<SnakeSegment> enemySnakeBodyList = EnemySnakeControlller.Instance.GetSnakeSegments();
        for (int i = 0; i < enemySnakeBodyList.Count; i++)
        {
            if (playerSnakeHeadPos == enemySnakeBodyList[i].position)
            {
                TriggerGameOver();
            }
        }
    }

    // Checks if the player has reached the win condition (e.g., score of 10)
    void CheckWinCondition()
    {
        if (score == 10)
        {
            TriggerGameOver(false);
        }
    }
}
