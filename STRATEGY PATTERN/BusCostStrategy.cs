namespace Lab_Modul06
{
    // Стратегия для расчета стоимости поездки на автобусе
    public class BusCostStrategy : ICostCalculationStrategy
    {
        public decimal CalculateCost(TravelDetails details)
        {
            decimal cost = (decimal)(details.Distance * 4.0);
            if(details.BaggageWeight > 20)
            {
                cost += (decimal)(details.BaggageWeight - 20) * 5;
            }
            cost *= details.Passengers;
            if (details.IsChild)
            {
                cost *= 0.6m; // 40% скидка
            }
            return cost;
        }
    }
}