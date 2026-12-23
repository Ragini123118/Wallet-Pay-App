using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WalletApp.Domain.DataContracts;
using WalletApp.Domain.ServiceContracts;
using WalletApp.Domain.ServiceContracts.Dto;
namespace WalletApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly ILogger<ProjectsController> _logger;
       
        public ProjectsController(
            IProjectService projectService,
            ILogger<ProjectsController> logger)
        {
            _projectService = projectService;
            _logger = logger;
        }
       
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<ProjectSummaryDto>>>> GetProjects()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                _logger.LogInformation("GetProjects called with userId: {UserId}", currentUserId);
               
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<List<ProjectSummaryDto>>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var pagination = new PaginationRequest();
                var result = await _projectService.GetProjectsAsync(currentUserId, pagination);
               
                _logger.LogInformation("GetProjects result: Success={Success}, Count={Count}",
                    result.Success, result.Data?.Count ?? 0);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving projects");
                return StatusCode(500, new ApiResponse<List<ProjectSummaryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving projects"
                });
            }
        }
 
        [HttpGet("summaries")]
        public async Task<ActionResult<ApiResponse<List<ProjectSummaryDto>>>> GetProjectSummaries()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                _logger.LogInformation("GetProjectSummaries called with userId: {UserId}", currentUserId);
               
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<List<ProjectSummaryDto>>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var pagination = new PaginationRequest();
                var result = await _projectService.GetProjectsAsync(currentUserId, pagination);
               
                _logger.LogInformation("GetProjectSummaries result: Success={Success}, Count={Count}",
                    result.Success, result.Data?.Count ?? 0);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving project summaries");
                return StatusCode(500, new ApiResponse<List<ProjectSummaryDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving project summaries"
                });
            }
        }
 
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<ProjectDto>>> GetProject(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<ProjectDto>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var result = await _projectService.GetProjectByIdAsync(id, currentUserId);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return NotFound(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving project {ProjectId}", id);
                return StatusCode(500, new ApiResponse<ProjectDto>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the project"
                });
            }
        }
 
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ProjectDto>>> CreateProject(ProjectCreateDto createDto)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUserName = GetCurrentUserName();
               
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<ProjectDto>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                var result = await _projectService.CreateProjectAsync(createDto, currentUserId, currentUserName);
               
                if (result.Success)
                {
                    return CreatedAtAction(nameof(GetProject), new { id = result.Data?.Id }, result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project");
                return StatusCode(500, new ApiResponse<ProjectDto>
                {
                    Success = false,
                    Message = "An error occurred while creating the project"
                });
            }
        }
 
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<ProjectDto>>> UpdateProject(int id, ProjectUpdateDto updateDto)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var currentUserName = GetCurrentUserName();
               
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse<ProjectDto>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                _logger.LogInformation("UpdateProject called for project {ProjectId} by user {UserId}", id, currentUserId);
               
                var result = await _projectService.UpdateProjectAsync(id, updateDto, currentUserId, currentUserName);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating project {ProjectId}", id);
                return StatusCode(500, new ApiResponse<ProjectDto>
                {
                    Success = false,
                    Message = "An error occurred while updating the project"
                });
            }
        }
 
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> DeleteProject(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
               
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Unauthorized(new ApiResponse
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }
               
                _logger.LogInformation("DeleteProject called for project {ProjectId} by user {UserId}", id, currentUserId);
               
                var result = await _projectService.DeleteProjectAsync(id, currentUserId);
               
                if (result.Success)
                {
                    return Ok(result);
                }
               
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting project {ProjectId}", id);
                return StatusCode(500, new ApiResponse
                {
                    Success = false,
                    Message = "An error occurred while deleting the project"
                });
            }
        }
 
        private string GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
        }
       
        private string GetCurrentUserName()
        {
            return User.FindFirst(ClaimTypes.Name)?.Value ?? "";
        }
    }
}