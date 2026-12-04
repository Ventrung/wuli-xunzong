using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatingMirrorController : MonoBehaviour
{
    [Header("Settings")]
    public float rotationSpeed = 100f; // 旋转速度
    public KeyCode rotateLeftKey = KeyCode.LeftArrow;
    public KeyCode rotateRightKey = KeyCode.RightArrow;

    private Rigidbody2D _rb;
    private Vector2 _normalDirection; // 镜面法线方向

    private bool canRotate = false; // 是否可以旋转

    public GameObject tipUI;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        UpdateNormalDirection();
    }

    void Update()
    {
        // 键盘控制旋转
        if (canRotate) {
            float rotationInput = 0;
            if (Input.GetKey(rotateLeftKey)) rotationInput += 1;
            if (Input.GetKey(rotateRightKey)) rotationInput -= 1;

            _rb.angularVelocity = rotationInput * rotationSpeed;
        }     
        UpdateNormalDirection();
    }

    void UpdateNormalDirection()
    {
        // 根据当前角度计算法线方向（垂直于镜面）
        float angle = transform.eulerAngles.z + 90; // 假设镜面朝右
        _normalDirection = new Vector2(
            Mathf.Cos(angle * Mathf.Deg2Rad),
            Mathf.Sin(angle * Mathf.Deg2Rad)
        ).normalized;
    }

    // 供光线系统调用的反射接口
    public Vector2 GetReflectionDirection(Vector2 incomingDir)
    {
        return Vector2.Reflect(incomingDir, _normalDirection);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canRotate = true;
            tipUI.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canRotate = false;
            tipUI.SetActive(false);
        }
    }
}