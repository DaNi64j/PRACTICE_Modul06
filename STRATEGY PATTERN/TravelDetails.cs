namespace Lab_Modul06
{
    // Вспомогательный класс для хранения данных о поездке
    public class TravelDetails
    {
        public double Distance { get; set; }
        public int Passengers { get; set; }
        public string ServiceClass { get; set; } // "Economy" или "Business"
        public bool IsChild { get; set; }
        public double BaggageWeight { get; set; }
    }
}