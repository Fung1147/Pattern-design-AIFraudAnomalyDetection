namespace Abstract.Factory.Models.Products.Us
{
    public class UsFincenValidator : ComplianceValidator
    {
        public override void Validate()
        {
            Console.WriteLine("[US-FinCEN-Notifier] ตรวจสอบการยืนยันตัวตน BSA");
        }
    }
}