using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

public enum EmojiAnimationType
{
    None,
    ScaleBounce,
    Shake,
    PopInOut
}

public class EmojiPopupController : MonoBehaviour
{
    public Image emojiImage;
    public RectTransform emojiRect;
    private Vector3 originalScale;

    void Awake()
    {
        originalScale = emojiRect.localScale;
        emojiImage.gameObject.SetActive(false);
    }

    // 修改后的播放方法
    public void PlayEmoji(Sprite sprite, EmojiAnimationType animType, float duration, Vector2 position)
    {
        // 先停止所有动画
        StopEmoji();

        // 设置位置
        emojiRect.anchoredPosition = position;
        emojiImage.gameObject.SetActive(true);

        // 原有静态表情逻辑
        emojiImage.sprite = sprite;
        PlayDOTweenAnimation(animType, duration);
    }

    // 提取原有动画逻辑
    private void PlayDOTweenAnimation(EmojiAnimationType animType, float duration)
    {
        switch (animType)
        {
            case EmojiAnimationType.ScaleBounce:
                emojiRect.localScale = Vector3.zero;
                emojiRect.DOScale(originalScale * 1.2f, 0.2f)
                    .SetEase(Ease.OutBack)
                    .OnComplete(() => emojiRect.DOScale(originalScale, 0.1f));
                break;

            case EmojiAnimationType.Shake:
                emojiRect.DOShakePosition(duration, 30f, 20);
                break;

            case EmojiAnimationType.PopInOut:
                emojiRect.localScale = Vector3.zero;
                emojiRect.DOScale(originalScale, 0.3f)
                    .SetEase(Ease.OutBounce)
                    .OnComplete(() =>
                        emojiRect.DOScale(Vector3.zero, 0.3f)
                            .SetDelay(duration - 0.6f)
                    );
                break;
        }

        if (animType != EmojiAnimationType.PopInOut)
        {
            DOVirtual.DelayedCall(duration, () => emojiImage.gameObject.SetActive(false));
        }
    }


    public void StopEmoji()
    {
        // 停止DOTween动画
        emojiRect.DOKill();
        emojiImage.gameObject.SetActive(false);
    }
}