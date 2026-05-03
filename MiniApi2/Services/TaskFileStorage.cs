using System.Text.Json;
using MiniApi2.Models;

namespace MiniApi2.Services;

public class TaskFileStorage
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public TaskFileStorage(IWebHostEnvironment environment)
    {
        _filePath = Path.Combine(environment.ContentRootPath, "Data", "tasks.json");
        EnsureStorageCreated();
    }

    public async Task<List<TaskModel>> GetAllAsync()
    {
        await _lock.WaitAsync();

        try
        {
            return await ReadTasksAsync();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<List<TaskModel>> GetCompletedAsync()
    {
        await _lock.WaitAsync();

        try
        {
            var tasks = await ReadTasksAsync();
            return tasks.Where(task => task.IsCompleted).ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<TaskModel?> GetByIdAsync(int id)
    {
        await _lock.WaitAsync();

        try
        {
            var tasks = await ReadTasksAsync();
            return tasks.FirstOrDefault(task => task.Id == id);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<TaskModel> CreateAsync(CreateTaskRequest request)
    {
        await _lock.WaitAsync();

        try
        {
            var tasks = await ReadTasksAsync();
            var nextId = tasks.Count == 0 ? 1 : tasks.Max(task => task.Id) + 1;

            var task = new TaskModel
            {
                Id = nextId,
                Title = request.Title.Trim(),
                Description = request.Description.Trim(),
                IsCompleted = false
            };

            tasks.Add(task);
            await SaveTasksAsync(tasks);

            return task;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<TaskModel?> UpdateAsync(int id, UpdateTaskRequest request)
    {
        await _lock.WaitAsync();

        try
        {
            var tasks = await ReadTasksAsync();
            var task = tasks.FirstOrDefault(item => item.Id == id);

            if (task is null)
            {
                return null;
            }

            task.Title = request.Title.Trim();
            task.Description = request.Description.Trim();
            task.IsCompleted = request.IsCompleted;

            await SaveTasksAsync(tasks);

            return task;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await _lock.WaitAsync();

        try
        {
            var tasks = await ReadTasksAsync();
            var task = tasks.FirstOrDefault(item => item.Id == id);

            if (task is null)
            {
                return false;
            }

            tasks.Remove(task);
            await SaveTasksAsync(tasks);

            return true;
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<List<TaskModel>> ReadTasksAsync()
    {
        EnsureStorageCreated();

        await using var stream = File.OpenRead(_filePath);
        if (stream.Length == 0)
        {
            return new List<TaskModel>();
        }

        return await JsonSerializer.DeserializeAsync<List<TaskModel>>(stream, _jsonOptions) ?? new List<TaskModel>();
    }

    private async Task SaveTasksAsync(List<TaskModel> tasks)
    {
        EnsureStorageCreated();

        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, tasks, _jsonOptions);
    }

    private void EnsureStorageCreated()
    {
        var directoryPath = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "[]");
        }
    }
}
