using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering.Universal;

public class Checkpoint : MonoBehaviour
{
    [Header("灯光设置")]
    [SerializeField] Light2D checkpointLight;
    [SerializeField] float activeIntensity = 3f;
    [SerializeField] float inactiveIntensity = 0.5f;
    [SerializeField] float activeRadius = 4.5f;
    [SerializeField] float inactiveRadius = 3f;
    [SerializeField] float activationSpeed = 2f;

    [Header("脉动效果")]
    [SerializeField] bool usePulse = true;
    [SerializeField] float pulseStrength = 0.3f;
    [SerializeField] float pulseSpeed = 2f;

    private bool isActive = false;

    void Start()
    {
        // 灯光状态设置方法
        SetLightState(false);
    }

    void SetLightState(bool active)
    {
        checkpointLight.intensity = active ? activeIntensity : inactiveIntensity;
        checkpointLight.pointLightOuterRadius = active ? activeRadius : inactiveRadius;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive && other.CompareTag("Player"))
        {
            Activate();
        }
    }

    void Activate()
    {
        isActive = true;
        CheckpointManager.Instance.SetCurrentCheckpoint(this);
        StartCoroutine(AnimateActivation());
    }

    System.Collections.IEnumerator AnimateActivation()
    {
        float elapsed = 0f;
        float startIntensity = checkpointLight.intensity;
        float startRadius = checkpointLight.pointLightOuterRadius;

        while (elapsed < activationSpeed)
        {
            checkpointLight.intensity = Mathf.Lerp(
                startIntensity,
                activeIntensity,
                elapsed / activationSpeed
            );

            checkpointLight.pointLightOuterRadius = Mathf.Lerp(
                startRadius,
                activeRadius,
                elapsed / activationSpeed
            );

            elapsed += Time.deltaTime;
            yield return null;
        }

        // 确保最终状态准确
        SetLightState(true);
    }

    public void Deactivate()
    {
        if (!isActive) return;

        isActive = false;
        SetLightState(false);
    }

    void Update()
    {
        if (isActive && usePulse)
        {
            float pulse = Mathf.Sin(Time.time * pulseSpeed) * pulseStrength;
            checkpointLight.intensity = activeIntensity + pulse;
        }
    }
}