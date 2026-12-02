namespace Abstract.Factory.Models.Products.Europe
{
    public class EuEbaSwiftNotifier : AlertNotifier
    {
        public override void DispatchAlert()
            => Console.WriteLine($"[EU-EBA-SWIFT-Notifier] รายงานสถานะเข้าเครือข่าย SEPA");
    }
}