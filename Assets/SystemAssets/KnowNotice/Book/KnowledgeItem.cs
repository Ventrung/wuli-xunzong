// KnowledgeItem.cs
using TMPro;
using UnityEngine;

[CreateAssetMenu(menuName = "Knowledge/Item")]
public class KnowledgeItem : ScriptableObject
{
    public string knowledgeID; // 唯一标识符
    public string title;
    [TextArea(5, 10)] public string description;
    public Sprite icon;
    public Sprite detailSprite;
    public KnowledgeCategory category;
    public Sprite categoryIllustration; // 分类专属图片
}