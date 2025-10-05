namespace TaskManagerApi
{
    public class TaskCard
    {
        public  int Id { get; set; }
        public required string Title { get; set; } = string.Empty;
        public required string Description { get; set; } = string.Empty;
        public int Version { get; set; } = 0;
    }
}
