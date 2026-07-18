using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Attack;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Emissions;
using Il2CppAssets.Scripts.Unity;


namespace ModDePedreiro.Upgrades
{
    internal class LuvaDeEspinhos : ModUpgrade<LuvaDeMacaco>
    {
        public override int Path => TOP;

        public override int Tier => 2;

        public override string Icon => "200"; //lembra desse, é de mudar o ICON do ataque

        public override int Cost => 450;

        public override string DisplayName => "Luva De Pregos";

        public override string Description => "Pregos devem dar mais dano, meu chefi.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            var weaponModel = towerModel.GetWeapon();
            var attackModel = towerModel.GetAttackModel();
            var projectileModel = weaponModel.projectile;
            projectileModel.pierce += 2;
            projectileModel.GetDamageModel().damage += 2;

            // Multi-shot
            // weaponModel.emission = new ArcEmissionModel("ArcEmissionModel_", 2, 0f, 25f, null, false, false);

            attackModel.AddWeapon(Game.instance.model.GetTowerFromId("EngineerMonkey").GetWeapon().Duplicate());
            projectileModel.ApplyDisplay<LuvaDeMacacoProjectileDisplay>();

        }
    }
}
