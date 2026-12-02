using Factory.Method.Models.Products;

namespace Factory.Method.Models.Creators
{
    public class EwalletGateway : FraudGateway
    {
        public EwalletGateway() : base("GW-TWALL-07", "https://ai.123") { }

        protected override TransactionExtractor CreateExtractor() => new EwalletExtractor();
    }
}
