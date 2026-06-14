using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class TargetSpawner : MonoBehaviour
{
    enum ObjectivePhase
    {
        PickUpPackage,
        DeliverPackage,
        GameOver
    }

    [Header("Scene References")]
    public Transform player;
    public GameObject target;
    public WorldSpawner worldSpawner;

    [Header("Objective Visuals")]
    public Sprite packageSprite;
    public Sprite deliverySprite;

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip pickupClip;
    public AudioClip deliveryClip;

    [Header("UI")]
    public Text timerText;
    public Text scoreText;
    public Text objectiveText;
    public Text gameOverText;

    [Header("Rules")]
    public float gameDuration = 90f;
    public float minSpawnDistance = 12f;
    public float collectDistance = 1f;

    ObjectivePhase phase = ObjectivePhase.PickUpPackage;
    SpriteRenderer targetRenderer;
    float timeRemaining;
    int deliveryScore;
    bool hasStarted;

    void Start()
    {
        timeRemaining = gameDuration;
        targetRenderer = target != null ? target.GetComponent<SpriteRenderer>() : null;
        UpdateHud();
        Invoke(nameof(BeginGame), 0.2f);
    }

    void BeginGame()
    {
        hasStarted = true;
        phase = ObjectivePhase.PickUpPackage;
        UpdateObjectiveVisual();
        SpawnTarget(true);
    }

    void SpawnTarget(bool ignoreDistance)
    {
        List<Vector3> candidates = new List<Vector3>();

        foreach (var kvp in worldSpawner.GetActiveChunks())
        {
            GameObject chunkObject = kvp.Value;

            if (chunkObject == null)
            {
                continue;
            }

            Tilemap road = chunkObject.transform.Find("Road")?.GetComponent<Tilemap>();

            if (road == null)
            {
                continue;
            }
            
            foreach (Vector3Int cellPosition in road.cellBounds.allPositionsWithin)
            {
                if (road.HasTile(cellPosition))
                {
                    Vector3 worldPosition = road.GetCellCenterWorld(cellPosition);
                    if (!ignoreDistance && Vector3.Distance(player.position, worldPosition) < minSpawnDistance)
                    {
                        continue;
                    }

                    candidates.Add(worldPosition);
                }
            }
        }

        if (candidates.Count == 0)
        {
            Debug.LogWarning("No valid target spawn position found!");
            return;
        }

        target.transform.position = candidates[Random.Range(0, candidates.Count)];
        target.SetActive(true);
    }

    void Update()
    {
        if (!hasStarted || target == null || player == null || worldSpawner == null)
        {
            return;
        }

        if (phase == ObjectivePhase.GameOver)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
        UpdateHud();

        if (timeRemaining <= 0f)
        {
            EndGame();
            return;
        }

        float distance = Vector3.Distance(player.position, target.transform.position);

        if (distance < collectDistance)
        {
            CompleteCurrentObjective();
            return;
        }

        Vector2Int targetCoord = worldSpawner.WorldToGrid(target.transform.position);

        if (!worldSpawner.IsChunkActive(targetCoord))
        {
            SpawnTarget(false);
        }
    }

    void CompleteCurrentObjective()
    {
        if (phase == ObjectivePhase.PickUpPackage)
        {
            phase = ObjectivePhase.DeliverPackage;
            PlaySound(pickupClip);
        }
        else
        {
            deliveryScore++;
            phase = ObjectivePhase.PickUpPackage;
            PlaySound(deliveryClip);
        }

        UpdateObjectiveVisual();
        UpdateHud();
        SpawnTarget(false);
    }

    void UpdateObjectiveVisual()
    {
        if (targetRenderer != null)
        {
            targetRenderer.sprite = phase == ObjectivePhase.PickUpPackage ? packageSprite : deliverySprite;
            targetRenderer.color = Color.white;
        }

        if (target != null)
        {
            target.name = phase == ObjectivePhase.PickUpPackage ? "Package Pickup" : "Delivery Location";
        }
    }

    void EndGame()
    {
        phase = ObjectivePhase.GameOver;
        target.SetActive(false);

        CarController car = player.GetComponent<CarController>();
        if (car != null)
        {
            car.SetDrivingEnabled(false);
        }

        if (objectiveText != null)
        {
            objectiveText.text = "TIME'S UP";
        }

        if (gameOverText != null)
        {
            gameOverText.text = $"DELIVERIES: {deliveryScore}\nPRESS R TO RESTART";
            gameOverText.gameObject.SetActive(true);
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    void UpdateHud()
    {
        if (scoreText != null)
        {
            scoreText.text = $"DELIVERIES: {deliveryScore}";
        }

        if (timerText != null)
        {
            timerText.text = $"TIME: {Mathf.CeilToInt(timeRemaining):00}";
        }

        if (objectiveText != null)
        {
            objectiveText.text = phase == ObjectivePhase.PickUpPackage ? "PICK UP PACKAGE" : "DELIVER PACKAGE";
        }
    }
}
