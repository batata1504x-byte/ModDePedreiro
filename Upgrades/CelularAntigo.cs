using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModDePedreiro.Upgrades
{
    internal class CelularAntigo : ModUpgrade<LuvaDeMacaco>
    {
        public override int Path => MIDDLE;

        public override int Tier => 2;

        public override int Cost => 350;

        public override string Icon => "020";
        public override string DisplayName => "Celular anos 2000";

        public override string Description => "Esse dá para baixar TIKTOK, graças a Deus.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            towerModel.range += 15;
            towerModel.AddBehavior(new OverrideCamoDetectionModel(
       "OverrideCamoDetectionModel",
       true));
        }
    }
}
