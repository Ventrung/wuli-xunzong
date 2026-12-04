using UnityEngine;
using System.Collections;

public class BoatController : MonoBehaviour
{
    [Header("移动参数")]
    public float moveSpeed = 5f;    // 移动速度
    public float startDelay = 0.2f; // 启动延迟

    private bool _isMoving = false;
    private Vector3 _startPos;

    void Start()
    {
        _startPos = transform.position;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player") && !_isMoving)
        {
            PlayerController.Instance.SetControl(false);
            col.transform.SetParent(transform); // 保持原有父子关系
            StartCoroutine(StartMoving());
        }
    }

    IEnumerator StartMoving()
    {
        yield return new WaitForSeconds(startDelay);
        _isMoving = true;

    }

    void Update()
    {
        if (_isMoving)
        {
            // 持续向右移动（保持与移动平台相同的移动方式）
            transform.position += Vector3.right * moveSpeed * Time.deltaTime;
        }
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            col.transform.SetParent(null);
        }
    }
}