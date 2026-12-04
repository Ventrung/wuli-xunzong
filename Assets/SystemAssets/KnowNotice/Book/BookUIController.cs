using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BookUIController : MonoBehaviour
{
    public static BookUIController Instance;

    [Header("References")]
    public CanvasGroup bookCanvas;
    public Transform contentParent;
    public GameObject entryPrefab;

    [Header("Detail View")]
    public GameObject mainPanel;
    public GameObject detailPanel;
    public TMP_Text detailTitle;
    public TMP_Text detailDescription;
    public Image detailImage;

    [Header("Dependencies")]
    public EventSystem eventSystem;

    [Header("Category View")]
    public Image categoryIllustration;
    public Sprite[] categorySprites; // 三个分类的默认插图
    public Button[] bookmarkButtons;
    public TMP_Text categoryTitleText;
    //分类图标Image引用
    public Image categoryIcon;
    //分类图标Sprite数组
    public Sprite[] categoryIcons; // 0:人物 1:物理 2:历史

    [Header("动画设置")]
    public GameObject bookAnimationObject; // 独立书籍模型对象
    public float openAnimationDuration = 0.75f; // 打开动画时长
    public GameObject closeAnimationObject; // 独立的关闭动画对象
    public float closeAnimationDuration = 0.75f;

    private KnowledgeCategory _currentCategory = KnowledgeCategory.Physics;
    private bool _isAnimating = false; // 正在播放动画中

    private bool _isBookOpen;

    private readonly Dictionary<KnowledgeCategory, string> _categoryNames = new Dictionary<KnowledgeCategory, string>
    {
        { KnowledgeCategory.Character, "人物" },
        { KnowledgeCategory.Physics, "知识" },
        { KnowledgeCategory.History, "历史事件" }
    };

    void Awake() {
        // 单例模式防止重复创建
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 初始化场景事件
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        // 自动获取场景中的 EventSystem
        eventSystem = FindObjectOfType<EventSystem>();

        // 初始化书签按钮
        bookmarkButtons[1].onClick.AddListener(() => SwitchCategory(KnowledgeCategory.Character));
        bookmarkButtons[0].onClick.AddListener(() => SwitchCategory(KnowledgeCategory.Physics));
        bookmarkButtons[2].onClick.AddListener(() => SwitchCategory(KnowledgeCategory.History));

        UpdateCategoryVisual();

    }

    void Update()
    {
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;
        if (PauseHandler.Instance != null && PauseHandler.Instance.isPaused) return;

        bool isNoticeBoardOpen = false;
        NoticeBoard[] allNoticeBoards = FindObjectsOfType<NoticeBoard>();

        foreach (NoticeBoard board in allNoticeBoards)
        {
            // 添加空引用检查
            if (board != null && board.IsOpen)
            {
                isNoticeBoardOpen = true;
                // 调试输出
                Debug.Log($"BookUI: Found open board - {board.gameObject.name}");
                break;
            }
        }

        if (isNoticeBoardOpen)
        {
            Debug.Log("BookUI: NoticeBoard is open, skipping input");
            return;
        }

        if (_isAnimating) return;

        if (Input.GetKeyDown(KeyCode.Tab) && !_isBookOpen)
        {
            OpenBook();
        }
        else if ((Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.Escape)) && _isBookOpen)
        {
            CloseBook();
        }
    }

    // 新增类型判断方法
    private MonoBehaviour GetCurrentPlayerController()
    {
        // 优先查找PlayerController_02
        var controller02 = FindObjectOfType<PlayerController_02>();
        if (controller02 != null) return controller02;

        // 其次查找PlayerController
        var controller01 = FindObjectOfType<PlayerController>();
        return controller01;
    }

    void SwitchCategory(KnowledgeCategory newCategory)
    {
        CloseDetail();

        _currentCategory = newCategory;
        UpdateCategoryVisual();
        RefreshEntries();
    }

    void UpdateCategoryVisual()
    {
        // 更新分类插图
        var categoryItem = KnowledgeManager.Instance.GetCollectedItems()
            .FirstOrDefault(item => item.category == _currentCategory);

        categoryIllustration.sprite = categoryItem?.categoryIllustration ?? categorySprites[(int)_currentCategory];

        // 更新分类
        UpdateCategoryIcon();
        UpdateCategoryTitle();
    }

    void UpdateCategoryIcon()
    {
        if (categoryIcon == null || categoryIcons == null || categoryIcons.Length == 0) return;

        // 根据当前分类设置对应图标
        categoryIcon.sprite = categoryIcons[(int)_currentCategory];

        // 确保图标可见
        categoryIcon.gameObject.SetActive(true);
    }

    void UpdateCategoryTitle()
    {
        if (categoryTitleText != null && _categoryNames.ContainsKey(_currentCategory))
        {
            categoryTitleText.text = _categoryNames[_currentCategory];

            // 可选：添加动态效果（图标和标题一起动画）
            StartCoroutine(AnimateTitleAndIconChange());
        }
    }

    IEnumerator AnimateTitleAndIconChange()
    {
        if (categoryIcon == null) yield break;

        // 初始状态
        categoryTitleText.transform.localScale = Vector3.zero;
        categoryIcon.transform.localScale = Vector3.zero;

        // 缩放动画
        float duration = 0.3f;
        float timer = 0f;

        while (timer < duration)
        {
            float progress = timer / duration;
            categoryTitleText.transform.localScale = Vector3.Lerp(
                Vector3.zero,
                Vector3.one,
                EaseOutBack(progress)
            );
            categoryIcon.transform.localScale = Vector3.Lerp(
                Vector3.zero,
                Vector3.one,
                EaseOutBack(progress)
            );

            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        categoryTitleText.transform.localScale = Vector3.one;
        categoryIcon.transform.localScale = Vector3.one;
    }

    public void OpenBook()
    {
        // 添加关键检查
        if (bookAnimationObject == null || closeAnimationObject == null || bookCanvas == null)
        {
            Debug.LogError("动画对象未初始化!");
            return;
        }

        if (EventSystem.current == null)
        {
            Debug.LogError("EventSystem未找到!");
            return;
        }

        if (GetEventSystem() == null)
        {
            Debug.LogError("无法获取EventSystem!");
            return;
        }

        if (_isAnimating || _isBookOpen) return; // 防止重复打开

        _isBookOpen = true;
        _isAnimating = true; // 标记动画开始

        Time.timeScale = 0;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // 禁用玩家控制
        SetPlayerControl(false);

        // 启动动画协程
        StartCoroutine(PlayOpenAnimation());
    }

    IEnumerator PlayOpenAnimation()
    {
        closeAnimationObject.SetActive(false);
        // 重置动画初始状态
        bookAnimationObject.transform.localScale = Vector3.zero;
        bookAnimationObject.SetActive(true);

        float timer = 0f;
        while (timer < openAnimationDuration)
        {
            // 使用缓动函数实现弹性效果
            float progress = EaseOutBack(timer / openAnimationDuration);
            bookAnimationObject.transform.localScale = Vector3.LerpUnclamped(
                Vector3.zero,
                Vector3.one,
                progress
            );

            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        // 确保最终状态
        bookAnimationObject.transform.localScale = Vector3.one;

        // 显示实际UI
        bookCanvas.gameObject.SetActive(true);
        bookCanvas.alpha = 1;
        bookCanvas.blocksRaycasts = true;

        mainPanel.SetActive(true);
        detailPanel.SetActive(false);

        // 替换为安全调用
        EventSystem currentES = GetEventSystem();
        if (currentES != null)
        {
            currentES.SetSelectedGameObject(null);
        }

        RefreshEntries();

        // 隐藏动画对象
        bookAnimationObject.SetActive(false);
        _isAnimating = false; // 标记动画结束
    }

    public void CloseBook()
    {
        if (!_isBookOpen || _isAnimating) return;

        _isAnimating = true;
        StartCoroutine(PlayCloseAnimation());
    }

    void RefreshEntries()
    {
        // 清空现有条目
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        // 获取当前分类的知识
        var items = KnowledgeManager.Instance.GetCollectedItems()
            .Where(item => item.category == _currentCategory)
            .ToList();

        // 生成条目
        foreach (var item in items)
        {
            GameObject entry = Instantiate(entryPrefab, contentParent);
            entry.GetComponent<KnowledgeEntry>().Initialize(item, this);
        }
    }

    public void ShowDetail(KnowledgeItem item)
    {
        mainPanel.SetActive(false);
        detailPanel.SetActive(true);

        detailTitle.text = item.title;
        detailDescription.text = item.description;
        detailImage.sprite = item.detailSprite;

        // 布局优化
        LayoutRebuilder.ForceRebuildLayoutImmediate(detailPanel.GetComponent<RectTransform>());
        
    }

    public void CloseDetail()
    {
        detailPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    // 封装玩家控制逻辑
    private void SetPlayerControl(bool enable)
    {
        var currentController = GetCurrentPlayerController();
        if (currentController != null)
        {
            var field = currentController.GetType().GetField("_canControl",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);
            field?.SetValue(currentController, enable);
        }
    }

    // 新增弹性缓动函数
    private float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1;
        return 1 + c3 * Mathf.Pow(t - 1, 3) + c1 * Mathf.Pow(t - 1, 2);
    }

    // 新增关闭动画协程
    IEnumerator PlayCloseAnimation()
    {
        // 隐藏实际UI
        bookCanvas.gameObject.SetActive(false);

        // 显示关闭动画对象并重置状态
        closeAnimationObject.transform.localScale = Vector3.one;
        closeAnimationObject.SetActive(true);

        float timer = 0f;
        while (timer < closeAnimationDuration)
        {
            // 使用反向缓动函数
            float progress = EaseInBack(timer / closeAnimationDuration);
            closeAnimationObject.transform.localScale = Vector3.LerpUnclamped(
                Vector3.one,
                Vector3.zero,
                progress
            );

            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        // 清理动画对象
        closeAnimationObject.SetActive(false);

        // 恢复游戏状态
        Time.timeScale = 1;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        SetPlayerControl(true);

        // 重置状态
        _isBookOpen = false;
        _isAnimating = false;

        // 清理输入 - 使用安全调用
        EventSystem currentES = GetEventSystem();
        if (currentES != null)
        {
            currentES.SetSelectedGameObject(null);
        }

        CloseDetail();
        Input.ResetInputAxes();
    }

    // 新增缓动函数
    private float EaseInBack(float t)
    {
        const float c1 = 1.70158f;
        return c1 * t * t * t - c1 * t * t;
    }

    private EventSystem GetEventSystem()
    {
        // 优先使用现有有效引用
        if (eventSystem != null && eventSystem.gameObject.activeInHierarchy)
        {
            return eventSystem;
        }

        // 重新查找当前场景的EventSystem
        eventSystem = FindObjectOfType<EventSystem>();

        // 如果场景中没有，创建临时EventSystem
        if (eventSystem == null)
        {
            Debug.LogWarning("未找到EventSystem，创建临时实例");
            GameObject esObj = new GameObject("TempEventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<StandaloneInputModule>();
            eventSystem = esObj.GetComponent<EventSystem>();
        }

        return eventSystem;
    }

    // 在BookUIController类中添加
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 重置EventSystem引用
        eventSystem = null;

        // 重置UI状态
        if (bookCanvas != null)
        {
            bookCanvas.gameObject.SetActive(false);
        }
        _isBookOpen = false;
        _isAnimating = false;

        // 调试信息
        Debug.Log($"场景加载完成: {scene.name}, 重置EventSystem");
    }
}