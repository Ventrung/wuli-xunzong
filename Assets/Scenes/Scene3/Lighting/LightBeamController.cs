using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LightBeamController : MonoBehaviour
{
    [Header("Settings")]
    public float maxDistance = 20f;   // 光线最大长度
    public int maxReflections = 5;    // 最大反射次数
    public LayerMask reflectionMask; // 可反射的层级（镜子）
    public LayerMask damageMask;     // 造成伤害的层级（玩家）
    public int damage = 10;          // 伤害值

    private List<Vector2> _points = new List<Vector2>();
    private LineRenderer _lineRenderer;

    void Start()
    {
        _lineRenderer = GetComponent<LineRenderer>();
    }

    void Update()
    {
        CastBeam(transform.position, transform.right); // 向右发射
    }

    void CastBeam(Vector2 origin, Vector2 direction)
    {
        _points.Clear();
        _points.Add(origin);

        Vector2 currentDir = direction;
        Vector2 currentOrigin = origin;

        LayerMask obstacleMask = reflectionMask | damageMask | (1 << LayerMask.NameToLayer("ground"));

        for (int i = 0; i < maxReflections; i++)
        {
            RaycastHit2D hit = Physics2D.Raycast(
                currentOrigin, 
                currentDir,
                maxDistance,
                obstacleMask,
                Mathf.NegativeInfinity,  // 最小深度
                Mathf.Infinity
                );


            if (hit.collider != null && hit.collider.isTrigger)
            {
                hit = new RaycastHit2D();
            }

            if (!hit)
            {
                _points.Add(currentOrigin + currentDir * maxDistance);
                break;
            }
            else
            {
                _points.Add(hit.point); // 仅在有效碰撞时添加
            }


            if (hit.collider.gameObject.layer == LayerMask.NameToLayer("ground"))
            {
                break;
            }

            // 检测玩家伤害
            if (IsInLayerMask(hit.collider.gameObject, damageMask))
            {
                hit.collider.GetComponent<HealthSystem>().TakeDamage(damage);
                break;
            }

            // 计算反射方向
            currentDir = Vector2.Reflect(currentDir, hit.normal);
            currentOrigin = hit.point + currentDir * 0.2f; // 防止重复碰撞
        }

        // 更新线渲染器
        _lineRenderer.positionCount = _points.Count;
        _lineRenderer.SetPositions(_points.Select(p => new Vector3(p.x, p.y, 0)).ToArray());
    }

    bool IsInLayerMask(GameObject obj, LayerMask mask)
    {
        return (mask.value & (1 << obj.layer)) != 0;
    }

    public List<Vector2> linePoints => _points;

    void OnEnable()
    {
        if (BeamManager.Instance != null)
        {
            BeamManager.Instance.activeBeams.Add(this);
        }

        StartCoroutine(DelayedRegistration());
    }

    IEnumerator DelayedRegistration()
    {
        yield return new WaitUntil(() => BeamManager.Instance != null);
        if (!BeamManager.Instance.activeBeams.Contains(this))
        {
            BeamManager.Instance.activeBeams.Add(this);
        }
        // 强制立即更新光线
        CastBeam(transform.position, transform.right);
    }

    void OnDisable()
    {
        if (BeamManager.Instance != null)
        {
            BeamManager.Instance.activeBeams.Remove(this);
        }
    }
}

