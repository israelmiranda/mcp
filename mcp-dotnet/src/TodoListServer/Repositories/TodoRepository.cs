using Microsoft.EntityFrameworkCore;

using TodoListServer.Data;
using TodoListServer.Models;

namespace TodoListServer.Repositories;

public class TodoRepository(TodoDbContext db) : ITodoRepository
{
    public async Task<TodoItem> AddAsync(TodoItem todoItem)
    {
        await db.TodoItems.AddAsync(todoItem).ConfigureAwait(false);
        await db.SaveChangesAsync().ConfigureAwait(false);

        return todoItem;
    }

    public async Task<IEnumerable<TodoItem>> ListAsync()
    {
        var items = await db.TodoItems.ToListAsync().ConfigureAwait(false);

        return items;
    }

    public async Task<TodoItem> UpdateAsync(TodoItem todoItem)
    {
        var record = await db.TodoItems.SingleOrDefaultAsync(ti => ti.Id == todoItem.Id).ConfigureAwait(false);
        if (record is null) return default!;

        todoItem.Text ??= record.Text;

        record.Text = todoItem.Text;
        record.IsCompleted = todoItem.IsCompleted;

        await db.TodoItems
            .Where(ti => ti.Id == todoItem.Id)
            .ExecuteUpdateAsync(ti =>
                ti.SetProperty(p => p.Text, todoItem.Text).SetProperty(p => p.IsCompleted, todoItem.IsCompleted)
            )
            .ConfigureAwait(false);
        await db.SaveChangesAsync().ConfigureAwait(false);

        return record;
    }

    public async Task<TodoItem> DeleteAsync(int id)
    {
        var record = await db.TodoItems.SingleOrDefaultAsync(ti => ti.Id == id).ConfigureAwait(false);
        if (record is null) return default!;

        await db.TodoItems.Where(ti => ti.Id == id).ExecuteDeleteAsync().ConfigureAwait(false);
        await db.SaveChangesAsync().ConfigureAwait(false);

        return record;
    }
}
