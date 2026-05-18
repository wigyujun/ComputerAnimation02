using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    int score = 0;
    public int Score => score;

    public void AddScore(int amount = 1)
    {
        score += amount;
        Debug.Log($"Score: {score}");
        scoreText.text = $"Score: {score}";
    }
    void Awake()
    {
        Instance = this;
    }

   [Header("Platform Settings")]
   public GameObject platformPrefab;
   [SerializeField] float platformSpawnChance = 0.1f;
   [SerializeField] int bonusScoreAmount = 5;
   [SerializeField] int bonusItemCount = 3;
   [SerializeField] float bonusItemSpacing = 1.5f;

   private Platform currentPlatform = null;

    [Header("HP Settings")]
    [SerializeField]
    int maxHp = 5;
    int hp;
    bool isGameOver = false;

    [Header("UI Reference")]
    [SerializeField] TextMeshProUGUI hpText;       // HP 표시용 UI
    [SerializeField] GameObject gameOverPanel;


    [SerializeField]
    TextMeshProUGUI scoreText;

    [SerializeField]
    public float scrollSpeed = 10f;
    
    [SerializeField]
    TextMeshProUGUI distanceText;
    
    [SerializeField]
    public Camera targetCamera;

    [SerializeField]
    GameObject itemPrefab;

    [SerializeField]
    GameObject obstaclePrefab;

    [SerializeField]
    float itemSpawnInterval = 2f;

    [SerializeField]
    Vector2 itemSpawnYRange = new Vector2(-2f, 2f);

    // [SerializeField]
    // Vector2 itemSpawnXRange = new Vector2(-2f, 2f);

    [SerializeField]
    Transform itemParent;

    [SerializeField]
    int itemsPerObstacle = 10;

    // [SerializeField]
    // public  Obstacle;

    // float itemSpawnTimer;
    float distance = 0;
    float spawnTimer;
    int itemSpawnCount;

    [Header("Speed Scale")]
    [SerializeField]
    float speedIncreaseRate = 0.5f;

    [SerializeField]
    float maxScrollSpeed = 30f;


   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hp = maxHp; // 시작 시 체력 초기화
        UpdateHPUI();
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver) return;

        scrollSpeed = Mathf.Min(scrollSpeed + speedIncreaseRate * Time.deltaTime, maxScrollSpeed);
        Debug.Log($"Scroll Speed: {scrollSpeed}");

        distance += scrollSpeed * Time.deltaTime;
        if (distanceText != null)
            distanceText.text = $"Distance: {(int)distance}m";

        spawnTimer += Time.deltaTime;
        if (spawnTimer < itemSpawnInterval)
            return;

        spawnTimer = 0f;

        itemSpawnCount++;

        if (currentPlatform == null)
        {
            if (Random.value < platformSpawnChance)
            {
                SpawnPlatform();
            }
            else if (itemSpawnCount >= itemsPerObstacle)
            {
                itemSpawnCount = 0;
                SpawnObstacle();
            }
            else
            {
                SpawnItem();
            }
        }
        else
        {
            SpawnItem();
        }
    }

    public void TakeDamage()

    {
        if (isGameOver) return;

        hp--; // 피가 1씩 깎임
        UpdateHPUI();

        if (hp <= 0)
        {
            GameOver();
        }
        // if (isGameOver) return;

        // hp--;
        // Debug.Log($"HP: {hp}");

        // if (hp <= 0)
        //     GameOver();
    }

    void UpdateHPUI()
    {
        if (hpText != null)
            hpText.text = $"HP: {hp}";
    }

    void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0; // 게임을 멈춤
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true); // 팝업 띄우기
        
        Debug.Log("Game Over!");
    
        // isGameOver = true;
        // Debug.Log("Game Over");
    }



    void SpawnItem()
    {
        float spawnX = GetCameraRightX();
        float spawnY = Random.Range(itemSpawnYRange.x, itemSpawnYRange.y);
        Vector3 spawnPosition = new Vector3(spawnX, spawnY, 0f);

        GameObject item = Instantiate(itemPrefab, spawnPosition, Quaternion.identity, itemParent);

        ItemMover mover = item.GetComponent<ItemMover>();
        if (mover == null)
            mover = item.AddComponent<ItemMover>();

        mover.scrollSpeed = scrollSpeed;
        mover.targetCamera = targetCamera != null ? targetCamera : Camera.main;
    }

    void SpawnObstacle()
    {
        float spawnX = GetCameraRightX();

        float[] possibleY = new float[] { -3.0f, -1.3f, -0.5f };
        float spawnY = possibleY[Random.Range(0, possibleY.Length)];

        Vector3 spawnPosition = new Vector3(spawnX, spawnY, 0f);

        GameObject obstacle = Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity, itemParent);

        ItemMover mover = obstacle.GetComponent<ItemMover>();
        if (mover == null)
            mover = obstacle.AddComponent<ItemMover>();

        mover.targetCamera = targetCamera != null ? targetCamera : Camera.main;
        mover.isObstacle = true;
    }

    float GetCameraRightX()
    {
        Camera cam = targetCamera != null ? targetCamera : Camera.main;
        if (cam == null)
            return 10f;

        float distance = Mathf.Abs(cam.transform.position.z);
        return cam.ViewportToWorldPoint(new Vector3(1f, 0.5f, distance)).x;
    }

    void SpawnPlatform()
    {
        if (platformPrefab == null) return;

        float spawnX = GetCameraRightX();
        Vector3 spawnPosition = new Vector3(spawnX, -1.3f, 0f);

        GameObject platform = Instantiate(platformPrefab, spawnPosition, Quaternion.identity, itemParent);

        Platform platformScript = platform.GetComponent<Platform>();
        if (platformScript != null)
            platformScript.targetCamera = targetCamera != null ? targetCamera : Camera.main;

        currentPlatform = platformScript;

        for (int i = 0; i < bonusItemCount; i++)
        {
            Vector3 itemPos = spawnPosition + new Vector3(i * bonusItemSpacing, -0.8f, 0f);
            GameObject item = Instantiate(itemPrefab, itemPos, Quaternion.identity, itemParent);

            ItemMover mover = item.GetComponent<ItemMover>();
            mover.bonusScore = bonusScoreAmount;

            if (platformScript != null)
            platformScript.AddBonusItem(item);
        }
    }

    public void OnPlatformDestroyed()
    {
        currentPlatform = null;
    }
}
