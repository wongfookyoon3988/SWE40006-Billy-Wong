using System;

namespace ClassLibrary1
{
    public class CurrencyRates
    {
        // Store currency rates
        private decimal audToMyr = 3.00m;  // 1 AUD = 3.00 MYR
        private decimal audToCny = 4.67m;  // 1 AUD = 4.67 CNY

        public decimal GetRate(string from, string to)
        {
            from = from.ToUpper();
            to = to.ToUpper();

            if (from == "AUD" && to == "MYR")
                return audToMyr;

            if (from == "MYR" && to == "AUD")
                return 1 / audToMyr;

            if (from == "AUD" && to == "CNY")
                return audToCny;

            if (from == "CNY" && to == "AUD")
                return 1 / audToCny;

            if (from == "MYR" && to == "CNY")
                return audToCny / audToMyr;

            if (from == "CNY" && to == "MYR")
                return audToMyr / audToCny;

            throw new Exception("Rate not found for " + from + " to " + to);
        }
    }
}
