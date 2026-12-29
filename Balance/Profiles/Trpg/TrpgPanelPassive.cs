using FunGame.Core.Entity;
using FunGame.Core.Library.Constant;
using FunGame.Core.Model.EffectContext;

namespace Milimoe.OshimaGameModules.Balance.Profiles.Trpg
{
    /// <summary>
    /// TRPG 数值档隐藏被动：动态调整 Core 中「无成长标尺」的属性面板。
    /// <para/>当前规则：
    /// · 角色面板提供的基础固定减伤（<see cref="Character.FPDR"/> / <see cref="Character.FMDR"/>）不随等级成长；
    /// · 力量额外提供物减：FPDR = floor(STR × 0.2)（5 STR = 1 物减）；
    /// · 智力额外提供魔减：FMDR = floor(INT × 0.1)（10 INT = 1 魔减）。
    /// <para/>采用「增量」写入，保留技能 / 物品对 FPDR、FMDR 的额外加成；后续新增的
    /// Core 无成长属性（如能量回复 ER、穿透等）可在此统一扩展。
    /// 属性→百分比乘子（CDR / 减耗 / 加速 / 暴击 / 闪避 / 暴伤）仍由 EquilibriumConstant 调整，
    /// 沿用 Core 连续公式，整数仅在显示层取整。
    /// </summary>
    internal static class TrpgPanelPassive
    {
        /// <summary>
        /// 把隐藏被动特效挂到角色身上（幂等：已有则不重复添加，仅刷新）。
        /// </summary>
        public static void Attach(Character character, double baseFPDR, double baseFMDR)
        {
            TrpgPanelPassiveEffect? existing = character.Effects.OfType<TrpgPanelPassiveEffect>().FirstOrDefault();
            if (existing != null)
            {
                existing.Refresh(character);
                return;
            }
            TrpgPanelPassiveSkill skill = new(character);
            TrpgPanelPassiveEffect effect = new(skill, baseFPDR, baseFMDR);
            effect.AddToCharacter(character);
        }
    }

    /// <summary>
    /// 隐藏被动的技能载体：不加入角色技能栏，仅用于承载 <see cref="TrpgPanelPassiveEffect"/>（等级恒为 1）。
    /// </summary>
    internal sealed class TrpgPanelPassiveSkill : Skill
    {
        public override long Id => 900001;
        public override string Name => "TRPG 面板成长被动";

        public TrpgPanelPassiveSkill(Character? character = null) : base(SkillType.Passive, character)
        {
            Description = "隐藏被动：按力量/智力动态调整固定减伤（基础减伤不随等级变化）。";
            Level = 1;
        }
    }

    /// <summary>
    /// 隐藏被动特效：只负责写入/回退自身提供的增量，不覆盖技能、物品直接加到角色身上的 FPDR / FMDR。
    /// </summary>
    internal sealed class TrpgPanelPassiveEffect : Effect
    {
        public override long Id => Skill.Id;
        public override string Name => Skill.Name;

        private readonly double _baseFPDR;
        private readonly double _baseFMDR;
        private double _appliedFPDR;
        private double _appliedFMDR;

        public TrpgPanelPassiveEffect(Skill skill, double baseFPDR, double baseFMDR) : base(skill)
        {
            _baseFPDR = baseFPDR;
            _baseFMDR = baseFMDR;
            ForceHideInStatusBar = true;
            DispelType = DispelType.None;
            DispelledType = DispelledType.CannotBeDispelled;
            Description = $"基础减伤：物减 {_baseFPDR:0.##} / 魔减 {_baseFMDR:0.##}；成长：物减 +floor(STR×0.2) = {Math.Floor(Math.Max(0, skill.Character?.STR ?? 0) * 0.2):0.##}，魔减 +floor(INT×0.1) = {Math.Floor(Math.Max(0, skill.Character?.INT ?? 0) * 0.1):0.##}。";
        }

        public override void OnEffectGained(HookContext ctx)
        {
            Refresh(ctx.Trigger as Character ?? Skill.Character);
        }

        public override void OnEffectLost(HookContext ctx)
        {
            Revert(ctx.Trigger as Character ?? Skill.Character);
        }

        public override void OnAttributeChanged(HookContext ctx)
        {
            Refresh(ctx.Trigger as Character ?? Skill.Character);
        }

        public override void OnOwnerLevelUp(LevelUpContext ctx)
        {
            Refresh(ctx.Trigger as Character ?? Skill.Character);
        }

        public override void OnTurnStart(TurnContext ctx)
        {
            Refresh(ctx.Trigger as Character ?? Skill.Character);
        }

        public override double AlterExpectedDamageBeforeCalculation(DamageContext ctx)
        {
            // 伤害结算前兜底刷新：覆盖同回合内临时改变 STR / INT（如增益效果）后立即出手的情况
            Refresh(Skill.Character);
            return 0;
        }

        /// <summary>
        /// 按当前 STR / INT 重新计算成长提供的增量并写入角色面板。
        /// </summary>
        public void Refresh(Character? character)
        {
            if (character == null)
            {
                return;
            }
            double nextFPDR = Math.Floor(Math.Max(0, character.STR) * 0.2);
            double nextFMDR = Math.Floor(Math.Max(0, character.INT) * 0.1);
            if (nextFPDR != _appliedFPDR)
            {
                character.FPDR = Math.Max(0, character.FPDR - _appliedFPDR + nextFPDR);
                _appliedFPDR = nextFPDR;
            }
            if (nextFMDR != _appliedFMDR)
            {
                character.FMDR = Math.Max(0, character.FMDR - _appliedFMDR + nextFMDR);
                _appliedFMDR = nextFMDR;
            }
        }

        /// <summary>
        /// 特效失去时回退自身提供的增量（保留基础减伤与技能/物品加成）。
        /// </summary>
        private void Revert(Character? character)
        {
            if (character == null)
            {
                return;
            }
            if (_appliedFPDR != 0)
            {
                character.FPDR = Math.Max(0, character.FPDR - _appliedFPDR);
                _appliedFPDR = 0;
            }
            if (_appliedFMDR != 0)
            {
                character.FMDR = Math.Max(0, character.FMDR - _appliedFMDR);
                _appliedFMDR = 0;
            }
        }
    }
}
