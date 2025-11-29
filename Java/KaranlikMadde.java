public class KaranlikMadde extends KuantumNesnesi implements IKritik {

    public KaranlikMadde(String id, double stabilite, int tehlikeSeviyesi) {
        super(id, stabilite, tehlikeSeviyesi);
    }

    @Override
    public void AnalizEt() throws KuantumCokusuException {
        // Stabilite 15 birim düşer.
        setStabilite(getStabilite() - 15);
        System.out.println("[ID: " + getId() + "] Karanlık Madde Analizi Yapıldı. Stabilite -15.");
    }

    @Override
    public void AcilDurumSogutmasi() {
        try {
            // Stabilite +50 artar
            setStabilite(getStabilite() + 50);
            System.out.println("[ID: " + getId() + "] Karanlık Madde Soğutuldu. Stabilite +50.");
        } catch (KuantumCokusuException e) {
            // Burası boş kalabilir
        }
    }
}