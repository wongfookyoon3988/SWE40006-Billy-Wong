using System;
using ClassLibrary1;

namespace ClassLibrary2
{
    public class CurrencyConverter
    {
        private CurrencyRates rates; // Object to get exchange rates

        public CurrencyConverter()
        {
            rates = new CurrencyRates();
        }

        public decimal ConvertCurrency(string from, string to, decimal amount)
        {
            if (amount < 0)
            {
                throw new Exception("Amount cannot be negative");
            }

            decimal rate = rates.GetRate(from, to);
            decimal result = amount * rate;

            // Round to 2 decimal places for currency format
            return Math.Round(result, 2);
        }
    }
}
