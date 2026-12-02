using Abstract.Factory.Models;
using Abstract.Factory.Models.Factories;
using Abstract.Factory.Models.Products;

namespace Abstract.Factory.Application
{
    class Program
    {
        static void client(RegionalFraudFactory factory)
        {
            ComplianceValidator validator = factory.CreateComplianceValidator();
            AiScorer aiScorer = factory.CreateAiScorer();
            AlertNotifier notifier = factory.CreateAlertNotifier();

            validator.Validate();
            aiScorer.CalculateRiskScore();
            notifier.DispatchAlert();
            Console.WriteLine("");
        }

        static void Main()
        {
            RegionalFraudFactory factory = new ThailandFraudFactory();
            client(factory);

            factory = new EuropeFraudFactory();
            client(factory);

            Console.WriteLine("-----------------------------------------");

            factory = new UsFraudFactory();
            Client fraudClient = new Client(factory);
            fraudClient.Process();

            factory = new JapanFraudFactory();
            fraudClient.Factory = factory;
            fraudClient.Process();
        }
    }
}