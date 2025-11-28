using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.UseCase.Task.Delete;
using TaskManager.Application.UseCase.Task.GetAll;
using TaskManager.Application.UseCase.Task.GetTaskById;
using TaskManager.Application.UseCase.Task.Register;
using TaskManager.Application.UseCase.Task.Update;
using TaskManager.Communication.Requests;
using TaskManager.Communication.Responses;


namespace TaskManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult CreateTask([FromBody] RequestTaskJson request)
        {
            var useCase = new RegisterTaskUseCase();
            var response = useCase.Execute(request);

            if(response == null)
            {
                return BadRequest();
            }
            return Created(string.Empty ,response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<ResponseAllTaskJson>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetAll()
        {
            var useCase = new GetAllTasksUseCase();
            var response = useCase.Execute();

            if (response.Tasks.Any())
            {
                return Ok(response);
            }
            return NotFound();
        }

        [HttpGet]
        [Route("${id}")]
        [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetTaskById([FromRoute] Guid id)
        {
            var useCase = new GetTaskByIdUseCase();
            var response = useCase.Execute(id);
            if(response == null)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpPut]
        [Route("${id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateTask([FromRoute] Guid id, [FromBody] RequestTaskJson request)
        {
            if(id == Guid.Empty)
            {
                return NotFound();
            }

            var useCase = new UpdateTaskUseCase();
            useCase.Execute(id, request);
            return NoContent();
        }

        [HttpDelete]
        [Route("${id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteTask([FromRoute] Guid id)
        {
            if(id == Guid.Empty)
            {
                return NotFound();
            }

            var useCase = new DeleteTaskUseCase();
            useCase.Execute(id);

            return NoContent();
        }


    }
}
