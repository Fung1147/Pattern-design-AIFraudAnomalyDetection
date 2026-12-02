namespace Factory.Method.Models.Products
{
    public class EwalletExtractor : TransactionExtractor
    {
        public string ChannelType { get; } = "E-wallet";
        private string _std = "TR-W 1.0";

        public void ParseData(TransactionData data)
            => Console.WriteLine($"[{ChannelType}] = {data.TransactionId} -> {data.Amount:N2} บาท");
        public void MaskPii(TransactionData data)
        {
            data.AccountId = "XXXX-XXX-" + data.AccountId[^3..];
            Console.WriteLine($"[{ChannelType}] ปิดบังเลขบัตรตามมาตรฐาน {_std} -> {data.AccountId}");
        }
        public void ExtractFeatures(TransactionData data)
        {
            data.AiFeatures["amount_ratio"] = (double)(data.Amount / 10000m);
            Console.WriteLine($"[{ChannelType}] สกัด Feature สำเร็จ: {data.AiFeatures.Count} ตัวแปร");
        }

    }
}