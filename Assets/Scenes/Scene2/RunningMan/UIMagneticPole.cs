// UIMagneticPole.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

public class UIMagneticPole : MonoBehaviour
{
    [Header("组件引用")]
    [SerializeField] private RectTransform arrowTransform;
    [SerializeField] private TextMeshProUGUI poleText;
    [SerializeField] private Image poleIcon;

    [Header("视觉设置")]
    [SerializeField] private Color normalColor = Color.blue;
    [SerializeField] private Color invertedColor = Color.red;
    [SerializeField] private string normalText = "北";
    [SerializeField] private string invertedText = "南";

    private void Start()
    {
        // 注册重力翻转监听
        PlayerController_02.Instance.OnGravityFlipped.AddListener(UpdateUI);

        // 初始化显示
        UpdateUI();
    }

    private void UpdateUI()
    {
        bool isInverted = PlayerController_02.Instance.isGravityFlipped;

        // 旋转箭头
        arrowTransform.rotation = Quaternion.Euler(0, 0, isInverted ? 180 : 0);

        // 更新文字和颜色
        poleText.text = isInverted ? invertedText : normalText;
        poleIcon.color = isInverted ? invertedColor : normalColor;
    }

    void OnDestroy()
    {
        // 取消事件监听
        PlayerController_02.Instance.OnGravityFlipped.RemoveListener(UpdateUI);
    }
}