namespace Lab_Modul06
{
    // Интерфейс для субъекта (биржи)
    public interface ISubject
    {
        void RegisterObserver(IObserver observer, string stockSymbol);
        void RemoveObserver(IObserver observer, string stockSymbol);
        void NotifyObservers(string stockSymbol);
    }
}