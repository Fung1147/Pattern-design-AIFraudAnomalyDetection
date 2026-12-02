namespace Abstract.Factory.Models.Products.Japan
{
    public class JapanZenginAiScorer : AiScorer
    {
        public override void CalculateRiskScore()
        {
            Console.WriteLine("[JP-Zengin-AiScorer] กำลังประมวลผล Zengin model ");
        }
    }
}