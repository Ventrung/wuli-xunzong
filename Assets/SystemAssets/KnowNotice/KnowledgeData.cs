using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Knowledge Data")]
public class KnowledgeData : ScriptableObject
{
    public string title;
    [TextArea(5, 10)]
    public string description;
    public Sprite illustration;
}
