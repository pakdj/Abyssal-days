using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbyssalDays
{
public class AbilitySlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    public enum SlotRole
    {
        Inventory,
        EquipSlot
    }

    [Header("Slot Configuration")]
    public SlotRole slotRole = SlotRole.Inventory;
    public AbilityCategory allowedCategory = AbilityCategory.Passive;

    [Header("UI References")]
    public Image iconImage;

    [Header("Current Item")]
    public AbilityData currentAbility;

    private AbilityLoadoutManager loadoutManager;
    private Transform rootCanvas;
    private GameObject dragGhost;

        [System.Obsolete]
        void Start()
    {
        loadoutManager = FindFirstObjectByType<AbilityLoadoutManager>();
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
            rootCanvas = canvas.rootCanvas.transform;

        RefreshUI();
    }

    public void SetAbility(AbilityData ability)
    {
        currentAbility = ability;
        RefreshUI();

        if (slotRole == SlotRole.EquipSlot && loadoutManager != null)
        {
            if (currentAbility != null)
                loadoutManager.EquipAbility(currentAbility);
            else
                loadoutManager.UnequipCategory(allowedCategory);
        }
    }

    public void RefreshUI()
    {
        if (iconImage == null)
            return;

        iconImage.sprite = currentAbility != null ? currentAbility.icon : null;
        iconImage.enabled = currentAbility != null && currentAbility.icon != null;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (currentAbility == null || rootCanvas == null)
            return;

        // Create a temporary floating icon so the slot itself stays clean
        dragGhost = new GameObject("DragGhost");
        dragGhost.transform.SetParent(rootCanvas);
        dragGhost.transform.SetAsLastSibling();

        Image ghostImage = dragGhost.AddComponent<Image>();
        ghostImage.sprite = currentAbility.icon;
        ghostImage.raycastTarget = false;

        RectTransform rt = dragGhost.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(64f, 64f);
        dragGhost.transform.position = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragGhost != null)
            dragGhost.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragGhost != null)
            Destroy(dragGhost);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null)
            return;

        AbilitySlotUI sourceSlot = eventData.pointerDrag.GetComponent<AbilitySlotUI>();
        if (sourceSlot == null || sourceSlot == this || sourceSlot.currentAbility == null)
            return;

        AbilityData incoming = sourceSlot.currentAbility;
        AbilityData existing = currentAbility;

        // Enforce category rules on equip slots
        if (slotRole == SlotRole.EquipSlot && incoming.category != allowedCategory)
            return;

        // If swapping back into another equip slot, ensure the existing item also fits
        if (sourceSlot.slotRole == SlotRole.EquipSlot && existing != null && existing.category != sourceSlot.allowedCategory)
            return;

        // Swap the two slots
        SetAbility(incoming);
        sourceSlot.SetAbility(existing);
    }
}
}