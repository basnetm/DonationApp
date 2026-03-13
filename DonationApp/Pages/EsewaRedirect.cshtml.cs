using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace DonationApp.Pages
{
    public class EsewaRedirectModel : PageModel
    {
        public string Amount { get; set; }
        public string TaxAmount { get; set; }
        public string TotalAmount { get; set; }
        public string TransactionUuid { get; set; }
        public string ProductCode { get; set; }
        public string ProductServiceCharge { get; set; }
        public string ProductDeliveryCharge { get; set; }
        public string SuccessUrl { get; set; }
        public string FailureUrl { get; set; }
        public string SignedFieldNames { get; set; }
        public string Signature { get; set; }

        public void OnGet(decimal amount, string transactionUuid)
        {
            Amount = amount.ToString("0.##");
            TaxAmount = "0";
            ProductServiceCharge = "0";
            ProductDeliveryCharge = "0";
            TotalAmount = Amount;
            TransactionUuid = transactionUuid;
            ProductCode = "EPAYTEST";
            SuccessUrl = "https://localhost:5001/Success";
            FailureUrl = "https://localhost:5001/Failure";
            SignedFieldNames = "total_amount,transaction_uuid,product_code";

            string secretKey = "8gBm/:&EnhH.1/q";
            string message = $"total_amount={TotalAmount},transaction_uuid={TransactionUuid},product_code={ProductCode}";
            Signature = GenerateSignature(message, secretKey);
        }

        private string GenerateSignature(string message, string secretKey)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            var messageBytes = Encoding.UTF8.GetBytes(message);

            using var hmac = new HMACSHA256(keyBytes);
            var hash = hmac.ComputeHash(messageBytes);
            return Convert.ToBase64String(hash);
        }
    }
}