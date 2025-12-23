using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyWebApi.Models;

namespace MyWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        // Create
        // Read
        // Update
        // Delete

        // private static readonly List<TodoItem> todoItems = new List<TodoItem>();
        private static readonly List<TodoItem> _todoItems = [];

        // GET -> /api/tasks
        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> Get()
        {
            return Ok(_todoItems);
        }

        //GET api/tasks/1
        [HttpGet("{id}")]
        public ActionResult<TodoItem> Get(int id)
        {
            var todoItem = _todoItems.FirstOrDefault(x => x.Id == id);
            if(todoItem == null)
            {
                return NotFound();
            }
            return Ok(todoItem);
        }
    }
}