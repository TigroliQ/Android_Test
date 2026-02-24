using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    [SerializeField] float spawnRate;
    bool gameStarted = false;
    int score = 0;
    Vector2 screenPos;
    [SerializeField] TextMeshProUGUI scoreText;

    private Player player;

    void SpawnEnemy()
    {
        float randomX = Random.Range(0f, 1f);
        Vector2 viewPortPos = new Vector2(randomX, 1f);
        Vector2 worldPos = Camera.main.ViewportToWorldPoint(viewPortPos);
        Instantiate(enemyPrefab, worldPos, Quaternion.identity);

        score++;
        UpdateText(score);

        if (player == null) player = FindFirstObjectByType<Player>();
        if (player != null && player.Attributes != null)
        {
            player.Attributes.SetCurrentScore(score);
        }
    }

    void StartSpawning()
    {
        if (player == null) player = FindFirstObjectByType<Player>();
        InvokeRepeating("SpawnEnemy", 0.5f, spawnRate);
    }

    private void Update()
    {
        if (transform.GetComponent<InputSys>().IsPressing(out screenPos) && !gameStarted)
        {
            StartSpawning();
            gameStarted = true;
        }

        Debug.Log("Current Score:" + score);
    }

    void UpdateText(int scoreCurr)
    {
        scoreText.text = scoreCurr.ToString();
    }
}