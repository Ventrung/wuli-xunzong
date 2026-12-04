using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CharacterType
{
    Player,
    NPC
}

[Serializable]
public class DialogNode
{ 
    public CharacterType Type;

    public string characterName;

    [TextArea]
    public string dialog;
}
