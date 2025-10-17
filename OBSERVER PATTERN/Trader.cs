namespace Lab_Modul06
{
    // Конкретный наблюдатель - Трейдер
    public class Trader : IObserver
    {
        private readonly string _name;

        public Trader(string name)
        {
            _name = name;
        }

        public void Update(Stock stock)
        {
            Console.WriteLine($"  -> [Трейдер {_name}] Уведомление: цена на {stock.Symbol} изменилась на {stock.Price:C}");
        }
    }
}