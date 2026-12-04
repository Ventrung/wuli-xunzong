using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Heart : MonoBehaviour
{
    [SerializeField] Image heartImage;
    [SerializeField] Sprite fullHeartSprite;
    [SerializeField] Sprite emptyHeartSprite;

    public void UpdateHealth(bool isFull)
    {
        heartImage.sprite = isFull ? fullHeartSprite : emptyHeartSprite;
    }
}
