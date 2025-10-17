namespace Lab_Modul06
{
    // Стратегия для расчета стоимости поездки на поезде
    public class TrainCostStrategy : ICostCalculationStrategy
    {
        public decimal CalculateCost(TravelDetails details)
        {
            decimal cost = (decimal)(details.Distance * 7.2);
            if (details.ServiceClass.Equals("Business", StringComparison.OrdinalIgnoreCase))
            {
                cost *= 1.5m;
            }
            cost += (decimal)details.BaggageWeight * 10;
            cost *= details.Passengers;
            if (details.IsChild)
            {
                cost *= 0.5m; // 50% скидка
            }
            return cost;
        }
    }
}