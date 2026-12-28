using System.Runtime.CompilerServices;
using FunGame.Core.Library.Constant;
using FunGame.Core.Model.Framework;
using Milimoe.OshimaGameModules.Balance.Profiles.Oshima;
using Milimoe.OshimaGameModules.Balance.Profiles.Trpg;

namespace Milimoe.OshimaGameModules.Balance
{
    /// <summary>
    /// 数值档注册表：模组在同一份内容上提供 Oshima 存量档与 TRPG 档。
    /// <para/>宿主在加载期调用 <see cref="Apply(BalanceProfile)"/> 选定档位；
    /// 以全局平衡常数实例作为句柄，经 <see cref="Resolve(EquilibriumConstant)"/> 反查数值表。
    /// </summary>
    public static class OshimaBalanceProfiles
    {
        public const string OshimaId = "oshima";
        public const string TrpgId = "trpg";

        private static readonly ConditionalWeakTable<EquilibriumConstant, BalanceProfile> Registry = new();

        public static BalanceProfile Oshima { get; } = OshimaProfile.Build();
        public static BalanceProfile Trpg { get; } = TrpgProfile.Build();

        static OshimaBalanceProfiles()
        {
            Registry.Add(Oshima.Equilibrium, Oshima);
            Registry.Add(Trpg.Equilibrium, Trpg);
        }

        /// <summary>
        /// 加载期选档：把全局平衡常数设为该档的独立实例。
        /// <para/>必须在任何模块 Load / 工厂注册 / 内容实体构造之前调用一次；
        /// 之后不再改动全局（运行期改档会污染同档其他实体）。
        /// </summary>
        public static void Apply(BalanceProfile profile)
        {
            General.GameplayEquilibriumConstant = profile.Equilibrium;
        }

        /// <summary>
        /// 按档位 Id（不区分大小写）查找已注册的档位。
        /// </summary>
        public static bool TryGet(string id, out BalanceProfile profile)
        {
            if (string.Equals(id, Oshima.Id, StringComparison.OrdinalIgnoreCase))
            {
                profile = Oshima;
                return true;
            }
            if (string.Equals(id, Trpg.Id, StringComparison.OrdinalIgnoreCase))
            {
                profile = Trpg;
                return true;
            }
            profile = null!;
            return false;
        }

        /// <summary>
        /// 以平衡常数实例反查数值档；未注册的实例（如 Core 默认实例、测试自建实例）
        /// 返回 null，调用方按代码默认值（Oshima 基线）处理。
        /// </summary>
        public static BalanceProfile? Resolve(EquilibriumConstant? equilibrium)
        {
            if (equilibrium == null)
            {
                return null;
            }
            return Registry.TryGetValue(equilibrium, out BalanceProfile? profile) ? profile : null;
        }

        /// <summary>
        /// 以当前全局平衡常数反查数值档。
        /// </summary>
        public static BalanceProfile? ResolveCurrent()
        {
            return Resolve(General.GameplayEquilibriumConstant);
        }
    }
}
