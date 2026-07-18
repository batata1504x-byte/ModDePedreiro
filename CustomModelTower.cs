using BTD_Mod_Helper.Api.Display;
using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.TowerSets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModDePedreiro
{
    internal class CustomModelTower : ModTower
    {
        public override TowerSet TowerSet => TowerSet.Primary;

        public override string BaseTower => TowerType.DartMonkey;

        public override int Cost => 200;

        public override void ModifyBaseTowerModel(TowerModel towerModel)
        {    
        }
    }

    internal class CustomModelDisplay : ModTowerCustomDisplay<CustomModelTower>
    {
        public override string AssetBundleName => "moddepedreiro";

        public override string PrefabName => "BaseDeMacacoModel";

        public override bool UseForTower(params int[] tiers)
        {
            return tiers.Sum() >= 0 ;
        }
    }
}
