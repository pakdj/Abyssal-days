using UnityEngine;

namespace AbyssalDays
{
    public class AbilityLoadoutManager : MonoBehaviour
    {
        [Header("Player References")]
        public PlayerMovement playerMovement;
        public GrapplePull2D grapplePull;

        [Header("Default Stats")]
        public int defaultMaxJumps = 2;

        [Header("Attack Input")]
        public KeyCode attackSkillKey = KeyCode.E;

        [Header("Currently Equipped (Read-Only View)")]
        public AbilityData equippedPassive;
        public AbilityData equippedAttackSkill;

        private float nextAttackTime;

        void Update()
        {
            if (equippedAttackSkill != null && Input.GetKeyDown(attackSkillKey))
            {
                TryUseAttackSkill();
            }
        }

        public void EquipAbility(AbilityData ability)
        {
            if (ability == null)
                return;

            if (ability.category == AbilityCategory.Passive)
            {
                // Remove old passive effects before applying the new one
                if (equippedPassive != null)
                    RemovePassiveEffect(equippedPassive);

                equippedPassive = ability;
                ApplyPassiveEffect(ability);
            }
            else if (ability.category == AbilityCategory.AttackSkill)
            {
                equippedAttackSkill = ability;
            }
        }

        public void UnequipCategory(AbilityCategory category)
        {
            if (category == AbilityCategory.Passive && equippedPassive != null)
            {
                RemovePassiveEffect(equippedPassive);
                equippedPassive = null;
            }
            else if (category == AbilityCategory.AttackSkill)
            {
                equippedAttackSkill = null;
            }
        }

        private void ApplyPassiveEffect(AbilityData passive)
        {
            switch (passive.abilityType)
            {
                case AbilityType.TripleJump:
                    if (playerMovement != null)
                        playerMovement.SetMaxJumps(defaultMaxJumps + passive.bonusJumps);
                    break;

                case AbilityType.GrapplePull:
                    if (grapplePull != null)
                        grapplePull.SetGrappleEquipped(true);
                    break;

                case AbilityType.FlashStep:
                    if (playerMovement != null)
                        playerMovement.SetFlashStepEquipped(true);
                    break;
            }
        }

        private void RemovePassiveEffect(AbilityData passive)
        {
            switch (passive.abilityType)
            {
                case AbilityType.TripleJump:
                    if (playerMovement != null)
                        playerMovement.SetMaxJumps(defaultMaxJumps);
                    break;

                case AbilityType.GrapplePull:
                    if (grapplePull != null)
                        grapplePull.SetGrappleEquipped(false);
                    break;

                case AbilityType.FlashStep:
                    if (playerMovement != null)
                        playerMovement.SetFlashStepEquipped(false);
                    break;
            }
        }

        private void TryUseAttackSkill()
        {
            if (Time.time < nextAttackTime)
                return;

            nextAttackTime = Time.time + equippedAttackSkill.cooldown;

            switch (equippedAttackSkill.abilityType)
            {
                // Add your attack skill behaviors here:
                // case AbilityType.DashSlash:
                //     PerformDashSlash(equippedAttackSkill.damage);
                //     break;

                default:
                    Debug.Log($"Used attack skill: {equippedAttackSkill.abilityName} (Damage: {equippedAttackSkill.damage})");
                    break;
            }
        }
    }
}