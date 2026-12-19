namespace MyConApp.EN
{
    internal class Subscription
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int Status { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
