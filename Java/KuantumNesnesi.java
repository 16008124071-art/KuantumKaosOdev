public abstract class KuantumNesnesi {
    private String id;
    private double stabilite;
    private int tehlikeSeviyesi;

    public KuantumNesnesi(String id, double stabilite, int tehlikeSeviyesi) {
        this.id = id;
        this.tehlikeSeviyesi = tehlikeSeviyesi;
        try {
            setStabilite(stabilite);
        } catch (KuantumCokusuException e) {
            System.out.println(e.getMessage());
        }
    }

    public String getId() { return id; }
    public double getStabilite() { return stabilite; }
    public int getTehlikeSeviyesi() { return tehlikeSeviyesi; }

    public void setStabilite(double deger) throws KuantumCokusuException {
        if (deger > 100) this.stabilite = 100;
        else if (deger <= 0) {
            this.stabilite = 0;
            throw new KuantumCokusuException(this.id);
        } else {
            this.stabilite = deger;
        }
    }

    public abstract void AnalizEt() throws KuantumCokusuException;

    public String DurumBilgisi() {
        return String.format("[ID: %s] | Stabilite: %.2f | Tehlike: %d/10", id, stabilite, tehlikeSeviyesi);
    }
}