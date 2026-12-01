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
public class ProjectsController(IProjectService _projectService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<ProjectResponse>>> GetAll([FromQuery]PaginationRequest request, CancellationToken ct)
    {
        var projects = await _projectService.GetAllWithTasksPaged(request, ct);
        return Ok(projects);
    }

    [HttpGet("{projectId:guid}")]
    public async Task<ActionResult<ProjectResponse>> GetById(Guid projectId, CancellationToken ct)
    {
        var project = await _projectService.GetWithTasksById(projectId, ct);
        return Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectResponse>> Create([FromBody]CreateProjectRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        var result = await _projectService.Create(currentUserId, request, ct);

        return CreatedAtAction(nameof(GetById), new {projectId = result.Id}, result);
    }

    [HttpPatch("{projectId:guid}")]
    public async Task<ActionResult> Edit(Guid projectId, UpdateProjectRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _projectService.Edit(projectId, currentUserId, request, ct);

        return NoContent();
    }

    [HttpPut("{projectId:guid}/budget")]
    public async Task<ActionResult> UpdateBudget(Guid projectId, UpdateProjectBudgetRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _projectService.UpdateBudget(projectId, currentUserId, request, ct);

        return NoContent();
    }

    [HttpPost("{projectId:guid}/end")]
    public async Task<ActionResult> EndProject(Guid projectId, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _projectService.EndProject(projectId, currentUserId, ct);

        return NoContent();
    }

    [HttpDelete("{projectId:guid}")]
    public async Task<ActionResult> Delete(Guid projectId, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _projectService.Delete(projectId, currentUserId, ct);

        return NoContent();
    }
}