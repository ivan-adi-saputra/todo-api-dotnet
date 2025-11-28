namespace TodoApi.DTOs
{
    public class TodoDto
    {
        public int Id {get; set;}
        public string Title {get; set;} = string.Empty;
        public bool IsComplete {get; set;}
        public DateTime CreatedAat {get; set;}
    }
}