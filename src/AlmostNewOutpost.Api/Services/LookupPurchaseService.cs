using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Repositories;
using AlmostNewOutpost.Api.Models.Requests;
using Microsoft.AspNetCore.Identity;
using AlmostNewOutpost.Api.Models.Rows;

namespace AlmostNewOutpost.Api.Services
{
    public class LookupPurchaseService : ILookupPurchaseRepository
    {
        private readonly ILookupPurchaseRepository _lookupPurchaseId;

        public LookupPurchaseService(ILookupPurchaseRepository lookupPurchaseId) 
        {
            _lookupPurchaseId = lookupPurchaseId;
        }

        public async Task<LookupPurchaseDto> GetLookupIdAsync(int purchaseId)
        {
            return await _lookupPurchaseId.GetLookupIdAsync(purchaseId);
        }
    }
}
