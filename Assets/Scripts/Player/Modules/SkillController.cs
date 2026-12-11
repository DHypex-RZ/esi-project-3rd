using Gameplay;
using UnityEngine;
using UnityEngine.UI;
using UI;

namespace Player.Modules
{
    public class SkillController: ModuleController
    {
        [SerializeField] Button healUpgrade;
        [SerializeField] Button hpUpgrade;
        [SerializeField] Button skillUpgrade;
        bool _canUpgrade;

        internal bool HasUpgradeButtons => healUpgrade != null && hpUpgrade != null && skillUpgrade != null;

        internal void BindUpgradeButtons(Button heal, Button hp, Button skill)
        {
            healUpgrade = heal;
            hpUpgrade = hp;
            skillUpgrade = skill;
            ResetUpgradeOptions();
        }

        internal void ResetUpgradeOptions()
        {
            _canUpgrade = true;
            healUpgrade.interactable = true;
            hpUpgrade.interactable = true;
            skillUpgrade.interactable = controller.special.count != 4;
        }

        void Update()
        {
            if (controller.special.count == 4) skillUpgrade.interactable = false;
        }

        public void Upgrade(int upgrade)
        {
            if (!_canUpgrade) return;

            switch (upgrade)
            {
                case 1:
                    controller.health.ReceiveHeal(100);
                    break;
                case 2:
                    controller.health.UpgradeHealth();
                    break;
                case 3:
                    controller.special.Upgrade();
                    break;
                default:
                    return;
            }

            _canUpgrade = false;
            healUpgrade.interactable = hpUpgrade.interactable = skillUpgrade.interactable = false;
            MenuController.Menu.SkillMenu(false);
            GeneratorController.Generator.ResumeAfterSkillSelection();
        }
    }
}