using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemManger : MonoBehaviour
{
    public static ItemManger instance;
    public Dictionary<Item, int> itemList = new();

    private void Awake()
    {
        if (instance == null)   instance = this;
        else   Destroy(gameObject);
    }

    public int GetItemCount(Item item)
    {
        if (itemList.ContainsKey(item))
        {
            return itemList[item];
        }
        return 0;
    }
}
