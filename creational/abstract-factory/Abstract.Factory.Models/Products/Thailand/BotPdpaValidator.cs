namespace Abstract.Factory.Models.Products.Thailand
{
    public class BotPdpaValidator : ComplianceValidator
    {
        public override string RegulationCode { get; } = "TH-BOT-PDPA-2019";

        public override bool Validate(RegionTransaction tx)
        {
            bool passed = !(tx.Amount >= 50000m && !tx.IsBiometricVerified);
            Console.WriteLine($"[{RegulationCode}] ตรวจสอบสแกนใบหน้า ธปท. (ยอด >= 50,000): {(passed ? "ผ่าน" : "ไม่ผ่าน")}");
            return passed;
        }
    }
}