using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projects_And_Tasks_Management_WebAPI.Extensions;
using Projects_And_Tasks_Management_WebAPI.IServices;
using Projects_And_Tasks_Management_WebAPI.Requests;
using Projects_And_Tasks_Management_WebAPI.Requests.ProjectTaskRequests;
using Projects_And_Tasks_Management_WebAPI.Responses;
using Projects_And_Tasks_Management_WebAPI.Responses.Common;

namespace Projects_And_Tasks_Management_WebAPI.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class TasksController(IProjectTaskService _tasksService) : ControllerBase
{
    [HttpGet("projects/{projectId:guid}/tasks")]
    public async Task<ActionResult<PagedResponse<ProjectTaskResponse>>> GetByProjectId(Guid projectId, [FromQuery]PaginationRequest request, CancellationToken ct)
    {
        var task = await _tasksService.GetTasksByProjectId(projectId, request, ct);

        return Ok(task);
    }

    [HttpGet("tasks/{taskId:guid}")]
    public async Task<ActionResult<ProjectTaskResponse>> GetByTaskId(Guid taskId, CancellationToken ct)
    {
        var task = await _tasksService.GetTaskById(taskId, ct);

        return Ok(task);
    }

    [HttpPost("projects/{projectId:guid}/tasks")]
    public async Task<ActionResult<ProjectTaskResponse>> Create(Guid projectId, CreateProjectTaskRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        var response = await _tasksService.Create(projectId, currentUserId, request, ct);

        return CreatedAtAction(nameof(GetByTaskId), new {taskId = response.Id}, response);
    }

    [HttpPatch("tasks/{taskId:guid}")]
    public async Task<ActionResult> Edit(Guid taskId, UpdateProjectTaskRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _tasksService.Edit(taskId, currentUserId, request, ct);

        return NoContent();
    }

    [HttpPatch("tasks/{taskId:guid}/status")]
    public async Task<ActionResult> UpdateStatus(Guid taskId, UpdateProjectTaskStatusRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _tasksService.UpdateStatus(taskId, currentUserId, request, ct);

        return NoContent();
    }

    [HttpPatch("tasks/{taskId:guid}/assignee")]
    public async Task<ActionResult> AssignToUser(Guid taskId, AssignProjectTaskToAssigneeRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _tasksService.AssignTaskToUser(taskId, currentUserId, request, ct);

        return NoContent();
    }

    [HttpDelete("tasks/{taskId:guid}")]
    public async Task<ActionResult> Delete(Guid taskId, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();

        await _tasksService.Delete(taskId, currentUserId, ct);

        return NoContent();
    }
}