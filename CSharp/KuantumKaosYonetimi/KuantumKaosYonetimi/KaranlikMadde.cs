using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumKaosYonetimi
{

}



public class KaranlikMadde : KuantumNesnesi, IKritik
{
    public KaranlikMadde(string id, double stabilite, int tehlikeSeviyesi)
        : base(id, stabilite, tehlikeSeviyesi)
    {
    }

    public override void AnalizEt()
    {
        
        this.Stabilite -= 15;
        Console.WriteLine($"[ID: {ID}] Karanlık Madde Analizi Yapıldı. Stabilite -15.");
    }

    public void AcilDurumSogutmasi()
    {
       
        this.Stabilite += 50;
        Console.WriteLine($"[ID: {ID}] Karanlık Madde Soğutuldu. Stabilite +50.");
    }
}