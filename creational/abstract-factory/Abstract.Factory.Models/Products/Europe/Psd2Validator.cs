namespace Abstract.Factory.Models.Products.Europe
{
    public class Psd2Validator : ComplianceValidator
    {
        public override void Validate()
        {
            Console.WriteLine("[EU-PSD2-Validate] ตรวจสอบ Customer Authentication");
        }
    }
}