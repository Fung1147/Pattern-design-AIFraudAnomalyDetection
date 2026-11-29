using Abstract.Factory.Models.Products;

namespace Abstract.Factory.Models.Factories
{
    public interface RegionalFraudFactory
    {
        AiScorer CreateAiScorer();
        ComplianceValidator CreateComplianceValidator();
        AlertNotifier CreateAlertNotifier();
    }
}