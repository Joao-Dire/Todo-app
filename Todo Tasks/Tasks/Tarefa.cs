using System.Collections.Generic;
using System.Threading.Tasks;

namespace Todo_Tasks.Todo_Tasks
{
    internal class Tarefa
    {
        private string taskname;
        private bool isCompleted;

        List<string> tasks;

        public Tarefa(string taskname, bool isCompleted, List<string> tasks)
        {
            this.taskname = taskname;
            this.isCompleted = isCompleted;
            this.tasks = tasks;
        }

        public Tarefa()
        {
            tasks = new List<string>();
        }

        public List<string> ListTasks()
        {
            return tasks;
        }

        public void AddTask(string taskname)
        {
                tasks.Add(taskname);
        }

        public void RemoveTask(string taskname)
        {
            tasks.Remove(taskname);
        }

        public void isDone(bool isCompleted, string taskname)
        {
            RemoveTask(taskname);
        }
    }
}
