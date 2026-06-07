using UnityEngine;

public class InventoryItem
{
    public GameObject worldObject;
    public RenderTexture thumbnail;
    public string itemName;
    public Vector3 originalScale;

    public InventoryItem(GameObject obj)
    {
        worldObject = obj;
        itemName = obj.name;
        originalScale = obj.transform.lossyScale;
    }
}