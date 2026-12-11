using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Repositories
{
    
    public class UserAdminRepository : IUserAdminRepository
    {
        private readonly OutpostDbContext _db;

        public UserAdminRepository(OutpostDbContext db)
        {
            _db = db;
        }

        public async Task<List<AdminUserDto>> GetAllAsync(bool includeArchived)
        {
            List<AdminUserDto> users = await (
                from user in _db.Users
                join role in _db.Roles on user.RoleId equals role.RoleId
                where includeArchived || user.ArchivedAtUtc == null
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

        public async Task<AdminUserDto?> GetByIdAsync(int id)
        {


            AdminUserDto? userAdmin = await (
                from user in _db.Users
                join role in _db.Roles on user.RoleId equals role.RoleId
                where user.UserId == id
                orderby user.Username
                select new AdminUserDto
                {
                    Id = user.UserId,
                    Username = user.Username,
                    RoleId = role.RoleId,
                    Role = role.RoleName,
                    ArchivedAtUtc = user.ArchivedAtUtc,
                }).FirstOrDefaultAsync();

            return userAdmin;

        }

        public async Task<User?> FindByIdAsync(int userId) 
        {
            return await _db.Users.FindAsync(userId);
        }

        public async Task SaveChangesAsync() 
        {
            await _db.SaveChangesAsync();

        }

        public async Task<bool> TrySaveChangesAsync()
        {
            try
            {
                await _db.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException exception) when
                (DatabaseErrors.GetErrorNumber(exception) == DatabaseErrors.DuplicateKey)
            {
                return false;
            }
        }

        public async Task<bool> FindUserByUsernameAsync(string username)
        {
            bool usernameTaken = await _db.Users.AnyAsync(
            user => user.Username == username);

            return usernameTaken;
        }

        public async Task<bool> RoleExistsAsync(int roleId)
        {
            bool roleIdTaken = await _db.Roles.AnyAsync(
            user => user.RoleId == roleId);

            return roleIdTaken;
        }

        public void AddNewUser(User user)
        {
            _db.Users.Add(user);
        }

        public async Task<bool> CheckUserNameAsync(string username, int userId)
        {
            bool usernameMatch = await _db.Users.AnyAsync(
            user => user.Username == username && user.UserId != userId);

            return usernameMatch;
        }
    }
}

