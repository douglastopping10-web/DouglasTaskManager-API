using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;


namespace TaskManagerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskCardController : Controller
    {
        private static readonly List<TaskCard> taskCards = new();
        [HttpGet]
        public IActionResult GetTasks([FromQuery] Dictionary<int, int>? clientVersions)
        {
            clientVersions ??= new Dictionary<int, int>();

            var tasksToSend = taskCards
                .Where(t => !clientVersions.ContainsKey(t.Id) || clientVersions[t.Id] < t.Version)
                .ToList();

            return Ok(tasksToSend);
        }
        [HttpPost]
        public  IActionResult PostTask(TaskCard newTask)
        {

            newTask.Id = taskCards.Count == 0 ? 0 : taskCards.Max(t => t.Id) + 1;
            newTask.Version = 1; // first version
            taskCards.Add(newTask);
            return Ok(new { Id = newTask.Id, Version = newTask.Version });
        }
        [HttpPatch("{id}")]
        public IActionResult PatchTask(int id, [FromBody] JsonElement changes)
        {
            var task = taskCards.FirstOrDefault(t => t.Id == id);
            if (task == null) return NotFound();

            if (changes.ValueKind == JsonValueKind.Object)
            {
                if (changes.TryGetProperty("title", out var newTitle))
                    task.Title = newTitle.GetString() ?? task.Title;

                if (changes.TryGetProperty("description", out var newDesc))
                    task.Description = newDesc.GetString() ?? task.Description;

                task.Version++;
                return Ok(task);
            }

            return BadRequest("Request body must be a JSON object.");

        }
    }
}
