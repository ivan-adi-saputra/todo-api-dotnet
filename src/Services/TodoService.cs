using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Services
{
    public class TodoService : ITodoService
    {
        private readonly AppDbContext _context;

        public TodoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TodoDto>> GetAllAsync()
        {
            return await _context.Todo
                .Select(t => new TodoDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    IsComplete = t.IsComplete,
                    CreatedAat = t.CreatedAt
                })
                .ToListAsync();
        }
        
        public async Task<TodoDto?> GetByIdAsync(int id)
        {
            var todo = await _context.Todo.FindAsync(id);
            if (todo == null) return null;

            return new TodoDto
            {
                Id = todo.Id,
                Title = todo.Title,
                IsComplete = todo.IsComplete,
                CreatedAat = todo.CreatedAt
            };
        }

        public async Task<TodoDto> CreateAsync(CreateTodoDto createDto)
        {
            var todo = new Todo
            {
                Title = createDto.Title,
                IsComplete = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Todo.Add(todo);
            await _context.SaveChangesAsync();

            return new TodoDto
            {
                Id = todo.Id,
                Title = todo.Title,
                IsComplete = todo.IsComplete,
                CreatedAat = todo.CreatedAt
            };
        }

        public async Task<TodoDto?> UpdateAsync(int id, CreateTodoDto updateDto)
        {
            var todo = await _context.Todo.FindAsync(id);
            if (todo == null) return null;

            todo.Title = updateDto.Title;

            await _context.SaveChangesAsync();

            return new TodoDto
            {
                Id = todo.Id,
                Title = todo.Title,
                IsComplete = todo.IsComplete,
                CreatedAat = todo.CreatedAt
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var todo = await _context.Todo.FindAsync(id);
            if (todo == null) return false;

            _context.Todo.Remove(todo);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}