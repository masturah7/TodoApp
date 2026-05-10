using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Data;
using TodoApp.Entity;
using TodoApp.Entity.DTO;
using TodoApp.Response;

namespace TodoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        [HttpPost]
        public IActionResult CreateTodo(CreateTodoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ErrorResponse
                {
                    StatusCode = 400,
                    Message = "Validation failed",
                    Errors = ModelState
                        .Where(x => x.Value.Errors.Count > 0)
                        .ToDictionary(
                            x => x.Key,
                            x => x.Value.Errors
                                .Select(e => e.ErrorMessage)
                                .ToArray()
                                        )
                             });
            }
            if (dto.DueDate.HasValue && dto.DueDate.Value < DateTime.UtcNow)
            {
                return BadRequest(new ErrorResponse
                {
                    StatusCode = 400,
                    Message = "Due date cannot be in the past"
                });
            }

            var todo = new TodoItem
            {
                Id = TodoStore.Todos.Count + 1,
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                Priority = dto.Priority,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            };

            TodoStore.Todos.Add(todo);

            var response = new TodoResponseDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted,
                CreatedAt = todo.CreatedAt,
                DueDate = todo.DueDate,
                Priority = todo.Priority
            };
            return CreatedAtAction(nameof(GetTodoById),
                new { id = todo.Id },
                response);
        }



        [HttpGet]

        public IActionResult GetTodos()
        {
            var response = TodoStore.Todos.Select(todo => new TodoResponseDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted,
                CreatedAt = todo.CreatedAt,
                DueDate = todo.DueDate,
                Priority = todo.Priority
            }).ToList();

            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult GetTodoById(int id)
        {
            var todo = TodoStore.Todos.FirstOrDefault(x => x.Id == id);

            if (todo == null)
            {
                return NotFound(new ErrorResponse
                {
                    StatusCode = 404,
                    Message = "Todo not found"
                });
            }

            var response = new TodoResponseDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted,
                CreatedAt = todo.CreatedAt,
                DueDate = todo.DueDate,
                Priority = todo.Priority
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTodo(int id, UpdateTodoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ErrorResponse
                {
                    StatusCode = 400,
                    Message = "Validation failed",
                    Errors = ModelState
                        .Where(x => x.Value.Errors.Count > 0)
                        .ToDictionary(
                            x => x.Key,
                            x => x.Value.Errors
                                .Select(e => e.ErrorMessage)
                                .ToArray()
                        )
                });
            }

            var todo = TodoStore.Todos.FirstOrDefault(x => x.Id == id);

            if (todo == null)
            {
                return NotFound(new ErrorResponse
                {
                    StatusCode = 404,
                    Message = "Todo not found"
                });
            }

            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return BadRequest(new ErrorResponse
                {
                    StatusCode = 400,
                    Message = "Title cannot be empty or whitespace"
                });
            }

            if (dto.DueDate.HasValue && dto.DueDate.Value < DateTime.UtcNow)
            {
                return BadRequest(new ErrorResponse
                {
                    StatusCode = 400,
                    Message = "Due date cannot be in the past"
                });
            }

            todo.Title = dto.Title;
            todo.Description = dto.Description;
            todo.IsCompleted = dto.IsCompleted;
            todo.DueDate = dto.DueDate;
            todo.Priority = dto.Priority;

            var response = new TodoResponseDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                IsCompleted = todo.IsCompleted,
                CreatedAt = todo.CreatedAt,
                DueDate = todo.DueDate,
                Priority = todo.Priority
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTodo(int id)
        {
            var todo = TodoStore.Todos.FirstOrDefault(x => x.Id == id);

            if (todo == null)
            {
                return NotFound(new ErrorResponse
                {
                    StatusCode = 404,
                    Message = "Todo not found"
                });
            }

            TodoStore.Todos.Remove(todo);
            return NoContent();
        }


    }
}
