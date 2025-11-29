const readline = require('readline');

// ---------------------------------------------------------
// 1. ÖZEL HATA SINIFI
// ---------------------------------------------------------
class KuantumCokusuException extends Error {
    constructor(nesneId) {
        super(`Kuantum Çöküşü Algılandı! Patlayan Nesne ID: ${nesneId}`);
        this.name = "KuantumCokusuException";
    }
}

// ---------------------------------------------------------
// 2. TEMEL SOYUT SINIF (Abstract Class Simülasyonu)
// ---------------------------------------------------------
class KuantumNesnesi {
    constructor(id, stabilite, tehlikeSeviyesi) {
        // Abstract sınıf kontrolü
        if (this.constructor === KuantumNesnesi) {
            throw new Error("KuantumNesnesi soyut bir sınıftır, doğrudan üretilemez.");
        }
        this._id = id;
        this._tehlikeSeviyesi = tehlikeSeviyesi;
        // Setter'ı tetiklemek için doğrudan atama yapıyoruz
        this.stabilite = stabilite; 
    }

    // Getter Metotları
    get id() { return this._id; }
    get tehlikeSeviyesi() { return this._tehlikeSeviyesi; }

    // Kapsülleme (Encapsulation) - Getter ve Setter
    get stabilite() { return this._stabilite; }
    
    set stabilite(value) {
        if (value > 100) {
            this._stabilite = 100;
        } else if (value <= 0) {
            this._stabilite = 0;
            // Hata fırlatma
            throw new KuantumCokusuException(this._id);
        } else {
            this._stabilite = value;
        }
    }

    // Soyut Metot Simülasyonu
    analizEt() {
        throw new Error("Bu metot alt sınıflar tarafından doldurulmalıdır.");
    }

    durumBilgisi() {
        return `[ID: ${this.id}] | Stabilite: ${this.stabilite.toFixed(2)} | Tehlike: ${this.tehlikeSeviyesi}/10`;
    }
}

// ---------------------------------------------------------
// 3. NESNE ÇEŞİTLERİ
// ---------------------------------------------------------

class VeriPaketi extends KuantumNesnesi {
    analizEt() {
        // Stabilite 5 birim düşer
        this.stabilite -= 5;
        console.log(`[ID: ${this.id}] Veri içeriği okundu. Stabilite -5.`);
    }
}

// Not: Javascript'te "implements IKritik" yoktur. 
// Bunun yerine nesnenin "acilDurumSogutmasi" metodu var mı diye kontrol edeceğiz.

class KaranlikMadde extends KuantumNesnesi {
    analizEt() {
        this.stabilite -= 15;
        console.log(`[ID: ${this.id}] Karanlık Madde Analizi Yapıldı. Stabilite -15.`);
    }

    // IKritik metodunu uyguluyoruz
    acilDurumSogutmasi() {
        try {
            this.stabilite += 50;
            console.log(`[ID: ${this.id}] Karanlık Madde Soğutuldu. Stabilite +50.`);
        } catch (e) { /* Max 100 limiti zaten setter içinde var */ }
    }
}

class AntiMadde extends KuantumNesnesi {
    analizEt() {
        this.stabilite -= 25;
        console.log(`[ID: ${this.id}] AntiMadde Analizi Yapıldı. Stabilite -25. UYARI: Evrenin dokusu titriyor...`);
    }

    // IKritik metodunu uyguluyoruz
    acilDurumSogutmasi() {
        try {
            this.stabilite += 50;
            console.log(`[ID: ${this.id}] AntiMadde Soğutuldu. Stabilite +50.`);
        } catch (e) { }
    }
}

// ---------------------------------------------------------
// 4. OYNANIŞ DÖNGÜSÜ (Main Loop)
// ---------------------------------------------------------

// Konsoldan veri okumak için ayarlar
const rl = readline.createInterface({
    input: process.stdin,
    output: process.stdout
});

// Javascript'te input beklemek için Promise yapısı kullanıyoruz
const soruSor = (soru) => {
    return new Promise((resolve) => {
        rl.question(soru, (cevap) => {
            resolve(cevap);
        });
    });
};

async function main() {
    const envanter = []; 
    let nesneSayaci = 0;

    console.log("KUANTUM AMBARI KONTROL PANELİ");

    while (true) {
        try {
            console.log("\n----------------------------------");
            console.log("1. Yeni Nesne Ekle");
            console.log("2. Tüm Envanteri Listele");
            console.log("3. Nesneyi Analiz Et");
            console.log("4. Acil Durum Soğutması Yap");
            console.log("5. Çıkış");
            
            // await ile kullanıcının cevap yazmasını bekliyoruz
            const secim = await soruSor("Seçiminiz: ");

            if (secim === "1") {
                nesneSayaci++;
                const tip = Math.floor(Math.random() * 3); // 0, 1, 2
                const stabilite = 50 + Math.random() * 50;
                const tehlike = Math.floor(Math.random() * 10) + 1;
                const id = `N-${String(nesneSayaci).padStart(3, '0')}`;

                let yeniNesne;
                if (tip === 0) yeniNesne = new VeriPaketi(id, stabilite, tehlike);
                else if (tip === 1) yeniNesne = new KaranlikMadde(id, stabilite, tehlike);
                else yeniNesne = new AntiMadde(id, stabilite, tehlike);

                envanter.push(yeniNesne);
                console.log(`YENİ NESNE EKLENDİ: ${yeniNesne.constructor.name} - ${yeniNesne.durumBilgisi()}`);

            } else if (secim === "2") {
                console.log("--- ENVANTER DURUM RAPORU ---");
                if (envanter.length === 0) console.log("Envanter Boş.");
                
                envanter.forEach(nesne => {
                    // Type Checking: Nesnenin soğutma fonksiyonu var mı? (Interface Kontrolü)
                    const kritikDurum = (typeof nesne.acilDurumSogutmasi === 'function') ? " [KRİTİK]" : "";
                    console.log(nesne.durumBilgisi() + kritikDurum);
                });

            } else if (secim === "3") {
                const id = await soruSor("Analiz Edilecek ID: ");
                // ID eşleşmesi (büyük küçük harf duyarsız)
                const nesne = envanter.find(n => n.id.toLowerCase() === id.toLowerCase());

                if (nesne) {
                    nesne.analizEt();
                    console.log("Yeni Durum: " + nesne.durumBilgisi());
                } else {
                    console.log("Nesne bulunamadı.");
                }

            } else if (secim === "4") {
                const id = await soruSor("Soğutulacak ID: ");
                const nesne = envanter.find(n => n.id.toLowerCase() === id.toLowerCase());

                if (nesne) {
                    // Type Checking: Interface kontrolü (Duck Typing)
                    if (typeof nesne.acilDurumSogutmasi === 'function') {
                        nesne.acilDurumSogutmasi();
                        console.log("Soğutma başarılı! " + nesne.durumBilgisi());
                    } else {
                        console.log(`UYARI: Bu nesne (${nesne.constructor.name}) soğutulamaz!`);
                    }
                } else {
                    console.log("Nesne bulunamadı.");
                }

            } else if (secim === "5") {
                console.log("Çıkış yapılıyor...");
                rl.close();
                process.exit(0);
            } else {
                console.log("Geçersiz seçim.");
            }

        } catch (e) {
            // Hata Yakalama (Game Over)
            if (e instanceof KuantumCokusuException) {
                console.log(`\n\n!!!! ${e.message} !!!!`);
                console.log("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
                rl.close();
                process.exit(0);
            } else {
                console.log("Beklenmeyen Hata:", e);
            }
        }
    }
}

// Programı başlat
main();