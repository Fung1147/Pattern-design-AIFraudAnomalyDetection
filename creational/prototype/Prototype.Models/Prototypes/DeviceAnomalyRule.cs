using Prototype.Models.Entities;

namespace Prototype.Models.Prototypes
{
    public class DeviceAnomalyRule : FraudRule
    {
        public double MinTrustScore { get; set; }
        public bool BlockRootedDevice { get; set; }

        public DeviceAnomalyRule(string ruleId, string ruleName, double riskWeight, double minTrustScore, bool blockRootedDevice)
            : base(ruleId, ruleName, riskWeight)
        {
            MinTrustScore = minTrustScore;
            BlockRootedDevice = blockRootedDevice;
        }

        public override FraudRule Clone()
        {
            return new DeviceAnomalyRule(RuleId, RuleName, RiskWeight, MinTrustScore, BlockRootedDevice);
        }

        public override double Evaluate(FraudTransaction tx)
        {
            if ((BlockRootedDevice && tx.IsRootedDevice) || tx.DeviceTrustScore < MinTrustScore)
                return RiskWeight;
            return 0.0;
        }

        public override string GetRuleDetails()
        {
            return $"[{RuleId}] {RuleName} | Weight: {RiskWeight:F2} | MinTrust: {MinTrustScore:F2}, BlockRooted: {BlockRootedDevice}";
        }
    }
}