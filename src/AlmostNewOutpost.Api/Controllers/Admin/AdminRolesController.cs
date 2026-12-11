using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/roles")]
    public class AdminRolesController : ControllerBase
    {
        private readonly IAdminRolesService _roles;

        public AdminRolesController(IAdminRolesService rolesService)
        {
            _roles = rolesService;
        }

        [HttpGet]
        public async Task<List<RoleDto>> GetAll()
        {
            List<RoleDto> roles = await _roles.GetAll();
            return roles;

        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoleDto>> GetByRoleIdAsync([FromRoute] int id)
        {
            RoleDto? role = await _roles.FindRoleByIdAsync(id);

            if(role == null) 
            {
                return Problem(
                    title: "Role not found.",
                    statusCode: StatusCodes.Status404NotFound);
            }

            return Ok(role);
        }

        [HttpGet("{id:int}/users")]
        public async Task<ActionResult<List<AdminUserDto>>> GetUsersByIdAsync([FromRoute] int id)
        {
            // step 1: check if the role exist in the first place.

            List<AdminUserDto>? users = await _roles.GetUsersByRoleIdAsync(id);

            // step 2: Get the users by roleId.
            if (users == null)
            {
                return Problem(
                    title: "Role not found.",
                    statusCode: StatusCodes.Status404NotFound);
            }

            return Ok(users);
        }
    }
}