using System;

namespace Zadanie5
{
    public class RabatStaly : IRabat
    {
        private readonly double wartoscRabatu;

        public RabatStaly(double wartoscRabatu)
        {
            this.wartoscRabatu = wartoscRabatu;
        }

        public double Oblicz(double kwota)
        {
            double kwotaPoRabacie = kwota - wartoscRabatu;
            return Math.Max(0, kwotaPoRabacie);
        }
    }
}
