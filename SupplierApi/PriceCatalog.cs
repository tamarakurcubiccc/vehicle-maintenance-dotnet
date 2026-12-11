using System.Globalization;

namespace SupplierApi
{
    public class PriceCatalog
    {
        private readonly Dictionary<string, SupplierPrice> prices =
           new(StringComparer.OrdinalIgnoreCase)
           {
               ["OIL-5W30"] = new("OIL-5W30", 13.20m, true),
               ["FLT-OIL"] = new("FLT-OIL", 10.50m, true),
               ["FLT-AIR"] = new("FLT-AIR", 14.00m, true),
               ["FLT-CAB"] = new("FLT-CAB", 12.10m, false),
               ["FLT-FUEL"] = new("FLT-FUEL", 18.90m, true),
               ["BRK-PAD-F"] = new("BRK-PAD-F", 47.50m, true),
               ["BRK-PAD-R"] = new("BRK-PAD-R", 38.00m, true),
               ["BRK-DSC-F"] = new("BRK-DSC-F", 64.00m, false),
               ["SPK-PLG"] = new("SPK-PLG", 8.90m, true),
               ["WPR-BLD"] = new("WPR-BLD", 15.00m, true),
               ["BAT-60AH"] = new("BAT-60AH", 99.00m, true),
               ["BLT-TIM"] = new("BLT-TIM", 172.00m, false),
               ["CLT-FLD"] = new("CLT-FLD", 7.50m, true),
               ["BRK-FLD"] = new("BRK-FLD", 9.40m, true),
               ["THR-STAT"] = new("THR-STAT", 29.00m, true),
               ["WTR-PMP"] = new("WTR-PMP", 88.00m, false),
               ["BLT-AUX"] = new("BLT-AUX", 24.00m, true),
               ["BLB-H7"] = new("BLB-H7", 6.90m, true),
               ["SHK-FRT"] = new("SHK-FRT", 74.00m, true),
               ["ARM-CTL"] = new("ARM-CTL", 55.00m, true),
               ["BRG-WHL"] = new("BRG-WHL", 44.50m, false),
               ["SNS-O2"] = new("SNS-O2", 67.00m, true)
           };

        public SupplierPrice? Get(string code)
        {
            return prices.GetValueOrDefault(code);
        }
        public List<SupplierPrice> GetMany(IEnumerable<string> codes)
        {
            return codes
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Where(c => prices.ContainsKey(c))
                .Select(c => prices[c])
                .ToList();
        }
    }

    public record SupplierPrice(string Code, decimal Price, bool inStock);
}
