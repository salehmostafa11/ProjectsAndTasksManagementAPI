using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projects_And_Tasks_Management_WebAPI.Extensions;
using Projects_And_Tasks_Management_WebAPI.IServices;
using Projects_And_Tasks_Management_WebAPI.Requests;
using Projects_And_Tasks_Management_WebAPI.Requests.ProjectRequests;
using Projects_And_Tasks_Management_WebAPI.Responses;
using Projects_And_Tasks_Management_WebAPI.Responses.Common;

namespace Projects_And_Tasks_Management_WebAPI.Controllers;

[ApiController]
[Route("api/projects")]
[Authorize]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
[ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(void))]
public class ProjectsController(IProjectService _projectService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResponse<ProjectResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [EndpointName("GetProjects")]
    [EndpointSummary("Get all projects")]
    [EndpointDescription("Retrieves a paginated list of all projects, including their associated tasks. Supports pagination through query parameters.")]
    public async Task<ActionResult<PagedResponse<ProjectResponse>>> GetAll([FromQuery]PaginationRequest request, CancellationToken ct)
    {
        var projects = await _projectService.GetAllWithTasksPaged(request, ct);
        return Ok(projects);
    }

    [HttpGet("{projectId:guid}")]
    [ProducesResponseType<ProjectResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [EndpointName("GetProjectById")]
    [EndpointSummary("Get a project by ID")]
    [EndpointDescription("Retrieves detailed information about a specific project, including its associated tasks, using its unique identifier.")]
    public async Task<ActionResult<ProjectResponse>> GetById(Guid projectId, CancellationToken ct)
    {
        var project = await _projectService.GetWithTasksById(projectId, ct);
        return Ok(project);
    }

    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType<ProjectResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [EndpointName("CreateProject")]
    [EndpointSummary("Create a new project")]
    [EndpointDescription("Creates a new project using the provided information. The authenticated user's ID is automatically assigned as the project owner.")]
    public async Task<ActionResult<ProjectResponse>> Create([FromBody]CreateProjectRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        var result = await _projectService.Create(currentUserId, request, ct);

        return CreatedAtAction(nameof(GetById), new {projectId = result.Id}, result);
    }

    [HttpPatch("{projectId:guid}")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [EndpointName("EditProject")]
    [EndpointSummary("Update project details")]
    [EndpointDescription("Updates the details of an existing project. Only the project owner is authorized to edit the project. Projects that have already ended cannot be modified.")]
    public async Task<ActionResult> Edit(Guid projectId, UpdateProjectRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _projectService.Edit(projectId, currentUserId, request, ct);

        return NoContent();
    }

    [HttpPut("{projectId:guid}/budget")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [EndpointName("UpdateProjectBudget")]
    [EndpointSummary("Update project budget")]
    [EndpointDescription("Updates the budget of an existing project. Only the project owner is authorized to update the budget. The budget is managed independently of the project's tasks.")]
    public async Task<ActionResult> UpdateBudget(Guid projectId, UpdateProjectBudgetRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _projectService.UpdateBudget(projectId, currentUserId, request, ct);

        return NoContent();
    }

    [HttpPost("{projectId:guid}/end")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [EndpointName("EndProject")]
    [EndpointSummary("End a project")]
    [EndpointDescription("Marks an existing project as ended by setting its actual end date to the current UTC date and time. Only the project owner can end the project. The project must contain at least one task, and all associated tasks must be either completed or cancelled. Projects that have already ended cannot be ended again.")]
    public async Task<ActionResult> EndProject(Guid projectId, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _projectService.EndProject(projectId, currentUserId, ct);

        return NoContent();
    }

    [HttpDelete("{projectId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [EndpointName("DeleteProject")]
    [EndpointSummary("Delete a project")]
    [EndpointDescription("Permanently deletes an existing project and its associated tasks. Only the project owner is authorized to delete the project. All associated tasks must be either completed or cancelled before deletion.")]
    public async Task<ActionResult> Delete(Guid projectId, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _projectService.Delete(projectId, currentUserId, ct);

        return NoContent();
    }
}