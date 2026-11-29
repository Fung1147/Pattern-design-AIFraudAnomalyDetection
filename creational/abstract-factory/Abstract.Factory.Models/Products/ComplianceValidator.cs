namespace Abstract.Factory.Models.Products
{
    public abstract class ComplianceValidator
    {
        public abstract string RegulationCode { get; }
        public abstract bool Validate(RegionTransaction tx);
    }
}