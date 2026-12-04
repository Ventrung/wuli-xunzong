using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemTrigger : MonoBehaviour
{
    private ItemUI _itemUI;

    void Start()
    {
        _itemUI = GetComponent<ItemUI>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            _itemUI.SetUIVisible(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            _itemUI.SetUIVisible(false);
    }
}
