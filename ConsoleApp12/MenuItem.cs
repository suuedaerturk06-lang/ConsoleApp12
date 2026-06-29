using System;

namespace RestoranSiparisOtomasyonu
{
    public abstract class MenuItem
    {
        
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
        public int BasePreparationTime { get; set; }

        protected MenuItem(string name, double price, int basePreparationTime)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "İsimsiz Ürün" : name;
            Price = price < 0 ? 0 : price;
            BasePreparationTime = basePreparationTime < 0 ? 0 : basePreparationTime;
        }

        public virtual int GetTotalPreparationTime()
        {
            return BasePreparationTime;
        }

        public virtual double GetFinalPrice()
        {
            return Price;
        }
    }
}