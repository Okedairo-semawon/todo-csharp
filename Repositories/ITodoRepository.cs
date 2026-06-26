using TodoApi.Models;

namespace TodoApi.Repositories;

public interface ITodoRepository 
{
    Task<IEnumerable<TodoItem>> GetAllTodosAsync();
    Task<TodoItem?> GetTodoByIdAsync(int id);
    Task<TodoItem> CreateAsync(TodoItem item);
    Task<TodoItem?> UpdateAsync(int id, TodoItem item);
    Task<bool> DeleteAsync(int id);
}