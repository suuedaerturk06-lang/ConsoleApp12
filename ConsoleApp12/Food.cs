using System;

namespace RestoranSiparisOtomasyonu
{
    public class Food : MenuItem
    {
        public Food(string name, double price, int basePreparationTime)
            : base(name, price, basePreparationTime) { }

        public override int GetTotalPreparationTime()
        {
            return BasePreparationTime + 3;
        }
    }
}