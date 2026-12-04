using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorAnchor : MonoBehaviour
{
    [Header("连接配置")]
    public GameObject targetRoomPrefab;  // 目标房间预制体
    public string targetEntryName;       // 目标入口点名称（需唯一）

    [Header("本门参数")]
    public Transform localExitPoint;     // 本门的出口锚点
}