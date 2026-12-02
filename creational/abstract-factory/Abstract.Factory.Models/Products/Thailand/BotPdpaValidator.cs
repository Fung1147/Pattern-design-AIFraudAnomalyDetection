namespace Abstract.Factory.Models.Products.Thailand
{
    public class BotPdpaValidator : ComplianceValidator
    {
        public override void Validate()
        {
            Console.WriteLine("[TH-BOT-PDPA-Validator] ตรวจสอบสแกนใบหน้า");
        }
    }
}