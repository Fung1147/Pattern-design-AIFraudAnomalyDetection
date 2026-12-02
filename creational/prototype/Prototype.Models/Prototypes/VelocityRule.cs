using Prototype.Models.Entities;

namespace Prototype.Models.Prototypes
{
    public class VelocityRule : FraudRule
    {
        public int MaxTxCount { get; set; }
        public int TimeWindowMinutes { get; set; }

        public VelocityRule(string ruleId, string ruleName, double riskWeight, int maxTxCount, int timeWindowMinutes)
            : base(ruleId, ruleName, riskWeight)
        {
            MaxTxCount = maxTxCount;
            TimeWindowMinutes = timeWindowMinutes;
        }

        public override FraudRule Clone()
        {
            return new VelocityRule(RuleId, RuleName, RiskWeight, MaxTxCount, TimeWindowMinutes);
        }

        public override double Evaluate(FraudTransaction tx)
        {
            return tx.RecentTxCountInWindow > MaxTxCount ? RiskWeight : 0.0;
        }

        public override string GetRuleDetails()
        {
            return $"[{RuleId}] {RuleName} | Weight: {RiskWeight:F2} | Limit: > {MaxTxCount} tx / {TimeWindowMinutes} mins";
        }
    }
}