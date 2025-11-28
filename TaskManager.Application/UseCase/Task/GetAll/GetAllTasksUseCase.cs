using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Communication.Responses;

namespace TaskManager.Application.UseCase.Task.GetAll
{
    public class GetAllTasksUseCase
    {
        public ResponseAllTaskJson Execute()
        {
            return new ResponseAllTaskJson
            {
                Tasks = new List<ResponseTaskJson>
                {
                    new ResponseTaskJson
                    {
                        Id = Guid.NewGuid(),
                        Name = "Task 1",
                        Description = "Description for Task 1",
                        Priority = Communication.Enums.PriorityType.Medium,
                        DueDate = DateTime.Now,
                        Status = Communication.Enums.StatusType.InProgress
                    }
                }
            };
        }
    }
}
