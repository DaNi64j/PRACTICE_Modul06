namespace Lab_Modul06
{
    // Интерфейс для всех стратегий расчета стоимости
    public interface ICostCalculationStrategy
    {
        decimal CalculateCost(TravelDetails details);
    }
}