using BTD_Mod_Helper.Api.Towers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Unity;

namespace ModDePedreiro.Upgrades
{
    internal class ChuteiraBASE : ModUpgrade<LuvaDeMacaco>
    {
        
            public override int Path => BOTTOM;

            public override int Tier => 1;

            public override int Cost => 300;

            public override string Icon => "001";
            public override string DisplayName => "Chuteleira";

            public override string Description => "Aqui onde termina o Luva e começa o RECEBA.";

            public override void ApplyUpgrade(TowerModel towerModel)
            {
                towerModel.range += 15;
            }
    }
}
