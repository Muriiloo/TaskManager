using TaskManager.Communication.Requests;

namespace TaskManager.Application.UseCase.Task.Update
{
    public class UpdateTaskUseCase
    {
        public void Execute(Guid id, RequestTaskJson request)
        {
            var taskUpdate = new
            {
                Name = request.Name,
                Description = request.Description,
                Priority = request.Priority,
                DueDate = request.DueDate,
                Status = request.Status
            }; 
        }
    }
}
