using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumKaosYonetimi
{
   
       
        public class VeriPaketi : KuantumNesnesi
        {
            public VeriPaketi(string id, double stabilite, int tehlikeSeviyesi)
                : base(id, stabilite, tehlikeSeviyesi)
            {
            }

            public override void AnalizEt()
            {
                this.Stabilite -= 5;
                Console.WriteLine($"[ID: {ID}] Veri içeriği okundu. Stabilite -5. [cite: 32]");
            }
        }
    
}
