using Prototype.Models.Engines;
using Prototype.Models.Entities;
using Prototype.Models.Prototypes;

Console.WriteLine("=== Prototype Pattern ===\n");

// 1. สร้างชุดกฎหลักที่ใช้งานจริงบน Production
FraudPolicyEngine productionEngine = new FraudPolicyEngine("PRODUCTION-BANKING", 0.70);
productionEngine.AddRule(new VelocityRule("R01", "Rapid Transfer Burst", 0.35, maxTxCount: 5, timeWindowMinutes: 10));
productionEngine.AddRule(new GeoLocationRule("R02", "Impossible Travel & Sanction", 0.45, maxSpeedKmh: 900.0, blockedCountryCode: "KP"));
productionEngine.AddRule(new AmountSpikeRule("R03", "Unusual High Value Spike", 0.30, multiplierLimit: 5.0));
productionEngine.AddRule(new DeviceAnomalyRule("R04", "Untrusted / Rooted Device", 0.40, minTrustScore: 0.60, blockRootedDevice: true));

Console.WriteLine(">>> 1. Initial Production Policy:");
productionEngine.DisplayPolicy();

// 2. โคลนกฎทั้งหมดจาก Production มาที่ Sandbox เพื่อทดลองปรับความเข้มงวด (Deep Copy)
FraudPolicyEngine sandboxEngine = new FraudPolicyEngine("SANDBOX-AI-EXPERIMENT", 0.60);
sandboxEngine.CloneAllRulesFrom(productionEngine);

// ปรับแก้พารามิเตอร์ใน Sandbox (ลด MaxTxCount จาก 5 เหลือ 2 และลด MultiplierLimit จาก 5.0 เหลือ 2.0)
if (sandboxEngine.Rules[0] is VelocityRule sandboxVelocity)
{
    sandboxVelocity.MaxTxCount = 2;
    sandboxVelocity.RuleName += " [TUNED]";
}
if (sandboxEngine.Rules[2] is AmountSpikeRule sandboxSpike)
{
    sandboxSpike.MultiplierLimit = 2.0;
    sandboxSpike.RuleName += " [TUNED]";
}

Console.WriteLine(">>> 2. Cloned & Modified Sandbox Policy:");
sandboxEngine.DisplayPolicy();

Console.WriteLine(">>> 3. Verify Production Policy Remains Untouched (Deep Copy Proof):");
productionEngine.DisplayPolicy();

// 4. ทดสอบโคลนกฎเฉพาะข้อ (CloneSingleRuleFrom) ไปสร้างชุดกฎย่อยสำหรับ Mobile Lite
FraudPolicyEngine mobileLiteEngine = new FraudPolicyEngine("MOBILE-LITE-BRANCH", 0.50);
mobileLiteEngine.CloneSingleRuleFrom(productionEngine, 3); // โคลนเฉพาะกฎ R04 (DeviceAnomalyRule)
Console.WriteLine(">>> 4. Single-Rule Cloned Policy (Mobile Lite):");
mobileLiteEngine.DisplayPolicy();

// 5. ทดสอบประเมินธุรกรรมต้องสงสัยเทียบกันระหว่าง Production กับ Sandbox
FraudTransaction suspiciousTx = new FraudTransaction
{
    TransactionId = "TX-99881",
    AccountId = "ACC-TH-001",
    Amount = 30000,
    UserAverageAmount = 10000, // สูงกว่าค่าเฉลี่ย 3 เท่า (ยังไม่เกิน 5x ของ Prod แต่เกิน 2x ของ Sandbox)
    RecentTxCountInWindow = 4, // โอน 4 ครั้งใน 10 นาที (ยังไม่เกิน 5 ของ Prod แต่เกิน 2 ของ Sandbox)
    TravelSpeedKmh = 120,
    CountryCode = "TH",
    DeviceTrustScore = 0.85,
    IsRootedDevice = false
};

Console.WriteLine(">>> 5. Transaction Evaluation Comparison:");
productionEngine.EvaluateTransaction(suspiciousTx);
sandboxEngine.EvaluateTransaction(suspiciousTx);