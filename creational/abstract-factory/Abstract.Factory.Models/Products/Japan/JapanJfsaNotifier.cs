namespace Abstract.Factory.Models.Products.Japan
{
    public class JapanJfsaNotifier : AlertNotifier
    {
        public override string ChannelName {get;} =  "JP-JFSA-AlertSystem";

        public override void DispatchAlert(RegionTransaction tx, string decision)
            => Console.WriteLine($"[{ChannelName}] แจ้งเตือนระบบเฝ้าระวัง JFSA ({decision}) รายการ {tx.TransactionId}");
    }
}