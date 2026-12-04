using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NoticeBoardUICotroller : MonoBehaviour
{
    private NoticeBoard parentNoticeBoard;

    [Header("UI×é¼þ")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public Image illustrationImage;
    public TextMeshProUGUI pageCounter;
    public Button prevButton;
    public Button nextButton;

    private KnowledgeItem[] currentPages;
    private int currentPageIndex;

    void Start() 
    {
        parentNoticeBoard = GetComponentInParent<NoticeBoard>();
    }

    public void Initialize(KnowledgeItem[] pages)
    {
        currentPages = pages;
        currentPageIndex = 0;
        UpdateDisplay();
        UpdateNavigationButtons();
    }

    public void NextPage()
    {
        if (currentPageIndex < currentPages.Length - 1)
        {
            currentPageIndex++;
            UpdateDisplay();
            UpdateNavigationButtons();
        }
    }

    public void PreviousPage()
    {
        if (currentPageIndex > 0)
        {
            currentPageIndex--;
            UpdateDisplay();
            UpdateNavigationButtons();
        }
    }

    void UpdateDisplay()
    {
        KnowledgeItem data = currentPages[currentPageIndex];
        titleText.text = data.title;
        descriptionText.text = data.description;
        illustrationImage.sprite = data.detailSprite;
        pageCounter.text = $"{currentPageIndex + 1}/{currentPages.Length}";
    }

    void UpdateNavigationButtons()
    {
        prevButton.interactable = (currentPageIndex > 0);
        nextButton.interactable = (currentPageIndex < currentPages.Length - 1);
    }

    public void ClosePanel()
    {
        GetComponent<CanvasGroup>().alpha = 0;
        Time.timeScale = 1;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        if (parentNoticeBoard != null)
        {
            parentNoticeBoard.infoPanel.gameObject.SetActive(false);
        }
    }
}
