import random
import sys

# ---------------------------------------------------------
# 1. ÖZEL HATA SINIFI
# ---------------------------------------------------------
class KuantumCokusuException(Exception):
    def __init__(self, nesne_id):
        self.message = f"Kuantum Çöküşü Algılandı! Patlayan Nesne ID: {nesne_id}"
        super().__init__(self.message)

# ---------------------------------------------------------
# 2. TEMEL SOYUT SINIF VE ARAYÜZ MANTIĞI
# ---------------------------------------------------------
from abc import ABC, abstractmethod

# "IKritik" arayüzünü simüle eden sınıf
class IKritik:
    def acil_durum_sogutmasi(self):
        pass

class KuantumNesnesi(ABC):
    def __init__(self, nesne_id, stabilite, tehlike_seviyesi):
        self._id = nesne_id
        self._tehlike_seviyesi = tehlike_seviyesi
        self._stabilite = 0
        # Setter ile güvenli atama yapıyoruz
        self.set_stabilite(stabilite)

    def get_id(self):
        return self._id

    def get_stabilite(self):
        return self._stabilite

    # Kapsülleme (Encapsulation)
    def set_stabilite(self, value):
        if value > 100:
            self._stabilite = 100
        elif value <= 0:
            self._stabilite = 0
            # Hata fırlatma
            raise KuantumCokusuException(self._id)
        else:
            self._stabilite = value

    @abstractmethod
    def analiz_et(self):
        pass

    def durum_bilgisi(self):
        return f"[ID: {self._id}] | Stabilite: {self._stabilite:.2f} | Tehlike: {self._tehlike_seviyesi}/10"

# ---------------------------------------------------------
# 3. NESNE ÇEŞİTLERİ
# ---------------------------------------------------------

class VeriPaketi(KuantumNesnesi):
    def analiz_et(self):
        current = self.get_stabilite()
        # Stabilite 5 düşer
        self.set_stabilite(current - 5)
        print(f"[ID: {self.get_id()}] Veri içeriği okundu. Stabilite -5.")

class KaranlikMadde(KuantumNesnesi, IKritik):
    def analiz_et(self):
        current = self.get_stabilite()
        # Stabilite 15 düşer
        self.set_stabilite(current - 15)
        print(f"[ID: {self.get_id()}] Karanlık Madde Analizi Yapıldı. Stabilite -15.")

    def acil_durum_sogutmasi(self):
        current = self.get_stabilite()
        try:
            self.set_stabilite(current + 50)
            print(f"[ID: {self.get_id()}] Karanlık Madde Soğutuldu. Stabilite +50.")
        except KuantumCokusuException:
            pass

class AntiMadde(KuantumNesnesi, IKritik):
    def analiz_et(self):
        current = self.get_stabilite()
        # Stabilite 25 düşer
        self.set_stabilite(current - 25)
        print(f"[ID: {self.get_id()}] AntiMadde Analizi Yapıldı. Stabilite -25. UYARI: Evrenin dokusu titriyor...")

    def acil_durum_sogutmasi(self):
        try:
            self.set_stabilite(self.get_stabilite() + 50)
            print(f"[ID: {self.get_id()}] AntiMadde Soğutuldu. Stabilite +50.")
        except KuantumCokusuException:
            pass

# ---------------------------------------------------------
# 4. ANA DÖNGÜ (MAIN LOOP)
# ---------------------------------------------------------
def main():
    envanter = []
    nesne_sayaci = 0

    while True:
        try:
            print("\nKUANTUM AMBARI KONTROL PANELİ")
            print("1. Yeni Nesne Ekle")
            print("2. Tüm Envanteri Listele")
            print("3. Nesneyi Analiz Et")
            print("4. Acil Durum Soğutması Yap")
            print("5. Çıkış")
            secim = input("Seçiminiz: ")
            print("-" * 30)

            if secim == "1":
                nesne_sayaci += 1
                tip = random.randint(0, 2)
                stabilite = random.uniform(50, 100)
                tehlike = random.randint(1, 10)
                nesne_id = f"N-{nesne_sayaci:03d}"
                
                yeni_nesne = None
                if tip == 0:
                    yeni_nesne = VeriPaketi(nesne_id, stabilite, tehlike)
                elif tip == 1:
                    yeni_nesne = KaranlikMadde(nesne_id, stabilite, tehlike)
                else:
                    yeni_nesne = AntiMadde(nesne_id, stabilite, tehlike)
                
                envanter.append(yeni_nesne)
                print(f"YENİ NESNE EKLENDİ: {type(yeni_nesne).__name__}")

            elif secim == "2":
                print("--- ENVANTER DURUM RAPORU ---")
                if not envanter:
                    print("Envanter Boş.")
                for n in envanter:
                    kritik_ek = " [KRİTİK]" if isinstance(n, IKritik) else ""
                    print(n.durum_bilgisi() + kritik_ek)

            elif secim == "3":
                analiz_id = input("Analiz Edilecek ID: ")
                bulunan = next((n for n in envanter if n.get_id() == analiz_id), None)
                if bulunan:
                    bulunan.analiz_et()
                    print("Yeni Durum:", bulunan.durum_bilgisi())
                else:
                    print("Nesne bulunamadı.")

            elif secim == "4":
                sogutma_id = input("Soğutulacak ID: ")
                bulunan = next((n for n in envanter if n.get_id() == sogutma_id), None)
                if bulunan:
                    if isinstance(bulunan, IKritik):
                        bulunan.acil_durum_sogutmasi()
                        print("Yeni Durum:", bulunan.durum_bilgisi())
                    else:
                        print(f"UYARI: {type(bulunan).__name__} soğutulamaz!")
                else:
                    print("Nesne bulunamadı.")

            elif secim == "5":
                print("Çıkış yapılıyor...")
                break
            else:
                print("Geçersiz seçim.")

        except KuantumCokusuException as e:
            print(f"\n\n!!!! {e} !!!!")
            print("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...")
            break
        except Exception as e:
            print(f"Hata: {e}")

if __name__ == "__main__":
    main()