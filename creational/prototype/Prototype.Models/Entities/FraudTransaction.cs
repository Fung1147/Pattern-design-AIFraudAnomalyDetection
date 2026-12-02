namespace Prototype.Models.Entities
{
    public class FraudTransaction
    {
        public string TransactionId { get; set; } = string.Empty;
        public string AccountId { get; set; } = string.Empty;
        public double Amount { get; set; }
        public double UserAverageAmount { get; set; }
        public int RecentTxCountInWindow { get; set; }
        public double TravelSpeedKmh { get; set; }
        public string CountryCode { get; set; } = string.Empty;
        public double DeviceTrustScore { get; set; }
        public bool IsRootedDevice { get; set; }
    }
}