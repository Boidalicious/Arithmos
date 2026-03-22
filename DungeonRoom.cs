using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DungeonRoom : MonoBehaviour
{
    [Header("Room Setup")]
    [SerializeField] private RoomType roomType = RoomType.Fight;
    [SerializeField] private Collider2D[] gates;
    [SerializeField] private List<Enemy> placedEnemies = new List<Enemy>();
    [SerializeField] private Collider2D entranceTrigger;

    [Header("Behaviour")]
    [SerializeField] private bool useCustomLockSetting = false;
    [SerializeField] private bool lockWhenPlayerEnters = true;

    private bool hasActivated;
    private bool roomCleared;
    private bool playerEnteredEntranceTrigger;
    private bool playerWasInsideEntranceTrigger;
    private Collider2D roomTrigger;
    private Transform player;
    private Coroutine clearRoutine;

    private void Awake()
    {
        roomTrigger = GetComponent<Collider2D>();

        RebuildEnemyListIfNeeded();
        OpenGates();
        PreparePlacedEnemies();
    }

    private void Start()
    {
        RebuildEnemyListIfNeeded();

        if (!hasActivated && !roomCleared)
        {
            PreparePlacedEnemies();
        }

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void Update()
    {
        if (hasActivated || roomCleared)
        {
            return;
        }

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        if (player == null)
        {
            return;
        }

        if (entranceTrigger == null)
        {
            return;
        }

        bool playerInsideNow = entranceTrigger.bounds.Contains(player.position);

        if (playerInsideNow && !playerWasInsideEntranceTrigger)
        {
            playerEnteredEntranceTrigger = true;
            ActivateRoom();
        }
        else if (!playerInsideNow && playerWasInsideEntranceTrigger && playerEnteredEntranceTrigger)
        {
            playerEnteredEntranceTrigger = false;
        }

        playerWasInsideEntranceTrigger = playerInsideNow;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (entranceTrigger != null)
        {
            return;
        }

        if (!other.CompareTag("Player"))
        {
            return;
        }

        ActivateRoom();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (entranceTrigger != null)
        {
            return;
        }

        if (!other.CompareTag("Player") || hasActivated || roomCleared)
        {
            return;
        }
    }

    public void ActivateRoom()
    {
        if (hasActivated || roomCleared)
        {
            return;
        }

        hasActivated = true;

        if (roomType == RoomType.Spawn || roomType == RoomType.Reward || roomType == RoomType.Shop)
        {
            EnablePlacedEnemies(false);
            OpenGates();
            roomCleared = true;
            return;
        }

        EnablePlacedEnemies(true);

        if (ShouldLockOnEnter())
        {
            CloseGates();
        }

        if (clearRoutine != null)
        {
            StopCoroutine(clearRoutine);
        }

        clearRoutine = StartCoroutine(CheckForClearRoutine());
    }

    private IEnumerator CheckForClearRoutine()
    {
        while (RemainingEnemyCount() > 0)
        {
            yield return new WaitForSeconds(0.2f);
        }

        roomCleared = true;
        OpenGates();
        clearRoutine = null;
    }

    private int RemainingEnemyCount()
    {
        CleanupEnemyList(placedEnemies);
        return placedEnemies.Count;
    }

    private void CleanupEnemyList(List<Enemy> enemies)
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (enemies[i] == null || enemies[i].IsDead)
            {
                enemies.RemoveAt(i);
            }
        }
    }

    private void PreparePlacedEnemies()
    {
        RebuildEnemyListIfNeeded();
        CleanupEnemyList(placedEnemies);

        if (roomType == RoomType.Fight || roomType == RoomType.Boss)
        {
            EnablePlacedEnemies(false);
        }
    }

    private void RebuildEnemyListIfNeeded()
    {
        if (placedEnemies == null)
        {
            placedEnemies = new List<Enemy>();
        }

        CleanupEnemyList(placedEnemies);

        if (placedEnemies.Count > 0)
        {
            return;
        }

        Transform roomRoot = transform.parent != null ? transform.parent : transform;
        Enemy[] foundEnemies = roomRoot.GetComponentsInChildren<Enemy>(true);

        for (int i = 0; i < foundEnemies.Length; i++)
        {
            Enemy enemy = foundEnemies[i];
            if (enemy != null && !placedEnemies.Contains(enemy))
            {
                placedEnemies.Add(enemy);
            }
        }
    }

    private void EnablePlacedEnemies(bool enabledState)
    {
        for (int i = 0; i < placedEnemies.Count; i++)
        {
            if (placedEnemies[i] != null)
            {
                placedEnemies[i].gameObject.SetActive(enabledState);
            }
        }
    }

    public void OpenGates()
    {
        SetGatesClosed(false);
    }

    public void CloseGates()
    {
        SetGatesClosed(true);
    }

    private bool ShouldLockOnEnter()
    {
        if (useCustomLockSetting)
        {
            return lockWhenPlayerEnters;
        }

        return roomType == RoomType.Fight || roomType == RoomType.Boss;
    }

    private void SetGatesClosed(bool closed)
    {
        if (gates == null)
        {
            return;
        }

        for (int i = 0; i < gates.Length; i++)
        {
            if (gates[i] != null)
            {
                gates[i].enabled = closed;
            }
        }
    }

}
