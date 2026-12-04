using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public Texture2D cursorTexture;
    public CursorMode cursorMode = CursorMode.Auto;
    public Vector2 hotSpot = Vector2.zero;

    void Start()
    {
        // 使用Resources.Load动态加载纹理（确保纹理在Assets/Resources文件夹下）
        //cursorTexture = Resources.Load<Texture2D>("Cursors");

        if (cursorTexture != null)
        {
            Cursor.SetCursor(cursorTexture, hotSpot, cursorMode);
        }
        else
        {
            Debug.LogError("无法加载鼠标纹理！请检查Resources路径和名称。");
        }
    }
}