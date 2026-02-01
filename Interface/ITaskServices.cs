using HolaProyecto.Models;

namespace HolaProyecto.Interface
{
    public interface ITaskServices
    {
        void AddTask(TaskModel task);
        IEnumerable<TaskModel> GetAllTasks();
        TaskModel GetTask(int id);
        void UpdateTask(TaskModel task);
        void DeleteTask(int id);
        void MarkTaskCompleted(int id);
    }
}
