using Prototype.Models.Entities;

namespace Prototype.Models.Prototypes
{
    public class GeoLocationRule : FraudRule
    {
        public double MaxSpeedKmh { get; set; }
        public string BlockedCountryCode { get; set; }

        public GeoLocationRule(string ruleId, string ruleName, double riskWeight, double maxSpeedKmh, string blockedCountryCode)
            : base(ruleId, ruleName, riskWeight)
        {
            MaxSpeedKmh = maxSpeedKmh;
            BlockedCountryCode = blockedCountryCode;
        }

        public override FraudRule Clone()
        {
            return new GeoLocationRule(RuleId, RuleName, RiskWeight, MaxSpeedKmh, BlockedCountryCode);
        }

        public override double Evaluate(FraudTransaction tx)
        {
            if (tx.CountryCode == BlockedCountryCode || tx.TravelSpeedKmh > MaxSpeedKmh)
                return RiskWeight;
            return 0.0;
        }

        public override string GetRuleDetails()
        {
            return $"[{RuleId}] {RuleName} | Weight: {RiskWeight:F2} | MaxSpeed: {MaxSpeedKmh} km/h, Blocked: {BlockedCountryCode}";
        }
    }
}