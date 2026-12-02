namespace Abstract.Factory.Models.Products.Us
{
    public class UsFicoAiScorer : AiScorer
    {
        public override void CalculateRiskScore()
        {
            Console.WriteLine("[US-FICO-AiScorer] วิเคราะห์ธุรกรรมและประมวลผล Fico Model");
        }
    }
}