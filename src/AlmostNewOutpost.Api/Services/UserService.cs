using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Repositories;
using AlmostNewOutpost.Api.Models.Requests;
using Microsoft.AspNetCore.Identity;
using AlmostNewOutpost.Api.Models.Rows;
using AlmostNewOutpost.Api.Controllers.Admin;
using Microsoft.AspNetCore.Http.HttpResults;
namespace AlmostNewOutpost.Api.Services
{
    public class UserService : IUserService
    {
        private readonly IUserAdminRepository _users;
        private readonly IPasswordHasher<UserRow> _passwordHasher;

        public UserService(IUserAdminRepository users, IPasswordHasher<UserRow> passwordHasher) 
        {
            _users = users;
            _passwordHasher = passwordHasher;
        }

        //Called a pass through

        public async Task<List<AdminUserDto>> GetAllAsync(bool includeArchived)
        {
            return await _users.GetAllAsync(includeArchived);
        }

        //New Method
        public async Task<AdminUserDto?> GetByIdAsync(int userId) 
        {
            return await _users.GetByIdAsync(userId);
        }

        public async Task<UserOperationStatus> ArchiveAsync(int userId)
        {
            User? user = await _users.FindByIdAsync(userId);

            if (user == null)
            {
                return UserOperationStatus.NotFound;
            }

            if (user.ArchivedAtUtc != null)
            {
                return UserOperationStatus.AlreadyArchived;
            }

            user.ArchivedAtUtc = DateTime.UtcNow;
            await _users.SaveChangesAsync();

            return UserOperationStatus.Success;
        }

        public async Task<UserOperationStatus> RestoreAsync(int userId)
        {
            User? user = await _users.FindByIdAsync(userId);

            if (user == null)
            {
                return UserOperationStatus.NotFound;
            }

            if (user.ArchivedAtUtc == null)
            {
                return UserOperationStatus.NotArchived;
            }

            user.ArchivedAtUtc = null;
            await _users.SaveChangesAsync();

            return UserOperationStatus.Success;
        }

        public async Task<UserOperationResult> CreateAsync(CreateUserRequest request) 
        {
            string username = request.Username.Trim();

            bool usernameTaken = await _users.FindUserByUsernameAsync(username);

            if (usernameTaken)
            {
                return new UserOperationResult
                {
                    Status = UserOperationStatus.UsernameTaken
                };
            }

            bool roleExists = await _users.RoleExistsAsync(request.RoleId!.Value);

            if (!roleExists)
            {
                return new UserOperationResult
                {
                    Status = UserOperationStatus.InvalidRole
                };
            }

            string passwordHash = _passwordHasher.HashPassword(new UserRow(), request.Password);

            User user = new User
            {
                Username = username,
                PasswordHash = passwordHash,
                RoleId = request.RoleId!.Value
            };
            _users.AddNewUser(user);

            bool saved = await _users.TrySaveChangesAsync();

            if (!saved)
            {
                return new UserOperationResult
                {
                    Status = UserOperationStatus.UsernameTaken
                };
            }

            AdminUserDto? created = await _users.GetByIdAsync(user.UserId);

            return new UserOperationResult
            {
                Status = UserOperationStatus.Success,
                User = created
            };
        }

        public async Task<UserOperationResult> UpdateAsync(int userId, UpdateUserRequest request)
        {
            string username = request.Username.Trim();

            User? user = await _users.FindByIdAsync(userId);

            if (user == null)
            {
                return new UserOperationResult
                {
                    Status = UserOperationStatus.NotFound
                };
            }

            bool usernameTaken = await _users.CheckUserNameAsync(username, userId);

            if (usernameTaken)
            {
                return new UserOperationResult
                {
                    Status = UserOperationStatus.UsernameTaken
                };
            }

            bool roleExists = await _users.RoleExistsAsync(request.RoleId!.Value);

            if (!roleExists)
            {
                return new UserOperationResult
                {
                    Status = UserOperationStatus.InvalidRole
                };
            }

            bool saved = await _users.TrySaveChangesAsync();

            if (!saved)
            {
                return new UserOperationResult
                {
                    Status = UserOperationStatus.UsernameTaken
                };
            }

            AdminUserDto? updated = await _users.GetByIdAsync(userId);

            return new UserOperationResult
            {
                Status = UserOperationStatus.Success,
                User = updated
            };
        }

    }
}
