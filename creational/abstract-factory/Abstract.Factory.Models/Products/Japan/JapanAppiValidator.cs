namespace Abstract.Factory.Models.Products.Japan
{
    public class JapanAppiValidator : ComplianceValidator
    {

        public override void Validate()
        {
            Console.WriteLine("[JP-APPI-Validator] ตรวจสอบมาตรฐานความปลอดภัย FSA");
        }
    }
}