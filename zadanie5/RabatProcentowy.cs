using System;

namespace Zadanie5
{
    public class RabatProcentowy : IRabat
    {
        private readonly double procentRabatu;

        public RabatProcentowy(double procentRabatu)
        {
            this.procentRabatu = procentRabatu;
        }

        public double Oblicz(double kwota)
        {
            double kwotaPoRabacie = kwota - (kwota * procentRabatu / 100);
            return Math.Max(0, kwotaPoRabacie);
        }
    }
}
