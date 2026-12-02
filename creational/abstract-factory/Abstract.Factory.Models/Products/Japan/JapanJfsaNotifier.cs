namespace Abstract.Factory.Models.Products.Japan
{
    public class JapanJfsaNotifier : AlertNotifier
    {
        public override void DispatchAlert()
        {
            Console.WriteLine("[JP-JFSA-Notifier] แจ้งเตือนระบบเฝ้าระวัง JFSA ");
        }
    }
}