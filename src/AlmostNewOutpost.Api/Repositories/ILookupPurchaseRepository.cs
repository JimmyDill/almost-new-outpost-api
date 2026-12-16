using AlmostNewOutpost.Api.Models.Rows;

namespace AlmostNewOutpost.Api.Repositories
{
    public interface ILookupPurchaseRepository
    {
        Task<PurchaseRow> GetPurchaseAsync(int lookupPurchaseId, string productName, int purchaseDate, int finalPrice);
    }
}
