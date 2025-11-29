using KuantumKaosYonetimi;
using System;
using System.Collections.Generic;
using System.Linq;

// Hata alıyorsanız namespace (isim uzayı) parantezlerine dikkat edin.
class Program
{
    // Generic List: Nesneleri saklamak için List<KuantumNesnesi> kullanılır.
    static List<KuantumNesnesi> Envanter = new List<KuantumNesnesi>();
    static Random random = new Random();
    static int nesneSayaci = 0;

    static void Main(string[] args)
    {
        Console.Title = "KUANTUM AMBARI KONTROL PANELİ";

        // Main metot sonsuz bir döngü içinde çalışmalıdır.
        while (true)
        {
            // Game Over kuralı gereği, tüm işlemler try-catch bloğu içinde olmalıdır.
            try
            {
                MenuGoster();
                string secim = Console.ReadLine();
                Console.WriteLine("-------------------------------------");

                switch (secim)
                {
                    case "1":
                        YeniNesneEkle(); // Rastgele Nesne Üretimi
                        break;
                    case "2":
                        EnvanteriListele(); // Durum Raporu
                        break;
                    case "3":
                        NesneyiAnalizEt(); // ID isteyerek analiz
                        break;
                    case "4":
                        AcilDurumSogutmasiYap(); // Sadece IKritik olanlar için
                        break;
                    case "5":
                        Console.WriteLine("Çıkış Yapılıyor...");
                        return; // Programı sonlandır.
                    default:
                        Console.WriteLine("Geçersiz seçim. Lütfen 1-5 arasında bir değer girin.");
                        break;
                }
            }
            // Kuantum Çöküşü hatası yakalandığında Game Over.
            catch (KuantumCokusuException ex)
            {
                // Hatayı yakala, ekrana büyük harflerle uyarıyı yaz ve programı sonlandır.
                Console.WriteLine($"\n\n!!!! {ex.Message} !!!!");
                Console.WriteLine("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
                Console.ReadKey(); // Kapanmadan önce kullanıcı görsün
                return;
            }
            catch (Exception ex)
            {
                // Diğer olası hataları yakalarız.
                Console.WriteLine($"Beklenmeyen Bir Hata Oluştu: {ex.Message}");
            }

            Console.WriteLine("\nDevam etmek için bir tuşa basın...");
            Console.ReadKey();
            Console.Clear();
        }
    }

    static void MenuGoster()
    {
        Console.WriteLine("\n==================================");
        Console.WriteLine("KUANTUM AMBARI KONTROL PANELİ");
        Console.WriteLine("==================================");
        Console.WriteLine("1. Yeni Nesne Ekle");
        Console.WriteLine("2. Tüm Envanteri Listele");
        Console.WriteLine("3. Nesneyi Analiz Et");
        Console.WriteLine("4. Acil Durum Soğutması Yap");
        Console.WriteLine("5. Çıkış");
        Console.Write("Seçiminiz: ");
    }

    static KuantumNesnesi NesneBul(string id)
    {
        return Envanter.FirstOrDefault(n => n.ID.Equals(id, StringComparison.OrdinalIgnoreCase));
    }

    static void YeniNesneEkle()
    {
        nesneSayaci++;
        // Rastgele bir tip seçilir (0: VeriPaketi, 1: KaranlikMadde, 2: AntiMadde)
        int tipSecimi = random.Next(3);

        // Stabilite (50-100 arası), Tehlike (1-10 arası) rastgele atanır
        double baslangicStabilite = random.Next(50, 101) + random.NextDouble();
        int tehlike = random.Next(1, 11);
        string id = $"N-{nesneSayaci:D3}";

        KuantumNesnesi yeniNesne = null;

        switch (tipSecimi)
        {
            case 0:
                yeniNesne = new VeriPaketi(id, baslangicStabilite, tehlike);
                break;
            case 1:
                yeniNesne = new KaranlikMadde(id, baslangicStabilite, tehlike);
                break;
            case 2:
                yeniNesne = new AntiMadde(id, baslangicStabilite, tehlike);
                break;
        }

        Envanter.Add(yeniNesne);
        Console.WriteLine($"YENİ NESNE EKLENDİ: {yeniNesne.GetType().Name} - {yeniNesne.DurumBilgisi()}");
    }

    static void EnvanteriListele()
    {
        if (Envanter.Count == 0)
        {
            Console.WriteLine("Envanter Boş.");
            return;
        }

        Console.WriteLine("--- ENVANTER DURUM RAPORU ---");
        foreach (var nesne in Envanter)
        {
            string kritikDurum = (nesne is IKritik) ? " [KRİTİK]" : "";
            Console.WriteLine($"{nesne.DurumBilgisi()}{kritikDurum}");
        }
        Console.WriteLine("----------------------------");
    }

    static void NesneyiAnalizEt()
    {
        Console.Write("Analiz Edilecek Nesne ID'si: ");
        string id = Console.ReadLine();
        KuantumNesnesi nesne = NesneBul(id);

        if (nesne == null)
        {
            Console.WriteLine($"ID: {id} ile eşleşen nesne bulunamadı.");
            return;
        }

        nesne.AnalizEt();
        Console.WriteLine($"Yeni Durum: {nesne.DurumBilgisi()}");
    }

    static void AcilDurumSogutmasiYap()
    {
        Console.Write("Soğutulacak Nesne ID'si: ");
        string id = Console.ReadLine();
        KuantumNesnesi nesne = NesneBul(id);

        if (nesne == null)
        {
            Console.WriteLine($"ID: {id} ile eşleşen nesne bulunamadı.");
            return;
        }

        IKritik kritikNesne = nesne as IKritik;

        if (kritikNesne != null)
        {
            kritikNesne.AcilDurumSogutmasi();
            Console.WriteLine($"Soğutma başarılı! Yeni Durum: {nesne.DurumBilgisi()}");
        }
        else
        {
            Console.WriteLine($"UYARI: Bu nesne ({nesne.GetType().Name}) soğutulamaz! IKritik arayüzünü uygulamıyor.");
        }
    }
}