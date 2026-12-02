namespace Abstract.Factory.Models.Products.Thailand
{
    public class ThaiPromptPayNotifier : AlertNotifier
    {
        public override void DispatchAlert()
            => Console.WriteLine($"[TH-PromptPay-Notifier] ส่งข้อมูลรายการเข้าศูนย์ Cyber");
    }
}