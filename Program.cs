// See https://aka.ms/new-console-template for more information
using System;

namespace TaskMaster
{

    struct TaskPriority
    {
        public int PriorityLevel;
    }


    class UserTask
    {
        public string TaskName;
        public TaskPriority Priority;
    }

    class Rank
    {
        static void Main(string[] args)
        {

            TaskPriority taskPriority;
            taskPriority.PriorityLevel = 15;

            UserTask userTask = new UserTask();
            userTask.TaskName = "Task Project-Saladaga";
            userTask.Priority = taskPriority;

            Console.WriteLine("Task Name: " + userTask.TaskName);
            Console.WriteLine("Priority Level: " + userTask.Priority.PriorityLevel);
            Console.WriteLine("\nPress 1 to exit...");
            Console.ReadKey();
        }
    }
}
