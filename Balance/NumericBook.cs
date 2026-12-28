namespace Milimoe.OshimaGameModules.Balance
{
    /// <summary>
    /// 数值覆盖表：按拥有者 Id（角色 / 技能 / 物品等）与键名查值。
    /// <para/>未覆盖的键由调用方返回代码默认值（= Oshima 基线）。
    /// </summary>
    public sealed class NumericBook
    {
        private readonly Dictionary<long, Dictionary<string, double>> _values = [];

        /// <summary>
        /// 已有覆盖记录的拥有者数量。
        /// </summary>
        public int OwnerCount => _values.Count;

        public bool HasOwner(long ownerId)
        {
            return _values.ContainsKey(ownerId);
        }

        public NumericBook Set(long ownerId, string key, double value)
        {
            if (!_values.TryGetValue(ownerId, out Dictionary<string, double>? entries))
            {
                entries = [];
                _values[ownerId] = entries;
            }
            entries[key] = value;
            return this;
        }

        public bool TryGet(long ownerId, string key, out double value)
        {
            if (_values.TryGetValue(ownerId, out Dictionary<string, double>? entries) && entries.TryGetValue(key, out value))
            {
                return true;
            }
            value = 0;
            return false;
        }

        public double Get(long ownerId, string key, double fallback)
        {
            return TryGet(ownerId, key, out double value) ? value : fallback;
        }

        public IReadOnlyDictionary<string, double>? GetEntries(long ownerId)
        {
            return _values.TryGetValue(ownerId, out Dictionary<string, double>? entries) ? entries : null;
        }
    }
}
