namespace Abstract.Factory.Models.Products.Us
{
    public class UsFbiSarNotifier : AlertNotifier
    {

        public override void DispatchAlert()
            => Console.WriteLine("[US-FBISAR-Notifier] บันทึก Suspicious Activity Report");
    }
}