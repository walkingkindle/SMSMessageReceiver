namespace Domain.Entities
{
    public class SMSPaymentMessage
    {
        public int Id { get; set; }

        public required string PayorName { get; set; }

        public required int Amount { get; set; }
    }
}
