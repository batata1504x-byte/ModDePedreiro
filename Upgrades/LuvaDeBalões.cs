using BTD_Mod_Helper.Api.Display;
using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Unity;
using Il2CppAssets.Scripts.Unity.Display;
using ModDePedreiro;
using ModDePedreiro.Upgrades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ModDePedreiro.Upgrades
{
    internal class LuvaDeBalões : ModUpgrade<LuvaDeMacaco>
    {
        public override int Path => TOP;

        public override int Tier => 1;

        public override string Icon => "100"; //lembra desse, é de mudar o ICON do ataque

        public override int Cost => 320;

        public override string Description => "Uma luva feita de balões, os bloons vão sentir medo que só a peste.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            var attackModel = towerModel.GetAttackModel();
            var weaponModel = towerModel.GetWeapon();
            var projectileModel = weaponModel.projectile;

            //colocando arma (((lambrar de trocar por bola)))

            //towerModel.range += 10;
            //attackModel.range += 10;

            //Velocidade de ataque
            weaponModel.rate *= 0.75f;

            //tá dano com piercing
            projectileModel.pierce += 2;
            projectileModel.GetDamageModel().damage += 2;
        }
        internal class LuvaDeBalõesDisplay : ModTowerCustomDisplay<LuvaDeMacaco>
        {
            public override string AssetBundleName => "pedreiro111";

            public override string PrefabName => "Luva-000";

            public override void ModifyDisplayNode(UnityDisplayNode node)
            {
                foreach (var meshRenderer in node.GetMeshRenderers())
                {
                    meshRenderer.ApplyOutlineShader();

                    meshRenderer.SetOutlineColor(new Color(108 / 255f, 0 / 255f, 0 / 255f));
                }
            }

            public override bool UseForTower(params int[] tiers)
            {
                return tiers.Sum() >= 1;
            }
        }

    }
}


