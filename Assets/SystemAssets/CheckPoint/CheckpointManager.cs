using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance;

    [Header("默认重生点")]
    [SerializeField] Transform defaultSpawn;

    private Checkpoint currentCheckpoint;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(transform.root.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetCurrentCheckpoint(Checkpoint newCheckpoint)
    {
        if (currentCheckpoint != null)
        {
            currentCheckpoint.Deactivate();
        }

        currentCheckpoint = newCheckpoint;
        Debug.Log($"检查点激活于：{newCheckpoint.transform.position}");
    }

    public Vector3 GetSpawnPosition()
    {
        return currentCheckpoint != null ?
            new Vector3(
                currentCheckpoint.transform.position.x,
                currentCheckpoint.transform.position.y,
                -2
            ) :
            defaultSpawn.position;
    }

    public void ResetAllCheckpoints()
    {
        if (currentCheckpoint != null)
        {
            currentCheckpoint.Deactivate();
            currentCheckpoint = null;
        }
    }
}
