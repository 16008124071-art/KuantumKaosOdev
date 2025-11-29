using System;


public class KuantumCokusuException : Exception
{
   
    public KuantumCokusuException(string nesneId)
        : base($"Kuantum Çöküşü Algılandı! Patlayan Nesne ID: {nesneId}")
    {
    }
}