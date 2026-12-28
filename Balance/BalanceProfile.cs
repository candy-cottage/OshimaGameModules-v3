using FunGame.Core.Model.Framework;

namespace Milimoe.OshimaGameModules.Balance
{
    /// <summary>
    /// 数值档：一份独立的平衡常数实例 + 一本数值覆盖表。
    /// <para/>宿主在加载期（模块 Load / 工厂注册 / 内容构造之前）调用一次
    /// <see cref="OshimaBalanceProfiles.Apply(BalanceProfile)"/> 选定档位；
    /// 此后所有构造的实体都捕获该档的平衡常数实例，模组数值按该实例反查数值表。
    /// </summary>
    public sealed class BalanceProfile
    {
        /// <summary>
        /// 档位 Id（"oshima" / "trpg"），写入存档用于版本校验。
        /// </summary>
        public string Id { get; }

        /// <summary>
        /// 档位数据版本（同档调平衡时递增）。
        /// </summary>
        public int Version { get; }

        /// <summary>
        /// 该档的平衡常数实例（独立构造，不与其他档共享可变集合）。
        /// </summary>
        public EquilibriumConstant Equilibrium { get; }

        /// <summary>
        /// 该档的数值覆盖表（为空表示全部取代码默认值 = Oshima 基线）。
        /// </summary>
        public NumericBook Numbers { get; }

        /// <summary>
        /// 内容启用清单（null 表示全部启用）；仅在两档内容范围不同时使用。
        /// </summary>
        public IReadOnlySet<long>? EnabledContentIds { get; }

        public BalanceProfile(string id, int version, EquilibriumConstant equilibrium, NumericBook numbers, IReadOnlySet<long>? enabledContentIds = null)
        {
            Id = id;
            Version = version;
            Equilibrium = equilibrium;
            Numbers = numbers;
            EnabledContentIds = enabledContentIds;
        }
    }
}
