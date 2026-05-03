using MiniApi2.Models;
using MiniApi2.Services;

namespace MiniApi2.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        app.MapGet("/api/tasks", async (TaskFileStorage storage) =>
            Results.Ok(await storage.GetAllAsync()))
            .WithName("GetTasks")
            .WithDescription("Возвращает список всех задач");

        app.MapGet("/api/tasks/completed", async (TaskFileStorage storage) =>
            Results.Ok(await storage.GetCompletedAsync()))
            .WithName("GetCompletedTasks")
            .WithDescription("Возвращает список заверщенных задач");

        app.MapGet("/api/tasks/{id:int}", async (int id, TaskFileStorage storage) =>
        {
            var task = await storage.GetByIdAsync(id);
            return task is null ? Results.NotFound() : Results.Ok(task);
        })
            .WithName("GetTaskById")
            .WithDescription("Возвращает задачу по id");

        app.MapPost("/api/tasks", async (CreateTaskRequest request, TaskFileStorage storage) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return Results.BadRequest("Укажите название!");
            }

            var task = await storage.CreateAsync(request);
            return Results.Created($"/api/tasks/{task.Id}", task);
        })
            .WithName("CreateTask")
            .WithDescription("Создает новую задачу");

        app.MapPut("/api/tasks/{id:int}", async (int id, UpdateTaskRequest request, TaskFileStorage storage) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return Results.BadRequest("Укажите название!");
            }

            var task = await storage.UpdateAsync(id, request);
            return task is null ? Results.NotFound() : Results.Ok(task);
        })
            .WithName("UpdateTask")
            .WithDescription("Обновляет задачу");

        app.MapDelete("/api/tasks/{id:int}", async (int id, TaskFileStorage storage) =>
        {
            var deleted = await storage.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
            .WithName("DeleteTask")
            .WithDescription("Удаляет задачу");
    }
}
