using System;
using System.Collections.Generic;

namespace RestoranSiparisOtomasyonu
{
    public class Order : IOrder
    {
        private readonly List<MenuItem> _items = new List<MenuItem>();
        public int OrderId { get; private set; }

        public Order(int orderId)
        {
            OrderId = orderId;
        }

        public IReadOnlyList<MenuItem> Items => _items;

        public void AddItem(MenuItem item)
        {
            if (item == null)
            {
                Console.WriteLine("[HATA] Geçersiz veya boş ürün eklenemez!");
                return;
            }
            _items.Add(item);
            Console.WriteLine($"[+] {item.Name} siparişe eklendi.");
        }

        public void RemoveItem(MenuItem item)
        {
            if (item == null) return;

            if (_items.Contains(item))
            {
                _items.Remove(item);
                Console.WriteLine($"[-] {item.Name} siparişten çıkarıldı.");
            }
            else
            {
                Console.WriteLine($"[UYARI] {item.Name} siparişinizde zaten bulunmuyor!");
            }
        }

        public double CalculateTotalPrice()
        {
            double total = 0;
            foreach (var item in _items)
            {
                total += item.GetFinalPrice();
            }
            return total;
        }

        public int CalculateTotalTime()
        {
            int totalTime = 0;
            foreach (var item in _items)
            {
                totalTime += item.GetTotalPreparationTime();
            }
            return totalTime;
        }

        public void PrintReceipt()
        {
            Console.WriteLine("\n=========================================");
            Console.WriteLine($"       RESTORAN SİPARİŞ FİŞİ (No: #{OrderId})");
            Console.WriteLine("=========================================");

            if (_items.Count == 0)
            {
                Console.WriteLine(" Siparişte henüz bir ürün bulunmuyor.");
                Console.WriteLine("=========================================\n");
                return;
            }

            foreach (var item in _items)
            {
                Console.WriteLine($"- {item.Name,-18} | Süre: {item.GetTotalPreparationTime(),2} dk | Fiyat: {item.GetFinalPrice(),7:C2}");
            }

            Console.WriteLine("-----------------------------------------");
            Console.WriteLine($"Tahmini Hazırlanma Süresi : {CalculateTotalTime()} dk");
            Console.WriteLine($"Genel Toplam Tutar         : {CalculateTotalPrice(),7:C2}");
            Console.WriteLine("=========================================\n");
        }
    }
}