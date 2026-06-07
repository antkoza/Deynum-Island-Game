using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;

    public Transform handPosition;
    public int slotCount = 30;

    InventoryItem[] slots;
    InventoryItem handSlot;

    GameObject ui;
    RawImage[] slotImages;
    Text[] slotLabels;
    RawImage handImage;
    Text handLabel;

    bool isOpen;
    Camera cam;

    InventoryItem dragging;
    int draggingFromSlot = -1;
    bool draggingFromHand;
    GameObject dragIcon;
    RawImage dragIconImage;

    const float SLOT_SIZE = 90f;
    const float PADDING = 10f;
    const int COLS = 10;

    void Awake()
    {
        Instance = this;
        cam = Camera.main;
        slots = new InventoryItem[slotCount];
        BuildUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
            ToggleInventory();

        if (dragging != null)
        {
            dragIcon.GetComponent<RectTransform>().position = Input.mousePosition;

            if (Input.GetMouseButtonUp(0))
                EndDrag();
        }
    }

    void ToggleInventory()
    {
        isOpen = !isOpen;
        ui.SetActive(isOpen);
        Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isOpen;
    }

    public bool HasItemInHand() => handSlot != null;

    public void GrabToHand(GameObject obj)
    {
        if (handSlot != null) DropHandItem();
        var item = new InventoryItem(obj);
        item.thumbnail = ThumbnailCamera.Instance.Capture(obj);
        handSlot = item;
        EquipToHand(obj);
        RefreshHand();
    }

    public void DropHandItem()
    {
        if (handSlot == null) return;
        UnequipFromHand(handSlot.worldObject);
        handSlot.worldObject.SetActive(true);
        handSlot = null;
        RefreshHand();
    }

    void EquipToHand(GameObject obj)
    {
        obj.SetActive(true);
        var rb = obj.GetComponent<Rigidbody>();
        if (rb != null) { rb.isKinematic = true; rb.detectCollisions = false; }
        obj.transform.SetParent(handPosition);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = Quaternion.identity;
        ApplyWorldScale(obj.transform, handSlot.originalScale / 4f);
    }

    void UnequipFromHand(GameObject obj)
    {
        obj.transform.SetParent(null);
        obj.transform.position = cam.transform.position + cam.transform.forward * 2f;
        ApplyWorldScale(obj.transform, handSlot.originalScale);
        var rb = obj.GetComponent<Rigidbody>();
        if (rb != null) { rb.isKinematic = false; rb.detectCollisions = true; }
    }

    void ApplyWorldScale(Transform t, Vector3 worldScale)
    {
        t.localScale = Vector3.one;
        Vector3 parent = t.parent != null ? t.parent.lossyScale : Vector3.one;
        t.localScale = new Vector3(worldScale.x / parent.x, worldScale.y / parent.y, worldScale.z / parent.z);
    }

    bool AddToSlot(InventoryItem item)
    {
        for (int i = 0; i < slotCount; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = item;
                item.worldObject.SetActive(false);
                RefreshSlot(i);
                return true;
            }
        }
        return false;
    }

    void StartDragFromHand()
    {
        if (handSlot == null) return;
        dragging = handSlot;
        draggingFromHand = true;
        draggingFromSlot = -1;
        ShowDragIcon(dragging.thumbnail);
    }

    void StartDragFromSlot(int i)
    {
        if (slots[i] == null) return;
        dragging = slots[i];
        draggingFromSlot = i;
        draggingFromHand = false;
        ShowDragIcon(dragging.thumbnail);
    }

    void EndDrag()
    {
        // check if dropped on hand slot
        if (IsMouseOver(handImage.GetComponent<RectTransform>()))
        {
            if (draggingFromHand)
            {
                // dropped back on hand, do nothing
            }
            else
            {
                // move from inventory slot to hand
                if (handSlot != null)
                {
                    // swap: put current hand item into the vacated slot
                    slots[draggingFromSlot] = handSlot;
                    handSlot.worldObject.SetActive(false);
                    RefreshSlot(draggingFromSlot);
                }
                else
                {
                    slots[draggingFromSlot] = null;
                    RefreshSlot(draggingFromSlot);
                }
                handSlot = dragging;
                EquipToHand(handSlot.worldObject);
                RefreshHand();
            }
        }
        else
        {
            // check if dropped on an inventory slot
            int targetSlot = GetSlotUnderMouse();
            if (targetSlot >= 0)
            {
                if (draggingFromHand)
                {
                    if (slots[targetSlot] == null)
                    {
                        // unequip and store
                        UnequipFromHand(handSlot.worldObject);
                        handSlot.worldObject.SetActive(false);
                        slots[targetSlot] = handSlot;
                        handSlot = null;
                        RefreshSlot(targetSlot);
                        RefreshHand();
                    }
                    else
                    {
                        // swap
                        var tmp = slots[targetSlot];
                        slots[targetSlot] = handSlot;
                        UnequipFromHand(handSlot.worldObject);
                        handSlot.worldObject.SetActive(false);
                        RefreshSlot(targetSlot);
                        handSlot = tmp;
                        EquipToHand(handSlot.worldObject);
                        RefreshHand();
                    }
                }
                else
                {
                    // slot to slot swap
                    var tmp = slots[targetSlot];
                    slots[targetSlot] = dragging;
                    slots[draggingFromSlot] = tmp;
                    RefreshSlot(targetSlot);
                    RefreshSlot(draggingFromSlot);
                }
            }
            // dropped nowhere — return to origin
        }

        dragging = null;
        draggingFromSlot = -1;
        draggingFromHand = false;
        Destroy(dragIcon);
        dragIcon = null;
    }

    void ShowDragIcon(RenderTexture rt)
    {
        dragIcon = new GameObject("DragIcon");
        dragIcon.transform.SetParent(ui.transform.parent, false);
        var rect = dragIcon.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(SLOT_SIZE, SLOT_SIZE);
        dragIconImage = dragIcon.AddComponent<RawImage>();
        dragIconImage.texture = rt;
        dragIconImage.raycastTarget = false;
    }

    bool IsMouseOver(RectTransform rect)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(rect, Input.mousePosition, null);
    }

    int GetSlotUnderMouse()
    {
        for (int i = 0; i < slotCount; i++)
        {
            var rect = slotImages[i].transform.parent.GetComponent<RectTransform>();
            if (IsMouseOver(rect)) return i;
        }
        return -1;
    }

    void RefreshSlot(int i)
    {
        if (slots[i] != null)
        {
            slotImages[i].texture = slots[i].thumbnail;
            slotImages[i].color = Color.white;
            slotLabels[i].text = slots[i].itemName;
        }
        else
        {
            slotImages[i].texture = null;
            slotImages[i].color = new Color(1,1,1,0.05f);
            slotLabels[i].text = "";
        }
    }

    void RefreshHand()
    {
        if (handSlot != null)
        {
            handImage.texture = handSlot.thumbnail;
            handImage.color = Color.white;
            handLabel.text = handSlot.itemName;
        }
        else
        {
            handImage.texture = null;
            handImage.color = new Color(1,1,1,0.05f);
            handLabel.text = "empty";
        }
    }

    void BuildUI()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        var canvasGo = new GameObject("InventoryCanvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        canvasGo.AddComponent<CanvasScaler>();
        canvasGo.AddComponent<GraphicRaycaster>();

        ui = new GameObject("InventoryPanel");
        ui.transform.SetParent(canvas.transform, false);
        var bg = ui.AddComponent<Image>();
        bg.color = new Color(0,0,0,0.88f);

        int rows = Mathf.CeilToInt((float)slotCount / COLS);
        float gridW = COLS * (SLOT_SIZE + PADDING) + PADDING;
        float gridH = rows * (SLOT_SIZE + PADDING) + PADDING + 170f;
        var bgRect = ui.GetComponent<RectTransform>();
        bgRect.sizeDelta = new Vector2(gridW + PADDING * 2, gridH);
        bgRect.anchorMin = bgRect.anchorMax = new Vector2(0.5f, 0.5f);
        bgRect.anchoredPosition = Vector2.zero;

        slotImages = new RawImage[slotCount];
        slotLabels = new Text[slotCount];

        for (int i = 0; i < slotCount; i++)
        {
            int col = i % COLS;
            int row = i / COLS;
            float x = PADDING + col * (SLOT_SIZE + PADDING) - gridW / 2f + SLOT_SIZE / 2f;
            float y = -PADDING - row * (SLOT_SIZE + PADDING) + gridH / 2f - SLOT_SIZE / 2f - 20f;
            CreateSlot(ui.transform, i, new Vector2(x, y));
        }

        // hand slot label
        var hlGo = new GameObject("HandLabel");
        hlGo.transform.SetParent(ui.transform, false);
        var hl = hlGo.AddComponent<Text>();
        hl.text = "HAND";
        hl.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        hl.fontSize = 13;
        hl.color = Color.gray;
        hl.alignment = TextAnchor.MiddleCenter;
        var hlRect = hlGo.GetComponent<RectTransform>();
        hlRect.sizeDelta = new Vector2(SLOT_SIZE, 20f);
        hlRect.anchoredPosition = new Vector2(0, -gridH / 2f + 145f);

        // hand slot
        var handGo = new GameObject("HandSlot");
        handGo.transform.SetParent(ui.transform, false);
        var handRect = handGo.AddComponent<RectTransform>();
        handRect.sizeDelta = new Vector2(SLOT_SIZE, SLOT_SIZE);
        handRect.anchoredPosition = new Vector2(0, -gridH / 2f + 85f);
        var handBg = handGo.AddComponent<Image>();
        handBg.color = new Color(0.4f, 0.3f, 0.1f, 0.9f);

        handImage = new GameObject("HandImg").AddComponent<RawImage>();
        handImage.transform.SetParent(handGo.transform, false);
        var hiRect = handImage.GetComponent<RectTransform>();
        hiRect.sizeDelta = new Vector2(SLOT_SIZE - 10, SLOT_SIZE - 10);
        hiRect.anchoredPosition = Vector2.zero;
        handImage.color = new Color(1,1,1,0.05f);

        var hlGo2 = new GameObject("HandItemLabel");
        hlGo2.transform.SetParent(handGo.transform, false);
        handLabel = hlGo2.AddComponent<Text>();
        handLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        handLabel.fontSize = 10;
        handLabel.color = Color.white;
        handLabel.alignment = TextAnchor.LowerCenter;
        var hlr2 = hlGo2.GetComponent<RectTransform>();
        hlr2.sizeDelta = new Vector2(SLOT_SIZE, 20f);
        hlr2.anchoredPosition = new Vector2(0, -SLOT_SIZE / 2f + 2f);

        // hand slot drag
        var handTrigger = handGo.AddComponent<EventTrigger>();
        var beginDrag = new EventTrigger.Entry { eventID = EventTriggerType.BeginDrag };
        beginDrag.callback.AddListener(_ => StartDragFromHand());
        handTrigger.triggers.Add(beginDrag);

        ui.SetActive(false);
    }

    void CreateSlot(Transform parent, int index, Vector2 pos)
    {
        var go = new GameObject("Slot_" + index);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(SLOT_SIZE, SLOT_SIZE);
        rect.anchoredPosition = pos;
        var bg = go.AddComponent<Image>();
        bg.color = new Color(1,1,1,0.08f);

        var imgGo = new GameObject("Img");
        imgGo.transform.SetParent(go.transform, false);
        slotImages[index] = imgGo.AddComponent<RawImage>();
        var imgRect = imgGo.GetComponent<RectTransform>();
        imgRect.sizeDelta = new Vector2(SLOT_SIZE - 10, SLOT_SIZE - 10);
        imgRect.anchoredPosition = Vector2.zero;
        slotImages[index].color = new Color(1,1,1,0.05f);

        var labelGo = new GameObject("Label");
        labelGo.transform.SetParent(go.transform, false);
        slotLabels[index] = labelGo.AddComponent<Text>();
        slotLabels[index].font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        slotLabels[index].fontSize = 10;
        slotLabels[index].color = Color.white;
        slotLabels[index].alignment = TextAnchor.LowerCenter;
        var labelRect = labelGo.GetComponent<RectTransform>();
        labelRect.sizeDelta = new Vector2(SLOT_SIZE, 20f);
        labelRect.anchoredPosition = new Vector2(0, -SLOT_SIZE / 2f + 2f);

        int i = index;
        var trigger = go.AddComponent<EventTrigger>();
        var beginDrag = new EventTrigger.Entry { eventID = EventTriggerType.BeginDrag };
        beginDrag.callback.AddListener(_ => StartDragFromSlot(i));
        trigger.triggers.Add(beginDrag);
    }
}