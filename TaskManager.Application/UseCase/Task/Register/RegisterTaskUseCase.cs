using TaskManager.Communication.Enums;
using TaskManager.Communication.Requests;
using TaskManager.Communication.Responses;

namespace TaskManager.Application.UseCase.Task.Register
{
    public class RegisterTaskUseCase
    {
        public ResponseRegisterTaskJson Execute(RequestTaskJson request)
        {
            if(request.Name.Length > 100 || request.Name.Length == 0)
            {
                throw new ArgumentException("Tarefa não pode ser maior que 100 e nem vazia!");
            }

            if(request.DueDate < DateTime.Now)
            {
                throw new ArgumentException("Data inválida!");
            }

            if(request.Status != StatusType.Pending && request.Status != StatusType.InProgress && request.Status != StatusType.Completed)
            {
                throw new ArgumentException("Status inválido!");
            }

            var response = new ResponseRegisterTaskJson
            {
                Id = Guid.NewGuid(),
            };

            return response;
        }
    }
}
