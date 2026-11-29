namespace Abstract.Factory.Models.Products
{
    public abstract class AlertNotifier
    {
        public abstract string ChannelName { get; }
        public abstract void DispatchAlert(RegionTransaction tx, string decision);
    }
}