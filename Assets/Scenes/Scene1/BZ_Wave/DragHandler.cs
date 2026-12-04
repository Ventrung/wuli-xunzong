using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragHandler : MonoBehaviour
{
    private bool _isDragging = false;
    private Vector3 _offset;

    void Update()
    {
        if (_isDragging)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector3(mousePos.x + _offset.x, mousePos.y + _offset.y, 0);
        }
    }

    void OnMouseDown()
    {
        _offset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        _isDragging = true;
    }

    void OnMouseUp()
    {
        _isDragging = false;
    }
}
