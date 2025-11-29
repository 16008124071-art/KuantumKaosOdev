using System;

public abstract class KuantumNesnesi
{
    // ----------------------------------------------------
    // Kapsüllenmiş Alan (Encapsulated Field)
    // ----------------------------------------------------
    private double _stabilite;

    // ----------------------------------------------------
    // Özellikler (Properties)
    // ----------------------------------------------------

    // ID (string): Nesnenin kimliği.
    public string ID { get; private set; }

    // Stabilite (double): Kapsülleme ile 0-100 kontrolü yapılır.
    public double Stabilite
    {
        get { return _stabilite; }
        set
        {
            // 100'den büyükse 100'e sabitlenir.
            if (value > 100)
            {
                _stabilite = 100;
            }
            // Eğer 0 veya altına düşerse Kuantum Çöküşü olur.
            else if (value <= 0)
            {
                _stabilite = 0;
                // KuantumCokusuException fırlatılır.
                throw new KuantumCokusuException(this.ID);
            }
            else
            {
                _stabilite = value;
            }
        }
    }

    // TehlikeSeviyesi (int): 1-10 arası bir sayı.
    public int TehlikeSeviyesi { get; set; }

    // Yapıcı (Constructor)
    public KuantumNesnesi(string id, double stabilite, int tehlikeSeviyesi)
    {
        this.ID = id;
        // Stabilite set'i çağrılarak 0-100 kontrolü ve hata fırlatma testi yapılır.
        this.Stabilite = stabilite;
        this.TehlikeSeviyesi = tehlikeSeviyesi;
    }

    // ----------------------------------------------------
    // Metotlar (Methods)
    // ----------------------------------------------------

    // AnalizEt(): Soyut metot. Alt sınıflar dolduracak.
    public abstract void AnalizEt();

    // DurumBilgisi(): Nesnenin ID'sini ve o anki stabilitesini döndürür.
    public virtual string DurumBilgisi()
    {
        return $"[ID: {ID}] | Stabilite: {Stabilite:F2}% | Tehlike: {TehlikeSeviyesi}/10";
    }
}