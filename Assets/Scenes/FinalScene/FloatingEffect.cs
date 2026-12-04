// AdvancedFloating.cs
using UnityEngine;

public class FloatingEffect : MonoBehaviour
{
    [Header("基础浮动")]
    public float baseFloatSpeed = 1f;
    public float baseFloatAmount = 0.5f;

    [Header("随机扰动")]
    public Vector2 speedRandomRange = new Vector2(0.8f, 1.2f);
    public Vector2 amountRandomRange = new Vector2(0.3f, 0.7f);
    public Vector2 rotationRandomRange = new Vector2(-15f, 15f);
    public Vector2 scaleRandomRange = new Vector2(0.9f, 1.1f);

    [Header("噪声参数")]
    public float noiseScale = 0.5f;    // 噪声采样密度
    public float noiseStrength = 0.3f; // 噪声影响强度

    private Vector3 startPos;
    private float speedMultiplier;
    private float amountMultiplier;
    private float rotationSpeed;
    private Vector3 baseScale;
    private Vector2 noiseOffset;

    void Start()
    {
        startPos = transform.position;
        baseScale = transform.localScale;

        // 初始化随机参数
        speedMultiplier = Random.Range(speedRandomRange.x, speedRandomRange.y);
        amountMultiplier = Random.Range(amountRandomRange.x, amountRandomRange.y);
        rotationSpeed = Random.Range(rotationRandomRange.x, rotationRandomRange.y);
        noiseOffset = new Vector2(Random.Range(0f, 100f), Random.Range(0f, 100f));

        // 初始缩放随机化
        transform.localScale *= Random.Range(scaleRandomRange.x, scaleRandomRange.y);
    }

    void Update()
    {
        float noiseX = Mathf.PerlinNoise(Time.time * noiseScale, noiseOffset.x) * 2 - 1;
        float noiseY = Mathf.PerlinNoise(Time.time * noiseScale, noiseOffset.y) * 2 - 1;

        Vector3 displacement = new Vector3(
            noiseX * noiseStrength,
            Mathf.Sin(Time.time * baseFloatSpeed * speedMultiplier) * baseFloatAmount * amountMultiplier,
            0
        );

        // 复合运动 = 基础正弦波动 + 噪声扰动
        transform.position = startPos + displacement;

        // 随机旋转
        transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);

        // 缩放呼吸效果
        transform.localScale = baseScale * (1 + Mathf.Sin(Time.time * 0.8f) * 0.1f);
    }
}