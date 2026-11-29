namespace Abstract.Factory.Models.Products.Europe
{
    public class EuEbaSwiftNotifier : AlertNotifier
    {
        public override string ChannelName {get;} = "EU-EBA-SWIFT";

        public override void DispatchAlert(RegionTransaction tx, string decision)
            => Console.WriteLine($"[{ChannelName}] รายงานสถานะ {tx.TransactionId} ({decision}) เข้าเครือข่าย SEPA");
    }
}