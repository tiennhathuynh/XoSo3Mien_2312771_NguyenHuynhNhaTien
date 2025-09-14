using System;
using System.Collections.Generic;
using System.Linq;

namespace WindowsFormsApp1
{
    public class LocalData
    {
        // Region -> Date -> Prize -> Numbers
        private readonly Dictionary<string, Dictionary<DateTime, Dictionary<string, List<string>>>> store =
            new Dictionary<string, Dictionary<DateTime, Dictionary<string, List<string>>>>(StringComparer.OrdinalIgnoreCase);

        public bool Save(string region, DateTime date, Dictionary<string, List<string>> data, bool overwrite)
        {
            if (string.IsNullOrWhiteSpace(region) || data == null) return false;
            region = region.Trim();
            if (!store.ContainsKey(region)) store[region] = new Dictionary<DateTime, Dictionary<string, List<string>>>();
            if (store[region].ContainsKey(date))
            {
                if (!overwrite) return false;
                store[region][date] = Clone(data);
                return true;
            }
            store[region][date] = Clone(data);
            return true;
        }

        public Dictionary<string, List<string>> Get(string region, DateTime date)
        {
            region = region ?? "";
            if (store.ContainsKey(region) && store[region].ContainsKey(date))
                return Clone(store[region][date]);
            return null;
        }

        public bool Delete(string region, DateTime date)
        {
            region = region ?? "";
            if (store.ContainsKey(region) && store[region].ContainsKey(date))
            {
                store[region].Remove(date);
                return true;
            }
            return false;
        }

        private Dictionary<string, List<string>> Clone(Dictionary<string, List<string>> src)
        {
            var d = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var kv in src)
                d[kv.Key] = new List<string>(kv.Value ?? new List<string>());
            return d;
        }
    }
}