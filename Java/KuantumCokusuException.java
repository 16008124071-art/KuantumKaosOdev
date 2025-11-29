public class KuantumCokusuException extends Exception {
    public KuantumCokusuException(String nesneId) {
        super("Kuantum Çöküşü Algılandı! Patlayan Nesne ID: " + nesneId);
    }
}