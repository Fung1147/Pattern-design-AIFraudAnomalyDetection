using Prototype.Models.Entities;

namespace Prototype.Models.Prototypes
{
    public class AmountSpikeRule : FraudRule
    {
        public double MultiplierLimit { get; set; }

        public AmountSpikeRule(string ruleId, string ruleName, double riskWeight, double multiplierLimit)
            : base(ruleId, ruleName, riskWeight)
        {
            MultiplierLimit = multiplierLimit;
        }

        public override FraudRule Clone()
        {
            return new AmountSpikeRule(RuleId, RuleName, RiskWeight, MultiplierLimit);
        }

        public override double Evaluate(FraudTransaction tx)
        {
            return tx.Amount > (tx.UserAverageAmount * MultiplierLimit) ? RiskWeight : 0.0;
        }

        public override string GetRuleDetails()
        {
            return $"[{RuleId}] {RuleName} | Weight: {RiskWeight:F2} | Spike Limit: > {MultiplierLimit:F1}x of Avg";
        }
    }
}