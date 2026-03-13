namespace DonationApp.Models
{
    public class DonationClass
    {

        public int Id { get; set; }

        public string DonorName { get; set; }

        public string Organization { get; set; }

        public decimal Amount { get; set; }

        public string TransactionUuid { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

    }
}
