namespace Abstract.Factory.Models.Products.Thailand
{
    public class ThaiBehaviorAiScorer : AiScorer
    {
        public override void CalculateRiskScore()
        {
            Console.WriteLine($"[TH-Behavior-AiScorer] วิเคราะห์ธุรกรรมและประมวลผล Thai Model ");
        }
    }
}