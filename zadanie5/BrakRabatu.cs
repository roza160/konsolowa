using System;

namespace Zadanie5
{
    public class BrakRabatu : IRabat
    {
        public double Oblicz(double kwota)
        {
            return Math.Max(0, kwota);
        }
    }
}
