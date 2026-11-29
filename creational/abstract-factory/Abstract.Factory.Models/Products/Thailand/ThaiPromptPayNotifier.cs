namespace Abstract.Factory.Models.Products.Thailand
{
    public class ThaiPromptPayNotifier : AlertNotifier
    {
        public override string ChannelName { get; } = "TH-PromptPay-Alert";

        public override void DispatchAlert(RegionTransaction tx, string decision)
            => Console.WriteLine($"[{ChannelName}] ส่งข้อมูลรายการ {tx.TransactionId} ({decision}) เข้าศูนย์ AOC 1441");
    }
}