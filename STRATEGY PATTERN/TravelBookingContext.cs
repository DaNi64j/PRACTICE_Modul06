namespace Lab_Modul06
{
    // Контекст, который использует выбранную стратегию
    public class TravelBookingContext
    {
        private ICostCalculationStrategy _strategy;

        public void SetStrategy(ICostCalculationStrategy strategy)
        {
            _strategy = strategy;
        }

        public decimal CalculateTravelCost(TravelDetails details)
        {
            if (_strategy == null)
            {
                throw new InvalidOperationException("Стратегия расчета не установлена.");
            }
            if (details.Distance <= 0 || details.Passengers <= 0)
            {
                throw new ArgumentException("Расстояние и количество пассажиров должны быть положительными.");
            }
            return _strategy.CalculateCost(details);
        }
    }
}