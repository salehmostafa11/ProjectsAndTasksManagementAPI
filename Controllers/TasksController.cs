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
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
[ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(void))]
public class TasksController(IProjectTaskService _tasksService) : ControllerBase
{
    [HttpGet("projects/{projectId:guid}/tasks")]
    [ProducesResponseType<PagedResponse<ProjectTaskResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [EndpointName("GetTasksByProjectId")]
    [EndpointSummary("Get all tasks belonging to a specific project")]
    [EndpointDescription("Retrieves a paginated list of tasks associated with the specified project ID. Supports pagination through query parameters.")]
    public async Task<ActionResult<PagedResponse<ProjectTaskResponse>>> GetByProjectId(Guid projectId, [FromQuery]PaginationRequest request, CancellationToken ct)
    {
        var tasks = await _tasksService.GetTasksByProjectId(projectId, request, ct);

        return Ok(tasks);
    }

    [HttpGet("tasks/{taskId:guid}")]
    [ProducesResponseType<ProjectTaskResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [EndpointName("GetTaskById")]
    [EndpointSummary("Get a task by ID")]
    [EndpointDescription("Retrieves detailed information about a specific task using its unique identifier.")]
    public async Task<ActionResult<ProjectTaskResponse>> GetByTaskId(Guid taskId, CancellationToken ct)
    {
        var task = await _tasksService.GetTaskById(taskId, ct);

        return Ok(task);
    }

    [HttpPost("projects/{projectId:guid}/tasks")]
    [Consumes("application/json")]
    [ProducesResponseType<ProjectTaskResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [EndpointName("CreateTask")]
    [EndpointSummary("Create a new task in a project")]
    [EndpointDescription("Creates a new task under the specified project.")]
    public async Task<ActionResult<ProjectTaskResponse>> Create(Guid projectId, CreateProjectTaskRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        var response = await _tasksService.Create(projectId, currentUserId, request, ct);

        return CreatedAtAction(nameof(GetByTaskId), new {taskId = response.Id}, response);
    }

    [HttpPatch("tasks/{taskId:guid}")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [EndpointName("EditTask")]
    [EndpointSummary("Update task details")]
    [EndpointDescription("Updates the details of an existing task. Only the project owner is authorized to edit tasks. Completed tasks cannot be modified.")]
    public async Task<ActionResult> Edit(Guid taskId, UpdateProjectTaskRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _tasksService.Edit(taskId, currentUserId, request, ct);

        return NoContent();
    }

    [HttpPatch("tasks/{taskId:guid}/status")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [EndpointName("UpdateTaskStatus")]
    [EndpointSummary("Update task status")]
    [EndpointDescription("Updates the status of an existing task. The project owner and assigned user are allowed to change the task status according to the defined business rules. Completed tasks cannot transition to another status.")]
    public async Task<ActionResult> UpdateStatus(Guid taskId, UpdateProjectTaskStatusRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _tasksService.UpdateStatus(taskId, currentUserId, request, ct);

        return NoContent();
    }

    [HttpPatch("tasks/{taskId:guid}/assignee")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [EndpointName("AssignTaskToUser")]
    [EndpointSummary("Assign a task to a user")]
    [EndpointDescription("Assigns an existing task to a specified user. Only the project owner is authorized to assign tasks. The assigned user must be a registered user.")]
    public async Task<ActionResult> AssignToUser(Guid taskId, AssignProjectTaskToAssigneeRequest request, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        await _tasksService.AssignTaskToUser(taskId, currentUserId, request, ct);

        return NoContent();
    }

    [HttpDelete("tasks/{taskId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [EndpointName("DeleteTask")]
    [EndpointSummary("Delete a task")]
    [EndpointDescription("Permanently deletes an existing task. Only the project owner is authorized to delete tasks.")]
    public async Task<ActionResult> Delete(Guid taskId, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();

        await _tasksService.Delete(taskId, currentUserId, ct);

        return NoContent();
    }
}