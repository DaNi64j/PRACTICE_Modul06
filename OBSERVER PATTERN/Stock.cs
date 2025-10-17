namespace Lab_Modul06
{
    // Вспомогательный класс для хранения данных об акции
    public class Stock
    {
        public string Symbol { get; }
        public decimal Price { get; private set; }

        public Stock(string symbol, decimal initialPrice)
        {
            Symbol = symbol;
            Price = initialPrice;
        }

        public void UpdatePrice(decimal newPrice)
        {
            Price = newPrice;
        }
    }
}