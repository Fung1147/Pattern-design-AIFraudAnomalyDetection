using Prototype.Models.Entities;

namespace Prototype.Models.Prototypes
{
    public abstract class FraudRule
    {
        public string RuleId { get; set; }
        public string RuleName { get; set; }
        public double RiskWeight { get; set; }

        protected FraudRule(string ruleId, string ruleName, double riskWeight)
        {
            RuleId = ruleId;
            RuleName = ruleName;
            RiskWeight = riskWeight;
        }

        public abstract FraudRule Clone();

        public abstract double Evaluate(FraudTransaction tx);

        public abstract string GetRuleDetails();
    }
}