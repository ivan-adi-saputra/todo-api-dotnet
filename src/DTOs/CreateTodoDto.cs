using System.ComponentModel.DataAnnotations;

namespace TodoApi.DTOs
{
    public class CreateTodoDto
    {
        [Required(ErrorMessage = "Judul tugas harus diisi.")]
        [MaxLength(100, ErrorMessage = "Judul tidak boleh lebih dari 100 karakter.")]
        public string Title {get; set;} = string.Empty;
    }
}