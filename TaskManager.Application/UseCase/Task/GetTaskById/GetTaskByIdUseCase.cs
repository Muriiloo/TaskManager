using TaskManager.Communication.Responses;

namespace TaskManager.Application.UseCase.Task.GetTaskById
{
    public class GetTaskByIdUseCase
    {
        public ResponseTaskJson Execute(Guid id)
        {
            return new ResponseTaskJson
            {
                Id = id,
                Name = "Fazer tarefa",
                Description = "Descrição da tarefa",
                Priority = TaskManager.Communication.Enums.PriorityType.High,
                DueDate = DateTime.Now
            };
        }
    }
}
