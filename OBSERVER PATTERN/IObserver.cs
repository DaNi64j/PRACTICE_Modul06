namespace Lab_Modul06
{
    // Интерфейс для всех наблюдателей
    public interface IObserver
    {
        void Update(Stock stock);
    }
}