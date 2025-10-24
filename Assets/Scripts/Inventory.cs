using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    private HashSet<GameObject> items = new HashSet<GameObject>();

    public void addItem(GameObject item)
    {
        items.Add(item);
    }
    public void removeItem(GameObject item)
    {
        items.Remove(item);
    }
    public bool hasItem(GameObject item)
    {
        return items.Contains(item);

    }
}
