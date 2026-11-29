namespace Abstract.Factory.Models.Products.Us
{
    public class UsFbiSarNotifier : AlertNotifier
    {
        public override string ChannelName { get; } = "US-FinCEN-SAR-Portal";

        public override void DispatchAlert(RegionTransaction tx, string decision)
            => Console.WriteLine($"[{ChannelName}] บันทึก Suspicious Activity Report ({decision}) สำหรับ {tx.TransactionId}");
    }
}