using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Services
{
    public interface IAdminRolesService
    {
        Task<List<RoleDto>> GetAll();

        Task<RoleDto?> FindRoleByIdAsync(int roleId);
        Task<List<AdminUserDto>?> GetUsersByRoleIdAsync(int roleId);
    }
}
