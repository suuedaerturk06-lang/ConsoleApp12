using System;

namespace RestoranSiparisOtomasyonu
{
    public interface IOrder
    {
        void AddItem(MenuItem item);
        void RemoveItem(MenuItem item);
        double CalculateTotalPrice();
        int CalculateTotalTime();
        void PrintReceipt();
    }
}