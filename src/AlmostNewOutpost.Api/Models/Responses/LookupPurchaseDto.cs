namespace AlmostNewOutpost.Api.Models.Responses
{
    public class LookupPurchaseDto
    {
        public int PurchaseId { get; set; }
        public string ProductName { get; set; }
        public int PurchaseDate { get; set; }
        public int FinalPrice { get; set; }
    }
}
