using System.Collections.Generic;
using UnityEngine;

namespace AbyssalDays
{
    public class AbilityInventoryMenu : MonoBehaviour
    {
        [Header("Menu Panel")]
        public GameObject menuPanel;
        public KeyCode toggleKey = KeyCode.Tab;

        [Header("Unlocked Abilities")]
        public List<AbilityData> unlockedAbilities = new List<AbilityData>();

        [Header("Grid Slots")]
        public List<AbilitySlotUI> inventorySlots = new List<AbilitySlotUI>();

        void Start()
        {
            PopulateInventory();

            if (menuPanel != null)
                menuPanel.SetActive(false);
        }

        void Update()
        {
            if (Input.GetKeyDown(toggleKey) && menuPanel != null)
            {
                menuPanel.SetActive(!menuPanel.activeSelf);
            }
        }

        public void PopulateInventory()
        {
            for (int i = 0; i < inventorySlots.Count; i++)
            {
                if (inventorySlots[i] == null)
                    continue;

                if (i < unlockedAbilities.Count)
                    inventorySlots[i].SetAbility(unlockedAbilities[i]);
                else
                    inventorySlots[i].SetAbility(null);
            }
        }

        // Call this when the player unlocks a new passive or attack skill in-game
        public void UnlockNewAbility(AbilityData newAbility)
        {
            if (newAbility == null || unlockedAbilities.Contains(newAbility))
                return;

            unlockedAbilities.Add(newAbility);

            foreach (AbilitySlotUI slot in inventorySlots)
            {
                if (slot != null && slot.currentAbility == null)
                {
                    slot.SetAbility(newAbility);
                    return;
                }
            }
        }
    }
}