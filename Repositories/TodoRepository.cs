using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly AppDbContext _context;

    public TodoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TodoItem>> GetAllTodosAsync()
    => await _context.Todos
        .OrderByDescending(t => t.CreatedAt)
        .ToListAsync();

    public async Task<TodoItem?> GetTodoByIdAsync(int id)
    => await _context.Todos.FindAsync(id);
    public async Task<TodoItem> CreateAsync(TodoItem item)
    {
        _context.Todos.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<TodoItem?> UpdateAsync(int id, TodoItem updated)
    {
        var existing = await _context.Todos.FindAsync(id);
        if (existing is null) return null;

        existing.Title = updated.Title;
        existing.Description = updated.Description;
        existing.IsCompleted = updated.IsCompleted;
        existing.CompletedAt = updated.IsCompleted ? DateTime.UtcNow : null;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _context.Todos.FindAsync(id);
        if (item is null) return false;

        _context.Todos.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }
}

