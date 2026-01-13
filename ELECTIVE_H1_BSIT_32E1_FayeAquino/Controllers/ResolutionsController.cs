using Microsoft.AspNetCore.Mvc;
using ELECTIVE_H1_BSIT_32E1_FayeAquino.Models;

namespace ELECTIVE_H1_BSIT_32E1_FayeAquino.Controllers
{
    [ApiController]
    [Route("api/resolutions")]
    public class ResolutionsController : ControllerBase
    {
        private static List<Resolution> _resolutions = new()
        {
            new Resolution { Id = 1, Title = "Jogging 30 minutes daily", IsDone = false, CreatedAt = DateTime.UtcNow },
            new Resolution { Id = 2, Title = "Daily makeup 1 hour", IsDone = false, CreatedAt = DateTime.UtcNow },
            new Resolution { Id = 3, Title = "Early wake up everyday", IsDone = false, CreatedAt = DateTime.UtcNow }
        };
        private static int _nextId = 4;

        [HttpGet]
        public IActionResult GetAll([FromQuery] string? isDone = null, [FromQuery] string? title = null)
        {
            bool? isDoneValue = null;
            if (!string.IsNullOrEmpty(isDone))
            {
                if (bool.TryParse(isDone, out var parsed))
                {
                    isDoneValue = parsed;
                }
                else
                {
                    return BadRequest(new ErrorResponse
                    {
                        Error = "BadRequest",
                        Message = "Invalid isDone parameter.",
                        Details = new List<string> { "isDone must be 'true' or 'false'" }
                    });
                }
            }

            var filtered = _resolutions.AsEnumerable();

            if (isDoneValue.HasValue)
            {
                filtered = filtered.Where(r => r.IsDone == isDoneValue.Value);
            }

            if (!string.IsNullOrWhiteSpace(title))
            {
                filtered = filtered.Where(r => r.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
            }

            return Ok(new { items = filtered.ToList() });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = "Invalid id.",
                    Details = new List<string> { "id must be greater than 0" }
                });
            }
            var resolution = _resolutions.FirstOrDefault(r => r.Id == id);
            if (resolution == null)
            {
                return NotFound(new ErrorResponse
                {
                    Error = "NotFound",
                    Message = "Resolution not found.",
                    Details = new List<string> { $"No resolution with id {id}" }
                });
            }
            return Ok(resolution);
        }
    
        [HttpPost]
        public IActionResult Create([FromBody] CreateResolutionRequest? request)
        {
            if (request == null)
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = "Request body is required.",
                    Details = new List<string> { "Request body cannot be null" }
                });
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = "Validation failed.",
                    Details = new List<string> { "title is required" }
                });
            }

            var resolution = new Resolution
            {
                Id = _nextId++,
                Title = request.Title,
                IsDone = false,
                CreatedAt = DateTime.UtcNow
            };

            _resolutions.Add(resolution);

            return CreatedAtAction(nameof(GetById), new { id = resolution.Id }, resolution);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateResolutionRequest? request)
        {
            if (id <= 0)
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = "Invalid id.",
                    Details = new List<string> { "route id must be greater than 0" }
                });
            }

            if (request == null)
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = "Request body is required.",
                    Details = new List<string> { "Request body cannot be null" }
                });
            }

            if (request.Id == 0)
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = "Body id is missing.",
                    Details = new List<string> { "body id is required" }
                });
            }

            if (id != request.Id)
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = "Route id does not match body id.",
                    Details = new List<string> { $"route id: {id}", $"body id: {request.Id}" }
                });
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = "Validation failed.",
                    Details = new List<string> { "title is required" }
                });
            }

            var resolution = _resolutions.FirstOrDefault(r => r.Id == id);
            if (resolution == null)
            {
                return NotFound(new ErrorResponse
                {
                    Error = "NotFound",
                    Message = "Resolution not found.",
                    Details = new List<string> { $"No resolution with id {id}" }
                });
            }

            resolution.Title = request.Title;
            resolution.IsDone = request.IsDone;
            resolution.UpdatedAt = DateTime.UtcNow;
                
            return Ok(resolution);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ErrorResponse
                {
                    Error = "BadRequest",
                    Message = "Invalid id.",
                    Details = new List<string> { "id must be greater than 0" }
                });
            }

            var resolution = _resolutions.FirstOrDefault(r => r.Id == id);
            if (resolution == null)
            {
                return NotFound(new ErrorResponse
                {
                    Error = "NotFound",
                    Message = "Resolution not found.",
                    Details = new List<string> { $"No resolution with id {id}" }
                });
            }

            _resolutions.Remove(resolution);

            return NoContent();
        }
    }
}