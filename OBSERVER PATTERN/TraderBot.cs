namespace Lab_Modul06
{
    // Конкретный наблюдатель - Трейдер-Бот
    public class TraderBot : IObserver
    {
        private readonly string _name;
        private readonly decimal _buyThreshold;
        private readonly decimal _sellThreshold;

        public TraderBot(string name, decimal buyThreshold, decimal sellThreshold)
        {
            _name = name;
            _buyThreshold = buyThreshold;
            _sellThreshold = sellThreshold;
        }

        public void Update(Stock stock)
        {
            Console.WriteLine($"  -> [Трейдер-Бот {_name}] Получил данные по {stock.Symbol} с ценой {stock.Price:F2} тг");
            if (stock.Price < _buyThreshold)
            {
                Console.WriteLine($"    -> [Трейдер-Бот {_name}] РЕШЕНИЕ: КУПИТЬ {stock.Symbol}, так как цена ниже порога {_buyThreshold:F2} тг");
            }
            else if (stock.Price > _sellThreshold)
            {
                Console.WriteLine($"    -> [Трейдер-Бот {_name}] РЕШЕНИЕ: ПРОДАТЬ {stock.Symbol}, так как цена выше порога {_sellThreshold:F2} тг");
            }
        }
    }
}