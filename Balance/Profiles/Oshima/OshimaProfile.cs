using FunGame.Core.Library.Constant;
using FunGame.Core.Model.Framework;

namespace Milimoe.OshimaGameModules.Balance.Profiles.Oshima
{
    /// <summary>
    /// Oshima 存量档：Core 默认常数 + 原 SkillModule.AfterLoad 的三项事实默认值（秒 / 钻石 / 无魔法类型）。
    /// <para/>数值表为空：所有模组数值读取都回落到代码默认值，逐位复现现状。
    /// </summary>
    internal static class OshimaProfile
    {
        public const int Version = 1;

        public static BalanceProfile Build()
        {
            EquilibriumConstant equilibrium = new();
            equilibrium.InGameTime = "秒";
            equilibrium.InGameMaterial = "钻石";
            equilibrium.UseMagicType = [MagicType.None];
            return new BalanceProfile(OshimaBalanceProfiles.OshimaId, Version, equilibrium, new NumericBook());
        }
    }
}
