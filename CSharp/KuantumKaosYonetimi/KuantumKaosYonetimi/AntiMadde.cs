using System;

// Çok Tehlikelidir. IKritik arayüzünü uygular. [cite: 37, 38]
public class AntiMadde : KuantumNesnesi, IKritik
{
    public AntiMadde(string id, double stabilite, int tehlikeSeviyesi)
        : base(id, stabilite, tehlikeSeviyesi)
    {
    }

    public override void AnalizEt()
    {
       
        this.Stabilite -= 25;
       
       Console.WriteLine($"[ID: {ID}] AntiMadde Analizi Yapıldı. Stabilite -25. UYARI: Evrenin dokusu titriyor... [cite: 40]");
    }

    public void AcilDurumSogutmasi()
    {
        
        this.Stabilite += 50;
        Console.WriteLine($"[ID: {ID}] AntiMadde Soğutuldu. Stabilite +50.");
    }
}