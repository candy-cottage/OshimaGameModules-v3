using FunGame.Core.Entity;
using Milimoe.OshimaGameModules.Balance.Profiles.Trpg;

namespace Milimoe.OshimaGameModules.Balance
{
    /// <summary>
    /// 角色面板数值的查表入口。
    /// <para/>各角色构造函数里的 Initial* / *Growth 赋值是 Oshima 基线（代码默认值）；
    /// 构造末尾调用 <see cref="Apply(Character)"/>，若当前全局常数对应档位的数值表里有该角色，则覆盖为档位数值。
    /// <para/>未注册的平衡常数（如 Core 默认实例、测试自建实例）解析不到档位，保持代码默认值不变。
    /// </summary>
    public static class CharacterNumbers
    {
        public const string InitialHP = "char.hp";
        public const string InitialMP = "char.mp";
        public const string InitialATK = "char.atk";
        public const string InitialSTR = "char.str";
        public const string STRGrowth = "char.strGrowth";
        public const string InitialAGI = "char.agi";
        public const string AGIGrowth = "char.agiGrowth";
        public const string InitialINT = "char.int";
        public const string INTGrowth = "char.intGrowth";
        public const string InitialSPD = "char.spd";
        public const string InitialHR = "char.hr";
        public const string InitialMR = "char.mr";
        public const string FPDR = "char.fpdr";
        public const string FMDR = "char.fmdr";

        private static readonly string[] RequiredKeys =
        [
            InitialHP, InitialMP, InitialATK,
            InitialSTR, STRGrowth,
            InitialAGI, AGIGrowth,
            InitialINT, INTGrowth,
            InitialSPD, InitialHR, InitialMR,
            FPDR, FMDR
        ];

        public static void Apply(Character character)
        {
            BalanceProfile? profile = OshimaBalanceProfiles.Resolve(character.GameplayEquilibriumConstant);
            if (profile == null || !profile.Numbers.HasOwner(character.Id))
            {
                return;
            }

            NumericBook book = profile.Numbers;
            long id = character.Id;
            EnsureComplete(book, id);

            character.InitialHP = book.Get(id, InitialHP, character.InitialHP);
            character.InitialMP = book.Get(id, InitialMP, character.InitialMP);
            character.InitialATK = book.Get(id, InitialATK, character.InitialATK);
            character.InitialSTR = book.Get(id, InitialSTR, character.InitialSTR);
            character.STRGrowth = book.Get(id, STRGrowth, character.STRGrowth);
            character.InitialAGI = book.Get(id, InitialAGI, character.InitialAGI);
            character.AGIGrowth = book.Get(id, AGIGrowth, character.AGIGrowth);
            character.InitialINT = book.Get(id, InitialINT, character.InitialINT);
            character.INTGrowth = book.Get(id, INTGrowth, character.INTGrowth);
            character.InitialSPD = book.Get(id, InitialSPD, character.InitialSPD);
            character.InitialHR = book.Get(id, InitialHR, character.InitialHR);
            character.InitialMR = book.Get(id, InitialMR, character.InitialMR);
            // 基础固定减伤：来自角色面板，不随等级成长；成长部分（STR→FPDR、INT→FMDR）由隐藏被动动态结算
            double baseFPDR = book.Get(id, FPDR, character.FPDR);
            double baseFMDR = book.Get(id, FMDR, character.FMDR);
            character.FPDR = baseFPDR;
            character.FMDR = baseFMDR;
            TrpgPanelPassive.Attach(character, baseFPDR, baseFMDR);
        }

        private static void EnsureComplete(NumericBook book, long id)
        {
            IReadOnlyDictionary<string, double>? entries = book.GetEntries(id);
            if (entries == null || entries.Count == 0)
            {
                return;
            }
            List<string> missing = [.. RequiredKeys.Where(k => !entries.ContainsKey(k))];
            if (missing.Count > 0)
            {
                throw new InvalidOperationException($"数值档对角色 {id} 的面板覆盖不完整，缺少键：{string.Join(", ", missing)}");
            }
        }
    }
}
