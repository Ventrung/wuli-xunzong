using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KnowledgeEntry : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text titleText;

    private KnowledgeItem _data;
    private BookUIController _controller;

    public void Initialize(KnowledgeItem data, BookUIController controller)
    {
        _data = data;
        _controller = controller;
        iconImage.sprite = data.icon;
        titleText.text = data.title;
    }

    public void OnClick()
    {
        _controller.ShowDetail(_data);
    }
}