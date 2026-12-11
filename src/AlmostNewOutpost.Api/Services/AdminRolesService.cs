using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Repositories;


namespace AlmostNewOutpost.Api.Services
{
    public class AdminRolesService : IAdminRolesService
    {
        private readonly IAdminRolesRepository _roles;

        public AdminRolesService(IAdminRolesRepository roles)
        {
            _roles = roles;
        }

        public async Task<List<RoleDto>> GetAll()
        {
            return await _roles.GetAll();
        }

        public async Task<RoleDto?> FindRoleByIdAsync(int roleId)
        {
            return await _roles.GetRoleByIdAsync(roleId);
        }

        public async Task<List<AdminUserDto>?> GetUsersByRoleIdAsync(int roleId)
        {
            RoleDto? role = await _roles.GetRoleByIdAsync(roleId);

            if ( role == null)
            {
                return null;
            }

            return await _roles.GetUsersByRoleIdAsync(roleId);
        }
    }
}
