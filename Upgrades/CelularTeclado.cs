using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Unity;

namespace ModDePedreiro.Upgrades
{
    internal class CelularTeclado : ModUpgrade<LuvaDeMacaco>
    {
        public override int Path => MIDDLE;

        public override int Tier => 1;

        public override int Cost => 150;

        public override string Icon => "010"; 
        public override string DisplayName => "Celular com Teclado";

        public override string Description => "O melhor do planeta, que o vendedor tinha.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            towerModel.range += 15;
        }
    }
}
