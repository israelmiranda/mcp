using TodoListServer.Models;

namespace TodoListServer.Repositories;

public interface ITodoRepository
{
    Task<TodoItem> AddAsync(TodoItem todoItem);
    Task<IEnumerable<TodoItem>> ListAsync();
    Task<TodoItem> UpdateAsync(TodoItem todoItem);
    Task<TodoItem> DeleteAsync(int id);
}
