import java.util.ArrayList;
import java.util.List;
import java.util.Random;
import java.util.Scanner;

public class Main {
    static List<KuantumNesnesi> envanter = new ArrayList<>();
    static Random random = new Random();
    static Scanner scanner = new Scanner(System.in);
    static int nesneSayaci = 0;

    public static void main(String[] args) {
        while (true) {
            try {
                menuGoster();
                String secim = scanner.nextLine();
                System.out.println("-------------------------------------");

                switch (secim) {
                    case "1": yeniNesneEkle(); break;
                    case "2": envanteriListele(); break;
                    case "3": nesneyiAnalizEt(); break;
                    case "4": acilDurumSogutmasiYap(); break;
                    case "5":
                        System.out.println("Çıkış Yapılıyor...");
                        return;
                    default:
                        System.out.println("Geçersiz seçim.");
                }
            } catch (KuantumCokusuException e) {
                System.out.println("\n\n!!!! " + e.getMessage() + " !!!!");
                System.out.println("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
                return;
            } catch (Exception e) {
                System.out.println("Beklenmeyen Hata: " + e.getMessage());
            }
        }
    }

    static void menuGoster() {
        System.out.println("\nKUANTUM AMBARI KONTROL PANELİ");
        System.out.println("1. Yeni Nesne Ekle");
        System.out.println("2. Tüm Envanteri Listele");
        System.out.println("3. Nesneyi Analiz Et");
        System.out.println("4. Acil Durum Soğutması Yap");
        System.out.println("5. Çıkış");
        System.out.print("Seçiminiz: ");
    }

    static KuantumNesnesi nesneBul(String id) {
        for (KuantumNesnesi n : envanter) {
            if (n.getId().equalsIgnoreCase(id)) return n;
        }
        return null;
    }

    static void yeniNesneEkle() {
        nesneSayaci++;
        int tipSecimi = random.nextInt(3);
        double baslangicStabilite = 50 + (50 * random.nextDouble());
        int tehlike = random.nextInt(10) + 1;
        String id = String.format("N-%03d", nesneSayaci);

        KuantumNesnesi yeniNesne = null;
        if (tipSecimi == 0) yeniNesne = new VeriPaketi(id, baslangicStabilite, tehlike);
        else if (tipSecimi == 1) yeniNesne = new KaranlikMadde(id, baslangicStabilite, tehlike);
        else yeniNesne = new AntiMadde(id, baslangicStabilite, tehlike);

        envanter.add(yeniNesne);
        System.out.println("YENİ NESNE EKLENDİ: " + yeniNesne.getClass().getSimpleName() + " - " + yeniNesne.DurumBilgisi());
    }

    static void envanteriListele() {
        if (envanter.isEmpty()) {
            System.out.println("Envanter Boş.");
            return;
        }
        System.out.println("--- ENVANTER DURUM RAPORU ---");
        for (KuantumNesnesi nesne : envanter) {
            String kritikDurum = (nesne instanceof IKritik) ? " [KRİTİK]" : "";
            System.out.println(nesne.DurumBilgisi() + kritikDurum);
        }
    }

    static void nesneyiAnalizEt() throws KuantumCokusuException {
        System.out.print("Analiz Edilecek Nesne ID'si: ");
        String id = scanner.nextLine();
        KuantumNesnesi nesne = nesneBul(id);

        if (nesne == null) { System.out.println("Nesne bulunamadı."); return; }
        nesne.AnalizEt();
        System.out.println("Yeni Durum: " + nesne.DurumBilgisi());
    }

    static void acilDurumSogutmasiYap() {
        System.out.print("Soğutulacak Nesne ID'si: ");
        String id = scanner.nextLine();
        KuantumNesnesi nesne = nesneBul(id);

        if (nesne == null) { System.out.println("Nesne bulunamadı."); return; }
        if (nesne instanceof IKritik) {
            ((IKritik) nesne).AcilDurumSogutmasi();
            System.out.println("Soğutma başarılı! " + nesne.DurumBilgisi());
        } else {
            System.out.println("UYARI: Bu nesne soğutulamaz!");
        }
    }
}