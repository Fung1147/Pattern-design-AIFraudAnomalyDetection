using Abstract.Factory.Models.Products;
using Abstract.Factory.Models.Products.Us;

namespace Abstract.Factory.Models.Factories
{
    public class UsFraudFactory : RegionalFraudFactory
    {
        public AiScorer CreateAiScorer() => new UsFicoAiScorer();
        public ComplianceValidator CreateComplianceValidator() => new UsFincenValidator();
        public AlertNotifier CreateAlertNotifier() => new UsFbiSarNotifier();
    }
}