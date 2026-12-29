using FunGame.Core.Library.Constant;
using FunGame.Core.Model.ClassPlan;
using FunGame.Core.Model.Framework;

namespace Milimoe.OshimaGameModules.Balance.Profiles.Trpg
{
    /// <summary>
    /// TRPG 档（新游戏《筽祀牻》）：12 级 / 每级 1 职业点 / EP 100 / 三位数以内数值。
    /// <para/>起点来自 <c>docs/roguelite-game/oshima-trpg-numbers-feasibility.md §4</c>；
    /// 角色表首行（心音）为该文档的验收基线，其余角色为首版换算（待数值设计定稿）。
    /// </summary>
    internal static class TrpgProfile
    {
        public const int Version = 1;

        public static BalanceProfile Build()
        {
            return new BalanceProfile(
                OshimaBalanceProfiles.TrpgId,
                Version,
                BuildEquilibrium(),
                BuildNumbers());
        }

        private static EquilibriumConstant BuildEquilibrium()
        {
            EquilibriumConstant eq = new()
            {
                // 等级与突破
                MaxLevel = 12,
                UseLevelBreak = true,
                LevelBreakList = [6, 12],
                EXPUpperLimit = BuildExpUpperLimit(),

                // 职业点数与兼职：副职 2 级开放（1 级只有 1 职业点，2 级起可兼职；
                // 12 点由玩家在主副职间分配，早期可各点 1 级保留流派方向，1+1+1 是养成策略而非 1 级规则）
                ClassPointsGetterList = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12],
                MaxClassLevel = 10,
                MinCharacterLevelForMulticlass = 2,
                MinLevelCanModifyDefaultClass = 6,
                MaxClassCount = 0,
                InitialAllocationOnlyForFirstClass = true,
                InitialAttributeBudget = new ClassAttributeBudget(12, 1.0, limited: true),
                NumericBoostBudget = new ClassAttributeBudget(3, 0.3, limited: false),
                // ClassLevelUpRewards 沿用默认 1–10 级路线图（结构适用，额度随上面两行预算生效）

                // EP 与获能
                MaxEP = 100,
                DamageGetEPFactor = 0.1,
                DamageGetEPMax = 10,
                TakenDamageGetEPFactor = 0.05,
                TakenDamageGetEPMax = 5,

                // 属性 ↔ 资源、等级 → 资源
                STRtoHPFactor = 2,
                INTtoMPFactor = 2,
                // TRPG 不使用物理护甲 / 魔法抗性：STR→DEF 置 0 使 DEF=0、PDR 基数为 0；
                // 减伤改由 Core 的固定减伤 FPDR / FMDR 承担（伤害 = Max(0, 期望伤害 - 对应固定减伤)）
                STRtoDEFFactor = 0,
                LevelToHPFactor = 2,
                HPGrowthFactor = 0.25,
                LevelToMPFactor = 1,
                MPGrowthFactor = 0.25,
                LevelToATKFactor = 1,
                ATKGrowthFactor = 0,

                // 初始护甲置 0（不使用护甲）；速度参数
                InitialDEF = 0,
                SPDUpperLimit = 60,
                AGItoSPDMultiplier = 1,

                // 属性 → 百分比乘子：按 TRPG 属性量级（3–25）重定，约为 Oshima 原值的 5 倍，
                // 使二位数属性下的暴击 / 闪避 / 冷却缩减 / 减耗等仍有意义
                INTtoCastMPReduce = 0.006,
                INTtoCastEPReduce = 0.004,
                INTtoCDRMultiplier = 0.012,
                INTtoAccelerationCoefficientMultiplier = 0.006,
                AGItoCritRateMultiplier = 0.012,
                AGItoEvadeRateMultiplier = 0.009,
                STRtoCritDMGMultiplier = 0.028,
                STRtoExemptionRateMultiplier = 0.004,
                AGItoExemptionRateMultiplier = 0.004,
                INTtoExemptionRateMultiplier = 0.004,
                // 生命回复：TRPG 下每个时间单位都有 1–3 点回复过于强力（心音 HP 30–129），
                // 初始 HR 与 STR→HR 换算均置 0（HP 恢复交给技能 / 物品的 ExHR 与持续回复效果）
                STRtoHRFactor = 0,
                // 魔法回复暂沿用 Core 默认；若与 HP 同口径收紧，可一并改为 0（见初始 MR）
                INTtoMRFactor = 0.1,

                // 时制与魔法类型；InGameMaterial 未设置，沿用 Core 默认（新游戏自定）
                InGameTime = "秒",
                UseMagicType = [MagicType.None]
            };
            return eq;
        }

        /// <summary>
        /// 12 级经验表（占位：数值待 TRPG 数值设计补齐；末级填极大值表示封顶）。
        /// </summary>
        private static Dictionary<int, double> BuildExpUpperLimit()
        {
            return new()
            {
                { 1, 100 }, { 2, 140 }, { 3, 180 }, { 4, 220 }, { 5, 260 }, { 6, 320 },
                { 7, 360 }, { 8, 420 }, { 9, 480 }, { 10, 540 }, { 11, 600 }, { 12, 9999999999999 }
            };
        }

        /// <summary>
        /// 角色面板数值表（key 为角色 Id）。
        /// <para/>心音 = 可行性文档 §4 验收基线；其余 17 名角色为首版换算
        /// （属性 ≈ Oshima ÷ 2 且初始封顶 12、成长封顶 1.0；HP/MP ≈ ÷ 4.5；ATK ≈ ÷ 2；
        /// 初始 SPD 统一 20、HR 0、MR 1、基础物理减伤取原 Lv1 DEF 取整、基础魔法减伤暂为 0），
        /// 待策划按"属性二位数、HP 30–130、MP 18–62、ATK 21–43"口径校平定稿。
        /// 表中 fpdr / fmdr 是**基础减伤**（不随等级成长）；力量/智力带来的成长另由隐藏被动
        /// <see cref="TrpgPanelPassive"/> 动态叠加（FPDR += floor(STR×0.2)，FMDR += floor(INT×0.1)）。
        /// </summary>
        private static NumericBook BuildNumbers()
        {
            NumericBook book = new();

            // 心音（Id 2）：可行性文档 §4 验收基线（Lv1 HP30/MP18/ATK21/物减5/魔减0/SPD29；Lv12 HP129/MP62/ATK43/SPD40）
            AddCharacter(book, 2, hp: 20, mp: 12, atk: 12, str: 5, strGrowth: 1, agi: 9, agiGrowth: 1, intel: 3, intGrowth: 0, fpdr: 5);

            // 其余可玩角色（首版换算，待平衡；fpdr 取旧 TRPG 面板 Lv1 DEF = 2 + STR×0.5 的四舍五入值）
            AddCharacter(book, 1, hp: 19, mp: 4, atk: 13, str: 12, strGrowth: 1, agi: 0, agiGrowth: 0, intel: 0, intGrowth: 0, fpdr: 8);
            AddCharacter(book, 3, hp: 23, mp: 12, atk: 12, str: 6, strGrowth: 0.9, agi: 5, agiGrowth: 0.3, intel: 5, intGrowth: 0.4, fpdr: 5);
            AddCharacter(book, 4, hp: 26, mp: 18, atk: 9, str: 3, strGrowth: 0.3, agi: 4, agiGrowth: 0.4, intel: 9, intGrowth: 0.9, fpdr: 4);
            AddCharacter(book, 5, hp: 17, mp: 20, atk: 8, str: 0, strGrowth: 0, agi: 0, agiGrowth: 0, intel: 12, intGrowth: 1, fpdr: 2);
            AddCharacter(book, 6, hp: 27, mp: 4, atk: 11, str: 4, strGrowth: 0.5, agi: 11, agiGrowth: 0.9, intel: 1, intGrowth: 0.1, fpdr: 4);
            AddCharacter(book, 7, hp: 21, mp: 8, atk: 10, str: 4, strGrowth: 0.2, agi: 8, agiGrowth: 1, intel: 4, intGrowth: 0.2, fpdr: 4);
            AddCharacter(book, 8, hp: 24, mp: 18, atk: 13, str: 3, strGrowth: 0.3, agi: 2, agiGrowth: 0.3, intel: 10, intGrowth: 1, fpdr: 4);
            AddCharacter(book, 9, hp: 22, mp: 10, atk: 9, str: 0, strGrowth: 0, agi: 8, agiGrowth: 0.8, intel: 8, intGrowth: 0.8, fpdr: 2);
            AddCharacter(book, 10, hp: 21, mp: 6, atk: 14, str: 11, strGrowth: 1, agi: 2, agiGrowth: 0.3, intel: 2, intGrowth: 0.3, fpdr: 8);
            AddCharacter(book, 11, hp: 14, mp: 5, atk: 11, str: 5, strGrowth: 0.5, agi: 10, agiGrowth: 1, intel: 0, intGrowth: 0, fpdr: 5);
            AddCharacter(book, 12, hp: 20, mp: 9, atk: 10, str: 7, strGrowth: 0.8, agi: 7, agiGrowth: 0.6, intel: 2, intGrowth: 0.2, fpdr: 6);
            AddCharacter(book, 13, hp: 23, mp: 14, atk: 10, str: 4, strGrowth: 0.4, agi: 7, agiGrowth: 0.8, intel: 5, intGrowth: 0.4, fpdr: 4);
            AddCharacter(book, 14, hp: 20, mp: 17, atk: 10, str: 5, strGrowth: 0.5, agi: 5, agiGrowth: 0.3, intel: 6, intGrowth: 0.8, fpdr: 5);
            AddCharacter(book, 15, hp: 21, mp: 12, atk: 13, str: 8, strGrowth: 0.7, agi: 4, agiGrowth: 0.5, intel: 4, intGrowth: 0.3, fpdr: 6);
            AddCharacter(book, 16, hp: 22, mp: 9, atk: 14, str: 7, strGrowth: 0.9, agi: 6, agiGrowth: 0.6, intel: 2, intGrowth: 0.1, fpdr: 6);
            AddCharacter(book, 17, hp: 22, mp: 10, atk: 11, str: 6, strGrowth: 0.4, agi: 8, agiGrowth: 1, intel: 2, intGrowth: 0.2, fpdr: 5);
            AddCharacter(book, 18, hp: 18, mp: 16, atk: 12, str: 3, strGrowth: 0.3, agi: 6, agiGrowth: 0.6, intel: 7, intGrowth: 0.7, fpdr: 4);

            return book;
        }

        private static void AddCharacter(
            NumericBook book, long id,
            double hp, double mp, double atk,
            double str, double strGrowth,
            double agi, double agiGrowth,
            double intel, double intGrowth,
            double fpdr, double fmdr = 0,
            double spd = 20, double hr = 0, double mr = 1)
        {
            book
                .Set(id, CharacterNumbers.InitialHP, hp)
                .Set(id, CharacterNumbers.InitialMP, mp)
                .Set(id, CharacterNumbers.InitialATK, atk)
                .Set(id, CharacterNumbers.InitialSTR, str)
                .Set(id, CharacterNumbers.STRGrowth, strGrowth)
                .Set(id, CharacterNumbers.InitialAGI, agi)
                .Set(id, CharacterNumbers.AGIGrowth, agiGrowth)
                .Set(id, CharacterNumbers.InitialINT, intel)
                .Set(id, CharacterNumbers.INTGrowth, intGrowth)
                .Set(id, CharacterNumbers.InitialSPD, spd)
                .Set(id, CharacterNumbers.InitialHR, hr)
                .Set(id, CharacterNumbers.InitialMR, mr)
                .Set(id, CharacterNumbers.FPDR, fpdr)
                .Set(id, CharacterNumbers.FMDR, fmdr);
        }
    }
}
