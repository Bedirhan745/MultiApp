using SQLite;
using Odev3.Models;
using System.IO;

namespace Odev3.Services;

public class TaskDatabaseService
{
    private SQLiteAsyncConnection? _database;

    private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        if (_database != null)
            return _database;

        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "tasks.db3");
        _database = new SQLiteAsyncConnection(databasePath);
        await _database.CreateTableAsync<TaskItem>();
        return _database;
    }

    public async Task<List<TaskItem>> GetTasksAsync()
    {
        var db = await GetDatabaseAsync();
        return await db.Table<TaskItem>()
            .OrderByDescending(t => t.Tarih)
            .ThenByDescending(t => t.Saat)
            .ToListAsync();
    }

    public async Task<TaskItem?> GetTaskAsync(int id)
    {
        var db = await GetDatabaseAsync();
        return await db.Table<TaskItem>()
            .Where(t => t.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveTaskAsync(TaskItem task)
    {
        var db = await GetDatabaseAsync();
        if (task.Id != 0)
        {
            return await db.UpdateAsync(task);
        }
        else
        {
            return await db.InsertAsync(task);
        }
    }

    public async Task<int> DeleteTaskAsync(TaskItem task)
    {
        var db = await GetDatabaseAsync();
        return await db.DeleteAsync(task);
    }

    public async Task<int> ToggleTaskCompletionAsync(TaskItem task)
    {
        task.Tamamlandi = !task.Tamamlandi;
        return await SaveTaskAsync(task);
    }
}

