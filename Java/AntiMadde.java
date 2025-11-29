public class AntiMadde extends KuantumNesnesi implements IKritik {

    public AntiMadde(String id, double stabilite, int tehlikeSeviyesi) {
        super(id, stabilite, tehlikeSeviyesi);
    }

    @Override
    public void AnalizEt() throws KuantumCokusuException {
        // Stabilite 25 birim düşer.
        setStabilite(getStabilite() - 25);
        System.out.println("[ID: " + getId() + "] AntiMadde Analizi Yapıldı. Stabilite -25. UYARI: Evrenin dokusu titriyor...");
    }

    @Override
    public void AcilDurumSogutmasi() {
        try {
            setStabilite(getStabilite() + 50);
            System.out.println("[ID: " + getId() + "] AntiMadde Soğutuldu. Stabilite +50.");
        } catch (KuantumCokusuException e) {
            // Boş
        }
    }
}