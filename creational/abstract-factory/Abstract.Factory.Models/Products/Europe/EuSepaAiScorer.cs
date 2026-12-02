namespace Abstract.Factory.Models.Products.Europe
{
    public class EuSepaAiScorer : AiScorer
    {
        public override void CalculateRiskScore()
        {
  
            Console.WriteLine("[EU-SEPA-AiScorer] กำลังประมวลคะแนนจาก EuSpa model");
        }
    }
}