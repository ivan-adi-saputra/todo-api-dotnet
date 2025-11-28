using TodoApi.DTOs;

namespace TodoApi.Services
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoDto>> GetAllAsync();
        Task<TodoDto?> GetByIdAsync(int id);
        Task<TodoDto> CreateAsync(CreateTodoDto createDto);
        Task<TodoDto?> UpdateAsync(int id, CreateTodoDto updateDto);
        Task<bool> DeleteAsync(int id);
    }
}