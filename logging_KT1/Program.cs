using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace TaskManagerApp
{

    public class Task
    {
        public string Title { get; set; }

        public Task(string title)
        {
            Title = title;
        }
    }

  
    public class TaskManager
    {
        private List<Task> tasks = new List<Task>();

        // ADD
        public void AddTask(string title)
        {
            Trace.WriteLine("[TRACE] Начало операции AddTask.");

            if (string.IsNullOrWhiteSpace(title))
            {
                Trace.TraceWarning("Пользователь ввёл пустое название. Операция add не выполнена.");
                Trace.WriteLine("[TRACE] Конец операции AddTask.");
                return;
            }

            Task newTask = new Task(title);
            tasks.Add(newTask);
            Trace.TraceInformation($"Задача \"{title}\" успешно добавлена. Всего задач: {tasks.Count}");
            Trace.WriteLine("[TRACE] Конец операции AddTask.");
        }

        // REMOVE
        public void RemoveTask(string title)
        {
            Trace.WriteLine("[TRACE] Начало операции RemoveTask.");

            Task taskToRemove = tasks.Find(t => t.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

            if (taskToRemove == null)
            {
                Trace.TraceError($"Задача \"{title}\" не найдена для удаления.");
                Trace.WriteLine("[TRACE] Конец операции RemoveTask.");
                return;
            }

            tasks.Remove(taskToRemove);
            Trace.TraceInformation($"Задача \"{title}\" успешно удалена. Осталось задач: {tasks.Count}");
            Trace.WriteLine("[TRACE] Конец операции RemoveTask.");
        }

        // Список задач, вывод
        public void ListTasks()
        {
            Trace.WriteLine("[TRACE] Начало операции ListTasks.");

            if (tasks.Count == 0)
            {
                Trace.TraceInformation("Список задач пуст.");
            }
            else
            {
                Console.WriteLine("Список задач:");
                for (int i = 0; i < tasks.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {tasks[i].Title}");
                }
                Trace.TraceInformation($"Выведено {tasks.Count} задач(и).");
            }

            Trace.WriteLine("[TRACE] Конец операции ListTasks.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // тут файл и логирование в консоли
            Trace.Listeners.Add(new ConsoleTraceListener());
            Trace.Listeners.Add(new TextWriterTraceListener("taskmanager.log"));
            Trace.AutoFlush = true;

            Trace.TraceInformation("Приложение TaskManager запущено.");

            TaskManager manager = new TaskManager();

            while (true)
            {
                Console.WriteLine("\nВведите команду (add, remove, list, exit):");
                string command = Console.ReadLine()?.Trim().ToLower();

                switch (command)
                {
                    case "add":
                        Console.Write("Введите название задачи: ");
                        string addTitle = Console.ReadLine();
                        manager.AddTask(addTitle);
                        break;

                    case "remove":
                        Console.Write("Введите название задачи для удаления: ");
                        string removeTitle = Console.ReadLine();
                        manager.RemoveTask(removeTitle);
                        break;

                    case "list":
                        manager.ListTasks();
                        break;

                    case "exit":
                        Trace.TraceInformation("Приложение TaskManager завершает работу.");
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда. Доступные команды: add, remove, list, exit.");
                        break;
                }
            }
        }
    }
}
