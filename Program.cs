namespace Lab_Modul06
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\nВЫБЕРИТЕ ПАТТЕРН ДЛЯ ТЕСТИРОВАНИЯ:");
                Console.WriteLine("1. Strategy (Бронирование путешествий)");
                Console.WriteLine("2. Observer (Биржевые торги)");
                Console.WriteLine("0. Выход");
                Console.Write("\nВаш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TestStrategy();
                        break;
                    case "2":
                        TestObserver();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }

        static void TestStrategy()
        {
            Console.WriteLine("\n=== ТЕСТ STRATEGY (БРОНИРОВАНИЕ) ===");
            var context = new TravelBookingContext();
            var details = new TravelDetails();

            try
            {
                Console.WriteLine("Выберите тип транспорта: 1-Самолет, 2-Поезд, 3-Автобус");
                string transportChoice = Console.ReadLine();
                switch (transportChoice)
                {
                    case "1": context.SetStrategy(new AirplaneCostStrategy()); break;
                    case "2": context.SetStrategy(new TrainCostStrategy()); break;
                    case "3": context.SetStrategy(new BusCostStrategy()); break;
                    default: Console.WriteLine("Неверный выбор транспорта."); return;
                }
                
                Console.Write("Введите расстояние (км): ");
                details.Distance = double.Parse(Console.ReadLine());
                Console.Write("Введите количество пассажиров: ");
                details.Passengers = int.Parse(Console.ReadLine());
                Console.Write("Введите вес багажа (кг): ");
                details.BaggageWeight = double.Parse(Console.ReadLine());
                Console.Write("Класс обслуживания (Economy/Business): ");
                details.ServiceClass = Console.ReadLine();
                Console.Write("Есть ли детский билет? (да/нет): ");
                details.IsChild = Console.ReadLine().Trim().Equals("да", StringComparison.OrdinalIgnoreCase);

                decimal totalCost = context.CalculateTravelCost(details);
                Console.WriteLine($"\nИТОГОВАЯ СТОИМОСТЬ ПОЕЗДКИ: {totalCost:F2} у.е.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }
        }

        static void TestObserver()
        {
            Console.WriteLine("\n=== ТЕСТ OBSERVER (БИРЖА) ===");
            
            var exchange = new StockExchange();
            exchange.AddStock(new Stock("GOOGL", 1500.00m));
            exchange.AddStock(new Stock("AAPL", 350.50m));
            
            var trader1 = new Trader("Даниил");
            var robot1 = new TraderBot("AlphaBot", 340.00m, 360.00m);
            
            Console.WriteLine("\n--- Фаза 1: Подписка наблюдателей ---");
            exchange.RegisterObserver(trader1, "GOOGL");
            exchange.RegisterObserver(trader1, "AAPL");
            exchange.RegisterObserver(robot1, "AAPL");
            
            Console.WriteLine("\n--- Фаза 2: Изменение цен ---");
            exchange.SetStockPrice("GOOGL", 1525.00m);
            exchange.SetStockPrice("AAPL", 335.00m);
            
            Console.WriteLine("\n--- Фаза 3: Отписка и новое изменение ---");
            exchange.RemoveObserver(trader1, "AAPL");
            exchange.SetStockPrice("AAPL", 365.20m);
        }
    }
}