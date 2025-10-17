namespace Lab_Modul06
{
    // Конкретный субъект - Биржа
    public class StockExchange : ISubject
    {
        private readonly Dictionary<string, Stock> _stocks = new Dictionary<string, Stock>();
        private readonly Dictionary<string, List<IObserver>> _observers = new Dictionary<string, List<IObserver>>();

        public void AddStock(Stock stock)
        {
            if (!_stocks.ContainsKey(stock.Symbol))
            {
                _stocks[stock.Symbol] = stock;
                _observers[stock.Symbol] = new List<IObserver>();
                Console.WriteLine($"[Биржа] Добавлена новая акция: {stock.Symbol}");
            }
        }

        public void RegisterObserver(IObserver observer, string stockSymbol)
        {
            if (_observers.ContainsKey(stockSymbol) && !_observers[stockSymbol].Contains(observer))
            {
                _observers[stockSymbol].Add(observer);
                Console.WriteLine($"[Биржа] Наблюдатель {observer.GetType().Name} подписался на {stockSymbol}.");
            }
        }

        public void RemoveObserver(IObserver observer, string stockSymbol)
        {
            if (_observers.ContainsKey(stockSymbol) && _observers[stockSymbol].Contains(observer))
            {
                _observers[stockSymbol].Remove(observer);
                Console.WriteLine($"[Биржа] Наблюдатель {observer.GetType().Name} отписался от {stockSymbol}.");
            }
        }

        public void NotifyObservers(string stockSymbol)
        {
            if (_stocks.ContainsKey(stockSymbol))
            {
                Stock stock = _stocks[stockSymbol];
                foreach (var observer in _observers[stockSymbol])
                {
                    observer.Update(stock);
                }
            }
        }

        public void SetStockPrice(string symbol, decimal newPrice)
        {
            if (_stocks.ContainsKey(symbol))
            {
                _stocks[symbol].UpdatePrice(newPrice);
                // ИЗМЕНЕНО: Заменили формат ":C" на ":F2" и добавили "тг"
                Console.WriteLine($"\n[Биржа] ЦЕНА ИЗМЕНИЛАСЬ: {symbol} теперь стоит {newPrice:F2} тг");
                NotifyObservers(symbol);
            }
        }
    }
}