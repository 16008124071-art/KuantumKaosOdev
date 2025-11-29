public class VeriPaketi extends KuantumNesnesi {

    public VeriPaketi(String id, double stabilite, int tehlikeSeviyesi) {
        super(id, stabilite, tehlikeSeviyesi);
    }

    @Override
    public void AnalizEt() throws KuantumCokusuException {
        // Stabilite sadece 5 birim düşer.
        setStabilite(getStabilite() - 5);
        System.out.println("[ID: " + getId() + "] Veri içeriği okundu. Stabilite -5.");
    }
}