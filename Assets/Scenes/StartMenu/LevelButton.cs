using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

public class LevelButton : MonoBehaviour
{
    // 引用展示区域的组件
    [Header("Display Refs")]
    [SerializeField] private Image thumbnail;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    // 引用独立的选择按钮
    [Header("Button Refs")]
    [SerializeField] private Button selectButton;

    public void Initialize(
        string levelName,
        string description,
        Sprite image,
        UnityAction onClickAction)
    {
        // 设置展示内容
        nameText.text = levelName;
        descriptionText.text = description;
        thumbnail.sprite = image;

        // 仅绑定到独立的选择按钮
        selectButton.onClick.RemoveAllListeners();
        selectButton.onClick.AddListener(onClickAction);
    }
}