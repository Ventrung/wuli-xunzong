using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Rendering.Universal;

[System.Serializable]
public class BeamEvent : UnityEvent<LightBeamController> { }

public class LightReceiver : MonoBehaviour
{
    [Header("检测设置")]
    public LayerMask beamLayers;      // 需要检测的光线层级
    public float detectionRadius = 0.5f; // 检测半径（单位：米）
    public float triggerDuration = 0.1f; // 触发所需持续照射时间

    [Header("事件")]
    public BeamEvent onBeamEnter;     // 光线开始照射
    public BeamEvent onBeamStay;      // 光线持续照射
    public BeamEvent onBeamExit;      // 光线停止照射

    [Header("调试")]
    public bool showDebug = true;     // 显示检测范围
    public Color debugColor = Color.cyan;

    [Header("光源反馈")]
    public Light2D lightComponent; // Unity光源组件

    private LightBeamController _currentBeam;
    private bool _isActivated = false;
    private float _beamStayTime = 0f;
    private Vector2[] _lastFramePoints = new Vector2[0];

    void Update()
    {
        bool isHit = CheckBeamPresence();
        HandleBeamState(isHit);
    }

    bool CheckBeamPresence()
    {
        if (BeamManager.Instance == null && BeamManager.Instance.activeBeams == null)
            return false;

        foreach (var beam in BeamManager.Instance.activeBeams)
        {
            if (beam == null) continue;
            if (!IsLayerMatch(beam.gameObject.layer)) continue;
            if (beam.linePoints.Count < 2) continue;

            for (int i = 0; i < beam.linePoints.Count - 1; i++)
            {
                Vector2 start = beam.linePoints[i];
                Vector2 end = beam.linePoints[i + 1];

                if (IsInDetectionArea(start, end))
                {
                    _currentBeam = beam;
                    return true;
                }
            }
        }
        return false;
    }

    bool IsLayerMatch(int beamLayer)
    {
        return (beamLayers.value & (1 << beamLayer)) != 0;
    }

    bool IsInDetectionArea(Vector2 start, Vector2 end)
    {
        Vector2 closest = GetClosestPointOnSegment(start, end, (Vector2)transform.position);
        float distance = Vector2.Distance(transform.position, closest);

        if (showDebug)
        {
            Debug.DrawLine(start, end, debugColor);
            Debug.DrawLine(transform.position, closest, Color.yellow);
        }

        return distance <= detectionRadius;
    }

    Vector2 GetClosestPointOnSegment(Vector2 A, Vector2 B, Vector2 P)
    {
        Vector2 AP = P - A;
        Vector2 AB = B - A;
        float magnitude = AB.sqrMagnitude;
        float dot = Vector2.Dot(AP, AB);
        float t = Mathf.Clamp01(dot / magnitude);
        return A + AB * t;
    }

    void HandleBeamState(bool isHit)
    {
        if (isHit)
        {
            _beamStayTime += Time.deltaTime;

            if (_beamStayTime >= triggerDuration)
            {
                if (!_isActivated)
                {
                    onBeamEnter?.Invoke(_currentBeam);
                    _isActivated = true;
                    Debug.Log($"接收器 {name} 被激活");

                    // 激活光源
                    if (lightComponent != null)
                        lightComponent.gameObject.SetActive(true);
                }
                onBeamStay?.Invoke(_currentBeam);
            }
        }
        else
        {
            if (_isActivated)
            {
                onBeamExit?.Invoke(_currentBeam);
                _isActivated = false;
                Debug.Log($"接收器 {name} 停止激活");

                // 关闭光源
                if (lightComponent != null)
                    lightComponent.gameObject.SetActive(false);
            }
            _beamStayTime = 0;
        }
    }

    void OnDrawGizmos()
    {
        if (!showDebug) return;

        Gizmos.color = debugColor;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}