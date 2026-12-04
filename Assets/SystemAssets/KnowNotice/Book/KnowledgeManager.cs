// KnowledgeManager.cs
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnowledgeManager : MonoBehaviour
{
    public static KnowledgeManager Instance;

    [SerializeField] private List<KnowledgeItem> allKnowledge;
    private readonly HashSet<string> _collectedIDs = new();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 跨场景保持
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CollectKnowledge(string id)
    {
        if (_collectedIDs.Add(id))
        {
            // 添加延迟确保UI就绪
            StartCoroutine(DelayedShowPopup(id));
        }
    }

    private IEnumerator DelayedShowPopup(string id)
    {
        // 等待渲染完成
        yield return new WaitForEndOfFrame();

        var item = allKnowledge.Find(k => k.knowledgeID == id);
        if (item != null && CollectionPopup.Instance != null)
        {
            CollectionPopup.Instance.Show(item);
        }
    }

    public List<KnowledgeItem> GetCollectedItems()
    {
        return allKnowledge.FindAll(k => _collectedIDs.Contains(k.knowledgeID));
    }
}