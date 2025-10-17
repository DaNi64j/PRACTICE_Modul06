namespace Lab_Modul06
{
    // Стратегия для расчета стоимости перелета на самолете
    public class AirplaneCostStrategy : ICostCalculationStrategy
    {
        public decimal CalculateCost(TravelDetails details)
        {
            decimal cost = (decimal)(details.Distance * 25.5);
            if (details.ServiceClass.Equals("Business", StringComparison.OrdinalIgnoreCase))
            {
                cost *= 1.8m;
            }
            cost += (decimal)details.BaggageWeight * 50;
            cost *= details.Passengers;
            if (details.IsChild)
            {
                cost *= 0.7m; // 30% скидка
            }
            return cost;
        }
    }
}