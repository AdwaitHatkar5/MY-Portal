using Microsoft.AspNetCore.Mvc;
using CIMT.Portal.Application.Services.Interface;
using CIMT.Portal.Application.Common.Commands.Master;
using Microsoft.AspNetCore.Authorization;

namespace CIMT.Portal.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public ProjectController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }


        [HttpPost("Create")]
        public async Task<IActionResult> CreateProject([FromBody] ProjectCommand command)
        {
            try
            {
                if (command == null || string.IsNullOrEmpty(command.Pname))
                {
                    return BadRequest("Project Name is required");
                }

                var result = await _serviceManager
                    .ProjectService
                    .CreateProject(command);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateProject([FromBody] ProjectCommand command)
        {
            try
            {
                if (command == null || string.IsNullOrEmpty(command.Pname))
                {
                    return BadRequest("Project Name is required");
                }

                var result = await _serviceManager
                    .ProjectService
                    .updateProject(command);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpPost("GetAllProject")]
        public async Task<IActionResult> GetAllProject([FromBody] ProjectGetCommand request)
        {
            try
            {
                if (request == null || request.roleId == null || request.loginId == null)
                {
                    return BadRequest("Role ID and login Id is required");
                }

                var result = await _serviceManager
                .ProjectService
                .GetAllProjectData(request.roleId, request.loginId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    }
}