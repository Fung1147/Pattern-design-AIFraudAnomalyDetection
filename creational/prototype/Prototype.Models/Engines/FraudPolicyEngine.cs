using Prototype.Models.Entities;
using Prototype.Models.Prototypes;

namespace Prototype.Models.Engines
{
    public class FraudPolicyEngine
    {
        public string EnvironmentName { get; set; }
        public double BlockThreshold { get; set; }
        public List<FraudRule> Rules { get; private set; }

        public FraudPolicyEngine(string environmentName, double blockThreshold)
        {
            EnvironmentName = environmentName;
            BlockThreshold = blockThreshold;
            Rules = new List<FraudRule>();
        }

        public void AddRule(FraudRule rule)
        {
            Rules.Add(rule);
        }

        // โคลนกฎเฉพาะข้อที่เลือกจาก Engine อื่น (Deep Copy)
        public void CloneSingleRuleFrom(FraudPolicyEngine sourceEngine, int ruleIndex)
        {
            if (ruleIndex >= 0 && ruleIndex < sourceEngine.Rules.Count)
            {
                FraudRule clonedRule = sourceEngine.Rules[ruleIndex].Clone();
                Rules.Add(clonedRule);
            }
        }

        // โคลนกฎทั้งหมดจาก Engine ต้นแบบมาสร้างชุดใหม่ (Deep Copy ทั้ง List)
        public void CloneAllRulesFrom(FraudPolicyEngine sourceEngine)
        {
            foreach (var rule in sourceEngine.Rules)
            {
                Rules.Add(rule.Clone());
            }
        }

        public void EvaluateTransaction(FraudTransaction tx)
        {
            double totalRiskScore = 0.0;
            foreach (var rule in Rules)
            {
                totalRiskScore += rule.Evaluate(tx);
            }

            string decision = totalRiskScore >= BlockThreshold ? "BLOCKED (HIGH RISK)" : "APPROVED";
            Console.WriteLine($"[{EnvironmentName}] Tx: {tx.TransactionId} | Total Risk: {totalRiskScore:F2} (Threshold: {BlockThreshold:F2}) => {decision}");
        }

        public void DisplayPolicy()
        {
            Console.WriteLine($"==========================================================================");
            Console.WriteLine($"Policy Engine : {EnvironmentName} (Block Threshold: {BlockThreshold:F2})");
            Console.WriteLine($"Active Rules  : {Rules.Count} rules");
            foreach (var rule in Rules)
            {
                Console.WriteLine($"  - {rule.GetRuleDetails()}");
            }
            Console.WriteLine($"==========================================================================\n");
        }
    }
}