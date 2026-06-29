using System;
using System.Collections.Generic;

namespace RestoranSiparisOtomasyonu
{
    class Program
    {
        static void Main(string[] args)
        {
            List<MenuItem> menu = new List<MenuItem>()
            {
                new Food("Adana Kebap", 330.00, 15),
                new Food("Burger Menü", 220.00, 12),
                new Drink("Kola", 60.00, 2),
                new Drink("Ayran", 35.00, 1),
                new Dessert("Fıstıklı Baklava", 300.00, 5)
            };

            Random rand = new Random();
            IOrder garsonPaneli = new Order(rand.Next(1000, 9999));

            bool active = true;
            while (active)
            {
                try
                {
                    Console.WriteLine("--- REZERVASYON VE SİPARİŞ OTOMASYONU PANELİ ---");
                    Console.WriteLine("1 - Menüyü Listele ve Siparişe Ürün Ekle");
                    Console.WriteLine("2 - Siparişten Ürün Çıkar (Dinamik Düzenleme)");
                    Console.WriteLine("3 - Güncel Fişi ve Hesaplamaları Görüntüle");
                    Console.WriteLine("4 - Siparişi Kapat ve Çıkış Yap");
                    Console.Write("Yapmak istediğiniz işlem numarasını giriniz: ");

                    string inputChoice = Console.ReadLine();
                    Console.WriteLine();

                    switch (inputChoice)
                    {
                        case "1":
                            Console.WriteLine("----- MEVCUT SİSTEM MENÜSÜ -----");
                            for (int i = 0; i < menu.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {menu[i].Name,-18} | Fiyat: {menu[i].GetFinalPrice(),7:C2} | Süre: {menu[i].GetTotalPreparationTime()} dk");
                            }
                            Console.Write("\nEklenecek ürün numarasını seçin: ");

                            if (int.TryParse(Console.ReadLine(), out int menuIdx) && menuIdx > 0 && menuIdx <= menu.Count)
                            {
                                garsonPaneli.AddItem(menu[menuIdx - 1]);
                            }
                            else
                            {
                                Console.WriteLine("[HATA] Geçersiz menü numarası girdiniz! İşlem iptal edildi.");
                            }
                            break;

                        case "2":
                            var currentOrder = garsonPaneli as Order;
                            if (currentOrder == null || currentOrder.Items.Count == 0)
                            {
                                Console.WriteLine("[UYARI] Siparişinizde çıkarılabilecek hiçbir ürün yok!");
                                break;
                            }

                            Console.WriteLine("----- SİPARİŞİNİZDEKİ AKTİF ÜRÜNLER -----");
                            for (int i = 0; i < currentOrder.Items.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {currentOrder.Items[i].Name}");
                            }
                            Console.Write("\nÇıkarılacak ürün numarasını seçin: ");

                            if (int.TryParse(Console.ReadLine(), out int removeIdx) && removeIdx > 0 && removeIdx <= currentOrder.Items.Count)
                            {
                                garsonPaneli.RemoveItem(currentOrder.Items[removeIdx - 1]);
                            }
                            else
                            {
                                Console.WriteLine("[HATA] Geçersiz ürün numarası girdiniz!");
                            }
                            break;

                        case "3":
                            garsonPaneli.PrintReceipt();
                            break;

                        case "4":
                            Console.WriteLine("Sipariş başarıyla sonlandırıldı. Fiş dökümü alınıyor...");
                            garsonPaneli.PrintReceipt();
                            active = false;
                            break;

                        default:
                            Console.WriteLine("[HATA] Lütfen menüdeki 1-4 arası seçeneklerden birini giriniz.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[SİSTEMİK HATA] İşlem sırasında bir hata oluştu: {ex.Message}");
                }

                if (active)
                {
                    Console.WriteLine("\nDevam etmek için bir tuşa basınız...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
    }
}