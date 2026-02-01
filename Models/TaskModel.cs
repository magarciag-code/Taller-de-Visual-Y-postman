namespace HolaProyecto.Models
{
    public enum TodoStatus
    {
        Pending = 0,
        Completed = 1
    }

    public class TaskModel
    {
        public int ID { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public TodoStatus Status { get; set; } = TodoStatus.Pending;

    }
}
