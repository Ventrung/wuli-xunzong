using Cinemachine;
using UnityEngine;

public class CameraZoneController : MonoBehaviour
{
    [Header("Cinemachine 配置")]
    public CinemachineVirtualCamera targetVCam;
    public CinemachineConfiner2D confiner;
    public float zoomSize = 10f;

    [Header("缓冲设置")]
    public float sizeChangeSpeed = 3f;

    private float _defaultSize = 6.8f;
    private bool _isInZone;

    void Start()
    {
        // 自动获取主相机若未指定
        if (targetVCam == null)
            targetVCam = Camera.main.GetComponent<CinemachineBrain>().ActiveVirtualCamera as CinemachineVirtualCamera;

        _defaultSize = 6.8f;

        if (targetVCam != null)
        {
            targetVCam.m_Lens.OrthographicSize = _defaultSize;
        }

        if (confiner == null && targetVCam != null)
            confiner = targetVCam.GetComponent<CinemachineConfiner2D>();
    }

    void Update()
    {
        if (targetVCam == null) return;

        // 记录当前尺寸用于检测变化
        float prevSize = targetVCam.m_Lens.OrthographicSize;
        // 实时平滑调整视野
        float targetSize = _isInZone ? zoomSize : _defaultSize;
        targetVCam.m_Lens.OrthographicSize = Mathf.Lerp(
            targetVCam.m_Lens.OrthographicSize,
            targetSize,
            Time.deltaTime * sizeChangeSpeed
        );

        if (confiner != null && Mathf.Abs(prevSize - targetVCam.m_Lens.OrthographicSize) > 0.01f)
        {
            confiner.InvalidateCache();
        }

        if (confiner != null)
        {
            confiner.m_Damping = Mathf.Lerp(confiner.m_Damping, _isInZone ? 0.2f : 1f, Time.deltaTime * 3);
        }
    }

    void Awake()
    {
        // 强制重置摄像机参数 ★核心修复★
        if (targetVCam != null)
        {
            targetVCam.m_Lens.OrthographicSize = _defaultSize;
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            _isInZone = true;
            //Debug.Log($"进入视野调整区域 | 目标尺寸: {zoomSize}");
        }
    }


    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            _isInZone = false;
            //Debug.Log($"离开视野调整区域 | 恢复默认尺寸: {_defaultSize}");
        }
    }
}