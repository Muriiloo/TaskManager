namespace TaskManager.Application.UseCase.Task.Delete
{
    public class DeleteTaskUseCase
    {
        public void Execute(Guid id)
        {

            // 1. Buscaria a tarefa pelo id
            // 2. Validaria se existe
            // 3. Removeria do banco
            if (id == Guid.Empty)
            {
                throw new ArgumentException("ID inválido", nameof(id));
            }
        }
    }
}
