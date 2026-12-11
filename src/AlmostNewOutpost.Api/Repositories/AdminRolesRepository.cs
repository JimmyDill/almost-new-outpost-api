using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Repositories
{
    public class AdminRolesRepository : IAdminRolesRepository
    {

        private readonly OutpostDbContext _db;

        public AdminRolesRepository(OutpostDbContext db)
        {
            _db = db;
        }

        public async Task<List<RoleDto>> GetAll()
        {
            List<RoleDto> roles = await _db.Roles
                .OrderBy(role => role.RoleId)
                .Select(role => new RoleDto { RoleId = role.RoleId, RoleName = role.RoleName })
                .ToListAsync();

            return roles;
        }

        public async Task<RoleDto?> GetRoleByIdAsync(int roleId) 
        {
            RoleDto? adminRole = await (
                from role in _db.Roles
                where role.RoleId == roleId
                select new RoleDto
                {
                    RoleId = role.RoleId,
                    RoleName = role.RoleName

                }).FirstOrDefaultAsync();

            return adminRole;
        }

        public async Task<List<AdminUserDto>> GetUsersByRoleIdAsync (int roleId)
        {
            List<AdminUserDto> users = await (
                from user in _db.Users
                join role in _db.Roles on user.RoleId equals role.RoleId
                where user.RoleId == roleId && user.ArchivedAtUtc == null
                orderby user.Username
                select new AdminUserDto
                {
                    Id = user.UserId,
                    Username = user.Username,
                    RoleId = role.RoleId,
                    Role = role.RoleName,
                    ArchivedAtUtc = user.ArchivedAtUtc,
                }).ToListAsync();

            return users;
           
                
        }
    }
}
