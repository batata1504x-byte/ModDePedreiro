using BTD_Mod_Helper.Api.Display;
using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Unity.Display;
using ModDePedreiro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ModDePedreiro
{
    internal class LuvaDeMacacoDisplay : ModTowerCustomDisplay<LuvaDeMacaco>
    {
        public override string AssetBundleName => "pedreiro111";

        public override string PrefabName => "LuvaDePedreiro";

        public override void ModifyDisplayNode(UnityDisplayNode node)
        {
            foreach (var meshRenderer in node.GetMeshRenderers())
            {
                meshRenderer.ApplyOutlineShader();
                meshRenderer.SetOutlineColor(new Color(108 / 255f, 0 / 255f, 0 / 255f));
            }

            var animator = node.GetComponentInChildren<Animator>(true);
        }

        public override bool UseForTower(params int[] tiers)
        {
            return tiers.Sum() <= 0;
        }
    }
}

internal class LuvaDeMacacoProjectileDisplay : ModDisplay
{
    public override string BaseDisplay => Generic2dDisplay;

    public override void ModifyDisplayNode(UnityDisplayNode node)
    {
        Set2DTexture(node, "BolaDardo");
    }
}