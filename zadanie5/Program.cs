using System;
using System.Globalization;

namespace Zadanie5
{
    public class Program
    {
        public static void Main()
        {
            UruchomProgram();
        }

        private static void UruchomProgram()
        {
            double cenaProduktu = PobierzCene();
            WyswietlMenu();
            int wyborRabatu = PobierzWyborUzytkownika();
            IRabat rabat = WybierzRabat(wyborRabatu);
            double nowaCena = rabat.Oblicz(cenaProduktu);

            WyswietlWynik(cenaProduktu, nowaCena);
        }

        private static double PobierzCene()
        {
            while (true)
            {
                Console.Write("Podaj cene produktu: ");
                string wejscie = Console.ReadLine();

                double cena;
                if (CzyPoprawnaKwota(wejscie, out cena) && cena >= 0)
                {
                    return cena;
                }

                Console.WriteLine("Podaj poprawna cene wieksza lub rowna 0.");
            }
        }

        private static void WyswietlMenu()
        {
            Console.WriteLine();
            Console.WriteLine("Wybierz rodzaj rabatu:");
            Console.WriteLine("1 - brak rabatu");
            Console.WriteLine("2 - rabat 10%");
            Console.WriteLine("3 - rabat 20 zl");
        }

        private static int PobierzWyborUzytkownika()
        {
            while (true)
            {
                Console.Write("Twoj wybor: ");
                string wejscie = Console.ReadLine();

                int wybor;
                if (int.TryParse(wejscie, out wybor) && wybor >= 1 && wybor <= 3)
                {
                    return wybor;
                }

                Console.WriteLine("Wybierz opcje 1, 2 lub 3.");
            }
        }

        private static IRabat WybierzRabat(int wybor)
        {
            switch (wybor)
            {
                case 1:
                    return new BrakRabatu();
                case 2:
                    return new RabatProcentowy(10);
                case 3:
                    return new RabatStaly(20);
                default:
                    return new BrakRabatu();
            }
        }

        private static void WyswietlWynik(double cenaPrzedRabatem, double cenaPoRabacie)
        {
            Console.WriteLine();
            Console.WriteLine(string.Format("Cena przed rabatem: {0:F2} zl", cenaPrzedRabatem));
            Console.WriteLine(string.Format("Cena po rabacie: {0:F2} zl", cenaPoRabacie));
        }

        private static bool CzyPoprawnaKwota(string tekst, out double kwota)
        {
            return double.TryParse(tekst, NumberStyles.Number, CultureInfo.CurrentCulture, out kwota)
                || double.TryParse(tekst, NumberStyles.Number, CultureInfo.InvariantCulture, out kwota);
        }
    }
}
