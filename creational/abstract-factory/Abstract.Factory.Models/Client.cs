using Abstract.Factory.Models.Factories;
using Abstract.Factory.Models.Products;

namespace Abstract.Factory.Models
{
    public class Client
    {
        public RegionalFraudFactory Factory { get; set; }

        public Client(RegionalFraudFactory factory)
        {
            Factory = factory;
        }

        public void Process()
        {
            ComplianceValidator validator = Factory.CreateComplianceValidator();
            AiScorer aiScorer = Factory.CreateAiScorer();
            AlertNotifier notifier = Factory.CreateAlertNotifier();

            validator.Validate();
            aiScorer.CalculateRiskScore();
            notifier.DispatchAlert();
            Console.WriteLine();
        }
    }
}