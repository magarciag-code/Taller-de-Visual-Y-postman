using System;
using System.Collections.Generic;
using System.Linq;
using HolaProyecto.Interface;
using HolaProyecto.Models;

namespace HolaProyecto.Services
{
    public class TaskServices : ITaskServices
    {
        // In-memory storage for demo/testing purposes
        private static readonly List<TaskModel> _tasks = new();
        private static int _nextId = 1;
        private static readonly object _lock = new();

        public void AddTask(TaskModel task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));
            if (string.IsNullOrWhiteSpace(task.Title)) throw new ArgumentException("El título es obligatorio.", nameof(task.Title));

            lock (_lock)
            {
                task.ID = _nextId++;
                // If Status not provided, default is Pending from model
                _tasks.Add(task);
            }
        }

        public void DeleteTask(int id)
        {
            lock (_lock)
            {
                var existing = _tasks.FirstOrDefault(t => t.ID == id);
                if (existing == null) throw new KeyNotFoundException($"Tarea con id {id} no encontrada.");
                _tasks.Remove(existing);
            }
        }

        public void MarkTaskCompleted(int id)
        {
            lock (_lock)
            {
                var existing = _tasks.FirstOrDefault(t => t.ID == id);
                if (existing == null) throw new KeyNotFoundException($"Tarea con id {id} no encontrada.");
                existing.Status = TodoStatus.Completed;
            }
        }

        public IEnumerable<TaskModel> GetAllTasks()
        {
            // Return a copy to avoid exposing internal list
            lock (_lock)
            {
                return _tasks.ToList();
            }
        }

        public TaskModel GetTask(int id)
        {
            lock (_lock)
            {
                return _tasks.FirstOrDefault(t => t.ID == id);
            }
        }

        public void UpdateTask(TaskModel task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));
            if (task.ID <= 0) throw new ArgumentException("ID de tarea inválido.", nameof(task.ID));
            if (string.IsNullOrWhiteSpace(task.Title)) throw new ArgumentException("El título es obligatorio.", nameof(task.Title));

            lock (_lock)
            {
                var existing = _tasks.FirstOrDefault(t => t.ID == task.ID);
                if (existing == null) throw new KeyNotFoundException($"Tarea con id {task.ID} no encontrada.");

                // Only update title and description as requested
                existing.Title = task.Title;
                existing.Description = task.Description;
            }
        }
    }
}
