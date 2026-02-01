using System;
using Microsoft.AspNetCore.Mvc;
using HolaProyecto.Interface;
using HolaProyecto.Models;

namespace HolaProyecto.Controllers
{
    [ApiController]
    [Route("api/tareas")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskServices _taskServices;

        public TasksController(ITaskServices taskServices)
        {
            _taskServices = taskServices;
        }

        [HttpPatch("{id}/completar")]
        public IActionResult MarkCompleted(int id)
        {
            try
            {
                _taskServices.MarkTaskCompleted(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno al marcar la tarea como completada.");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _taskServices.DeleteTask(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno al eliminar la tarea.");
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] TaskModel task)
        {
            if (task == null)
                return BadRequest("El cuerpo de la solicitud no puede estar vacío.");

            if (id != task.ID && task.ID != 0)
                return BadRequest("El id en la ruta y en el cuerpo deben coincidir.");

            try
            {
                // Ensure the task has the correct id
                task.ID = id;
                _taskServices.UpdateTask(task);
                return NoContent();
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno al actualizar la tarea.");
            }
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var tasks = _taskServices.GetAllTasks();
                return Ok(tasks);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno al obtener las tareas.");
            }
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                var task = _taskServices.GetTask(id);
                if (task == null) return NotFound();
                return Ok(task);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno al obtener la tarea.");
            }
        }

        [HttpPost]
        public IActionResult AddTask([FromBody] TaskModel task)
        {
            if (task == null)
                return BadRequest("El cuerpo de la solicitud no puede estar vacío.");

            try
            {
                _taskServices.AddTask(task);
                // Devuelve 201 con la ubicación de la nueva tarea
                return Created($"/api/tareas/{task.ID}", task);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno al crear la tarea.");
            }
        }
    }
}
