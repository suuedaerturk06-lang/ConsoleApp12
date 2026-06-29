using System;

namespace RestoranSiparisOtomasyonu
{
    public class Drink : MenuItem
    {
        public bool IsCold { get; set; }

        public Drink(string name, double price, int basePreparationTime, bool isCold = true)
            : base(name, price, basePreparationTime)
        {
            IsCold = isCold;
        }

        public override int GetTotalPreparationTime()
        {
            return BasePreparationTime;
        }
    }
}