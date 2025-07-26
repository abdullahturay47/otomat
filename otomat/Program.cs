using System;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace otomat
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //### **Geliştirilmiş Otomat Projesi (Admin Paneli Dahil)**

            //#### **Proje Amacı:**
            //            Bir otomat programı tasarlayarak kullanıcıdan içecek seçimi ve ödeme almayı simüle edin. Ayrıca bir admin paneli ekleyerek ürün ekleme, silme ve güncelleme işlemlerini yapabilme özelliği sağlayın.


            //            -- -

            //#### **Proje Adımları:**

            //### **Kullanıcı İşlemleri:**
            //            1. * *İçecek Menüsünü Tanımlayın:**
            //               -İçeceklerin isimleri ve fiyatlarını bir liste veya dizide saklayın.
            //   -Örneğin: Su, Kahve, Çay, Meyve Suyu gibi içecekler ve fiyatları.

            //2. * *Kullanıcıya Menü Gösterin:**
            //   -Döngü kullanarak içeceklerin adlarını ve fiyatlarını ekrana yazdırın.

            //3. * *Kullanıcıdan Seçim Alın:**
            //   -Kullanıcıdan bir içecek seçmesini isteyin. (Seçim numarası ile yapılacak.)

            //4. * *Geçerli Seçimi Kontrol Edin: **
            //   -Kullanıcının seçiminin geçerli bir içecek olup olmadığını kontrol edin.
            //   -Geçersiz seçim yapılırsa uygun bir hata mesajı verin ve işlem sonlandırılsın.

            //5. * *Ödeme Alın: **
            //   -Kullanıcıdan, seçilen içeceğin fiyatını ödemesini isteyin.

            //6. * *Ödemeyi Kontrol Edin:**
            //   -Eğer ödeme yeterliyse içeceği verin, aksi halde işlemi iptal edin.

            //7. * *Döngü ile Tekrar İşlem Yapılmasını Sağlayın: **
            //   -Kullanıcıya başka bir işlem yapmak isteyip istemediğini sorun.
            //   - Eğer kullanıcı "evet" derse program baştan başlasın, aksi takdirde işlem sonlandırılsın.

            //-- -

            //### **Admin Paneli İşlemleri:**
            //1. * *Admin Girişi: **
            //   -Program başlarken kullanıcıdan "Admin" ya da "Kullanıcı" olarak giriş yapmasını isteyin.
            //   -Eğer "Admin" seçilirse, admin paneli açılır.

            //2. * *Ürün Ekleme: **
            //   -Admin, yeni bir ürün ekleyerek içecek menüsüne ürün adı ve fiyatını girebilir.

            //3. * *Ürün Silme: **
            //   -Admin, mevcut ürünlerden birini seçerek silebilir.

            //4. * *Ürün Güncelleme: **
            //   -Admin, mevcut bir ürünün adını veya fiyatını güncelleyebilir.

            //5. * *Admin Panelinden Çıkış:**
            //   -Admin işlemlerini tamamladıktan sonra kullanıcı moduna geçebilir veya programı sonlandırabilir.

            //-- -

            //#### **Proje Örnek Çalışma Senaryosu:**

            //1. * *Program Başlangıcı: **
            //   -Kullanıcıya "Admin" ya da "Kullanıcı" olarak giriş yapması sorulur.

            //2. * *Admin Paneli: **
            //   -Admin giriş yaparsa, şu işlemleri yapabilir:
            //     -**Ürün Ekleme: **
            //       Örneğin: "Limonata - 8 TL" eklenir.
            //     - **Ürün Silme: **
            //       Örneğin: "Çay" silinir.
            //     - **Ürün Güncelleme: **
            //       Örneğin: "Kahve" fiyatı 10 TL'den 12 TL'ye güncellenir.
            //     -Admin işlemleri tamamlandığında, kullanıcı moduna geçiş yapılır.

            //3. * *Kullanıcı İşlemleri: **
            //   -Kullanıcı içecek menüsünden seçim yapar ve ödeme işlemini gerçekleştirir.

            //4. * *Program Döngüsü: **
            //   -Kullanıcı veya admin işlemleri tamamlandığında, program yeniden başlatılabilir veya sonlandırılabilir.

            //---

            //#### **Notlar:**
            //-Projede sadece** If-Else * *, **Döngüler * *ve * *Array * *kullanılabilir.
            //- Admin paneli ve kullanıcı işlemleri birbirinden bağımsız olmalıdır.
            //- Kodunuzu basit ve anlaşılır şekilde tasarlayın.
            //- Her adımı dikkatlice takip ederek algoritmayı uygulayın.

            //****İÇECEK LİSTESİ:****

            Console.WriteLine("Otomata Hoş Geldiniz!");
            Console.WriteLine("Kullanıcı girişi için: 1, Admin girişi için: 2");
            int girisSecimi = Convert.ToInt32(Console.ReadLine());

            if (girisSecimi == 1)
            {
                string[] icecekler = { "su", "çay", "kahve", "meyve suyu", "meyveli soda", "redbull"};//hocam sondaki sizin için 
                double[] fiyatlar = { 15, 20, 35, 25, 30,80 };

                Console.WriteLine("----- İçecek Menüsü -----");
                for (int i = 0; i < icecekler.Length; i++)
                {
                    Console.WriteLine((i + 1) + ". " + icecekler[i] + " - " + fiyatlar[i] + " TL");
                }

                Console.WriteLine("Lütfen bir içecek numarası seçiniz:");
                int icecekSecimi = Convert.ToInt32(Console.ReadLine());

                if (icecekSecimi >= 1 && icecekSecimi <= icecekler.Length)
                {
                    int index = icecekSecimi - 1;
                    Console.WriteLine("Seçtiğiniz: " + icecekler[index] + " - " + fiyatlar[index] + " TL");

                    Console.Write("Lütfen " + fiyatlar[index] + " TL ödeme yapınız: ");
                    int odeme = Convert.ToInt32(Console.ReadLine());

                    if (odeme >= fiyatlar[index])
                    {
                        Console.WriteLine("İşlem başarılı! " + icecekler[index] + " veriliyor.");
                        if (odeme > fiyatlar[index])
                        {
                            Console.WriteLine("Para üstü: " + (odeme - fiyatlar[index]) + " TL");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Yetersiz ödeme yapıldı. İşlem iptal edildi.");
                    }
                }
                else
                {
                    Console.WriteLine("Geçersiz içecek seçimi. Program sonlandırılıyor.");
                }
            }
            else if (girisSecimi == 2)
            {
                string[] icecekler = { "su", "çay", "kahve", "meyve suyu", "meyveli soda" };
                double[] fiyatlar = { 15, 20, 35, 25, 30 };

                string devam = "e";

                while (devam == "e")
                {
                    Console.WriteLine("\n--- ADMIN PANELİ ---");
                    Console.WriteLine("1. Ürün Ekle");
                    Console.WriteLine("2. Ürün Sil");
                    Console.WriteLine("3. Ürün Güncelle");
                    Console.WriteLine("4. Çıkış");
                    Console.Write("Seçiminiz: ");
                    int adminSecim = Convert.ToInt32(Console.ReadLine());

                    if (adminSecim == 1) 
                    {
                        Console.WriteLine("Yeni ürün adı: ");
                        string yeniUrun = Console.ReadLine();

                        Console.WriteLine("Yeni ürün fiyatı: ");
                        double yeniFiyat = Convert.ToDouble(Console.ReadLine());

                        
                        string[] yeniIcecekler = new string[icecekler.Length + 1];
                        double[] yeniFiyatlar = new double[fiyatlar.Length + 1];

                        for (int i = 0; i < icecekler.Length; i++)
                        {
                            yeniIcecekler[i] = icecekler[i];
                            yeniFiyatlar[i] = fiyatlar[i];
                        }

                        yeniIcecekler[icecekler.Length] = yeniUrun;
                        yeniFiyatlar[fiyatlar.Length] = yeniFiyat;

                        icecekler = yeniIcecekler;
                        fiyatlar = yeniFiyatlar;

                        Console.WriteLine("Ürün eklendi.");
                    }
                    else if (adminSecim == 2) 
                    {
                        Console.WriteLine("--- Mevcut Ürünler ---");
                        for (int i = 0; i < icecekler.Length; i++)
                        {
                            Console.WriteLine((i + 1) + ". " + icecekler[i] + " - " + fiyatlar[i] + " TL");
                        }

                        Console.Write("Silmek istediğiniz ürün numarası: ");
                        int silIndex = Convert.ToInt32(Console.ReadLine()) - 1;

                        if (silIndex >= 0 && silIndex < icecekler.Length)
                        {
                            string[] yeniIcecekler = new string[icecekler.Length - 1];
                            double[] yeniFiyatlar = new double[fiyatlar.Length - 1];

                            int j = 0;
                            for (int i = 0; i < icecekler.Length; i++)
                            {
                                if (i != silIndex)
                                {
                                    yeniIcecekler[j] = icecekler[i];
                                    yeniFiyatlar[j] = fiyatlar[i];
                                    j++;
                                }
                            }

                            icecekler = yeniIcecekler;
                            fiyatlar = yeniFiyatlar;

                            Console.WriteLine("Ürün silindi.");
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz ürün numarası.");
                        }
                    }
                    else if (adminSecim == 3) 
                    {
                        Console.WriteLine("--- Mevcut Ürünler ---");
                        for (int i = 0; i < icecekler.Length; i++)
                        {
                            Console.WriteLine((i + 1) + ". " + icecekler[i] + " - " + fiyatlar[i] + " TL");
                        }

                        Console.Write("Güncellemek istediğiniz ürün numarası: ");
                        int guncelleIndex = Convert.ToInt32(Console.ReadLine()) - 1;

                        if (guncelleIndex >= 0 && guncelleIndex < icecekler.Length)
                        {
                            Console.Write("Yeni ürün adı: ");
                            string yeniAd = Console.ReadLine();

                            Console.Write("Yeni ürün fiyatı: ");
                            double yeniFiyat = Convert.ToDouble(Console.ReadLine());

                            icecekler[guncelleIndex] = yeniAd;
                            fiyatlar[guncelleIndex] = yeniFiyat;

                            Console.WriteLine("Ürün güncellendi.");
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz ürün numarası.");
                        }
                    }
                    else if (adminSecim == 4) 
                    {
                        Console.WriteLine("Admin panelinden çıkılıyor.");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz seçim.");
                    }

                    Console.Write("\nAdmin işlemlerine devam etmek istiyor musunuz? (e/h): ");
                    devam = Console.ReadLine().ToLower();


                }
            }










        }
    }
}
