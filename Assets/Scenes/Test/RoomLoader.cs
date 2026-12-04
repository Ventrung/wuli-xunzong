using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

public class RoomLoader : MonoBehaviour
{
    [Header("摄像机配置")]
    public CinemachineConfiner2D cineConfiner;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GetComponent<Collider2D>().enabled = false;

            // 获取当前门的锚点配置
            DoorAnchor door = transform.GetComponent<DoorAnchor>();
            if (door == null)
            {
                Debug.LogError("门物体未配置DoorAnchor组件！");
                return;
            }

            // 安全地调用SetControl，先检查对象是否有效
            SetControl(false);

            LoadingEffect.Instance.StartScreenTransition(() =>
            {
                LoadNewRoom(other.transform, door);

                // 更新玩家引用（如果新房间生成了新玩家）
                var newPlayer = GameObject.FindGameObjectWithTag("Player");
                if (newPlayer != null)
                {
                    // 尝试获取两种控制器并更新对应的实例
                    var player1 = newPlayer.GetComponent<PlayerController>();
                    var player2 = newPlayer.GetComponent<PlayerController_02>();

                    if (player1 != null) PlayerController.Instance = player1;
                    if (player2 != null) PlayerController_02.Instance = player2;

                    // 启用新玩家的控制
                    SetControl(true);
                }
            });
        }
    }

    // 安全地设置控制状态
    void SetControl(bool enable)
    {
        // 检查PlayerController实例是否有效
        if (PlayerController.Instance != null &&
            PlayerController.Instance.gameObject != null &&
            PlayerController.Instance.enabled != enable)
        {
            PlayerController.Instance.SetControl(enable);
        }

        // 检查PlayerController_02实例是否有效
        if (PlayerController_02.Instance != null &&
            PlayerController_02.Instance.gameObject != null &&
            PlayerController_02.Instance.enabled != enable)
        {
            PlayerController_02.Instance.SetControl(enable);
        }
    }

    void LoadNewRoom(Transform player, DoorAnchor door)
    {
        DestroyOldRoomGlobalLights();

        // 实例化目标房间
        GameObject newRoom = Instantiate(door.targetRoomPrefab);

        // 动态查找目标入口点（关键修改）
        Transform targetEntry = FindEntryRecursive(newRoom.transform, door.targetEntryName);
        if (targetEntry == null)
        {
            Debug.LogError($"未找到入口点: {door.targetEntryName}");
            return;
        }

        // 获取网格组件
        Grid newGrid = newRoom.GetComponentInChildren<Grid>();
        Tilemap groundTilemap = newRoom.GetComponentInChildren<Tilemap>();

        // 计算入口点网格坐标
        Vector3Int entryCell = groundTilemap.WorldToCell(targetEntry.position);
        Vector3 alignedEntryPos = groundTilemap.GetCellCenterWorld(entryCell);

        // 计算新房间位置（关键公式）
        Vector3 offset = door.localExitPoint.position - alignedEntryPos;
        newRoom.transform.position = offset;

        // 精确对齐网格
        Vector3Int roomCell = newGrid.WorldToCell(offset);
        newRoom.transform.position = newGrid.CellToWorld(roomCell);

        // 移动玩家到入口点中心
        player.position = targetEntry.position;

        // 更新摄像机边界
        UpdateCameraConfiner(newRoom);

        // 销毁旧房间（确保销毁的是房间根物体）
        Destroy(transform.root.gameObject, 0.1f);
    }

    // 递归查找入口点
    Transform FindEntryRecursive(Transform parent, string entryName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == entryName) return child;
            Transform found = FindEntryRecursive(child, entryName);
            if (found != null) return found;
        }
        return null;
    }

    void DestroyOldRoomGlobalLights()
    {
        // 获取旧房间根物体
        GameObject oldRoom = transform.root.gameObject;

        // 查找所有全局光组件
        var globalLights = oldRoom.GetComponentsInChildren<UnityEngine.Rendering.Universal.Light2D>();
        foreach (var light in globalLights)
        {
            if (light.lightType == UnityEngine.Rendering.Universal.Light2D.LightType.Global)
            {
                Destroy(light.gameObject);
            }
        }
    }

    void UpdateCameraConfiner(GameObject newRoom)
    {
        PolygonCollider2D newConfiner = newRoom.GetComponentInChildren<PolygonCollider2D>();
        if (newConfiner == null) return;

        CinemachineConfiner2D cineConfiner = FindFirstObjectByType<CinemachineConfiner2D>();
        if (cineConfiner != null)
        {
            cineConfiner.m_BoundingShape2D = newConfiner;
            cineConfiner.InvalidateCache();
        }
    }
}