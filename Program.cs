using System;

namespace RestauracjaApp
{
    class Zamowienie
    {

        public string NazwaDania { get; set; }
        public double Cena { get; set; }
        public string Status { get; set; }

        public Zamowienie(string nazwaDania, double cena)
        {
            NazwaDania = nazwaDania;
            Cena = cena;
            Status = "Przyjęte";
        }

        public void ZmienStatus(string nowyStatus)
        {
            Status = nowyStatus;
            Console.WriteLine($"[AKTUALIZACJA]: Status zamówienia na '{NazwaDania}' zmieniono na: \"{Status}\"");
        }

        public void WyswietlZamowienie()
        {
            Console.WriteLine("=== ZAMÓWIENIE ===");
            Console.WriteLine($"Danie:  {NazwaDania}");
            Console.WriteLine($"Cena:   {Cena:F2} PLN");
            Console.WriteLine($"Status: {Status}");
            Console.WriteLine("==================");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Zamowienie zamowienie1 = new Zamowienie("Pizza Margherita", 34.50);
            Zamowienie zamowienie2 = new Zamowienie("Burger Wołowy", 42.00);
            Zamowienie zamowienie3 = new Zamowienie("Sałatka Cezar", 29.90);


            Console.WriteLine("--- Test Zamówienia 1 ---");
            zamowienie1.WyswietlZamowienie();
            zamowienie1.ZmienStatus("W trakcie przygotowania");
            zamowienie1.ZmienStatus("Gotowe do odbioru");
            zamowienie1.WyswietlZamowienie();


            Console.WriteLine("\n--- Test Głównego Menu ---");
            zamowienie2.WyswietlZamowienie();
            zamowienie2.ZmienStatus("W trakcie przygotowania");

            Console.WriteLine();
            zamowienie3.WyswietlZamowienie();
        }
    }
}
