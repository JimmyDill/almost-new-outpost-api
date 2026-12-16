using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Services
{
    public class UserOperationResult
    {
        public UserOperationStatus Status { get; set; }
        public AdminUserDto? User { get; set; }
    }
}
