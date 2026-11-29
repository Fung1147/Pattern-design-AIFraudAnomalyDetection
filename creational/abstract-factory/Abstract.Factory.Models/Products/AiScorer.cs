namespace Abstract.Factory.Models.Products
{
    public abstract class AiScorer
    {
        public abstract string ModelName { get; }
        public abstract double CalculateRiskScore(RegionTransaction tx);
    }
}