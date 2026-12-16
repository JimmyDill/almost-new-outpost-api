using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Requests;

namespace AlmostNewOutpost.Api.Services
{
    public interface IUserService
    {
        Task<List<AdminUserDto>> GetAllAsync(bool includeArchived);
        Task<AdminUserDto?> GetByIdAsync(int userId);

        Task<UserOperationStatus> ArchiveAsync(int userId);

        Task<UserOperationStatus> RestoreAsync(int userId);
        Task<UserOperationResult> CreateAsync(CreateUserRequest request);
        Task<UserOperationResult> UpdateAsync(int userId, UpdateUserRequest request);
    }
}
