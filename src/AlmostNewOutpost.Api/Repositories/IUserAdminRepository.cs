using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Repositories
{
    public interface IUserAdminRepository
    {
        Task<List<AdminUserDto>> GetAllAsync(bool includeArchived);

        Task<AdminUserDto?> GetByIdAsync(int id);

        Task<User?> FindByIdAsync(int userId);
        Task SaveChangesAsync();

        Task<bool> FindUserByUsernameAsync(string username);

        Task<bool> RoleExistsAsync(int roleId);

        void AddNewUser(User user);

        Task<bool> CheckUserNameAsync(string username, int userId);
        
        Task<bool> TrySaveChangesAsync();

    }
}
