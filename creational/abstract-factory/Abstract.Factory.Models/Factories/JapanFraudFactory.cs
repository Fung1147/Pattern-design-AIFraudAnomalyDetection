using Abstract.Factory.Models.Products;
using Abstract.Factory.Models.Products.Japan;

namespace Abstract.Factory.Models.Factories
{
    public class JapanFraudFactory : RegionalFraudFactory
    {
        public AiScorer CreateAiScorer() => new JapanZenginAiScorer();
        public ComplianceValidator CreateComplianceValidator() => new JapanAppiValidator();
        public AlertNotifier CreateAlertNotifier() => new JapanJfsaNotifier();
    }
}