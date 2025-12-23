using Todo_Tasks.Todo_Tasks;

namespace Todo_Tasks
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Bem vindo ao gerenciador de tarefas!");
            Tarefa tarefaService = new Tarefa();

            List<string> listaTarefas = tarefaService.ListTasks();

            while (true)
            {
                string userTask = LerTarefaValida();

                tarefaService.AddTask(userTask);

                List<string> listarTarefas = tarefaService.ListTasks();

                foreach (string item in listarTarefas)
                {
                    Console.WriteLine(item);
                }

                Console.WriteLine("Pressione enter para sair....");
                string condicao = Console.ReadLine();

                if (condicao == "")
                {
                    break;
                }
            }
        }

        private static string LerTarefaValida()
        {
            string tarefa;

            do
            {
                Console.WriteLine("Adicione sua tarefa: ");
                tarefa = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(tarefa));

            return tarefa;
        }

    }
}
