global using BTD_Mod_Helper.Extensions;
using MelonLoader;
using BTD_Mod_Helper;
using ModDePedreiro;

[assembly: MelonInfo(typeof(ModDePedreiro.ModDePedreiro), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace ModDePedreiro;

public class ModDePedreiro : BloonsTD6Mod
{
    public override void OnApplicationStart()
    {
        ModHelper.Msg<ModDePedreiro>("ModDePedreiro loaded!");
    }
}