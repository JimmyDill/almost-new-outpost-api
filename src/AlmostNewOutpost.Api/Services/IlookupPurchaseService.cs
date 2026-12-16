using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Requests;

namespace AlmostNewOutpost.Api.Services
{
    public interface IlookupPurchaseService
    {
        Task<LookupPurchaseDto> GetLookupAsync(int lookupProductId);
    }
}
