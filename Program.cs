using System;
using System.Collections.Generic;

var tasks = new List<string>();
var completedTasks = new HashSet<int>();

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine();
    Console.WriteLine("=== Study Planner ===");
    Console.WriteLine("1. Add a task");
    Console.WriteLine("2. Show tasks");
    Console.WriteLine("3. Mark task as completed");
    Console.WriteLine("4. Delete a task");
    Console.WriteLine("5. Exit");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            AddTask(tasks);
            break;

        case "2":
            ShowTasks(tasks, completedTasks);
            break;

        case "3":
            CompleteTask(tasks, completedTasks);
            break;

        case "4":
            DeleteTask(tasks, completedTasks);
            break;

        case "5":
            isRunning = false;
            Console.WriteLine("See you next time!");
            break;

        default:
            Console.WriteLine("Please choose a number between 1 and 5.");
            break;
    }
}

static void AddTask(List<string> tasks)
{
    Console.Write("Enter the task: ");
    string description = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(description))
    {
        Console.WriteLine("The task cannot be empty.");
        return;
    }

    tasks.Add(description.Trim());
    Console.WriteLine("Task added.");
}

static void ShowTasks(List<string> tasks, HashSet<int> completedTasks)
{
    Console.WriteLine();
    Console.WriteLine("--- Your tasks ---");

    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks yet. Add one to get started.");
        return;
    }

    for (int i = 0; i < tasks.Count; i++)
    {
        string status = completedTasks.Contains(i) ? "[x]" : "[ ]";
        Console.WriteLine($"{i + 1}. {status} {tasks[i]}");
    }
}

static void CompleteTask(List<string> tasks, HashSet<int> completedTasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("There are no tasks to complete.");
        return;
    }

    ShowTasks(tasks, completedTasks);
    Console.Write("Enter the task number: ");

    if (!int.TryParse(Console.ReadLine(), out int taskNumber) ||
        taskNumber < 1 || taskNumber > tasks.Count)
    {
        Console.WriteLine("That is not a valid task number.");
        return;
    }

    completedTasks.Add(taskNumber - 1);
    Console.WriteLine("Task marked as completed.");
}

static void DeleteTask(List<string> tasks, HashSet<int> completedTasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("There are no tasks to delete.");
        return;
    }

    ShowTasks(tasks, completedTasks);
    Console.Write("Enter the task number to delete: ");

    if (!int.TryParse(Console.ReadLine(), out int taskNumber) ||
        taskNumber < 1 || taskNumber > tasks.Count)
    {
        Console.WriteLine("That is not a valid task number.");
        return;
    }

    int index = taskNumber - 1;
    tasks.RemoveAt(index);

    // Shift completion indexes after removing an item.
    var updatedCompletedTasks = new HashSet<int>();
    foreach (int completedIndex in completedTasks)
    {
        if (completedIndex < index)
        {
            updatedCompletedTasks.Add(completedIndex);
        }
        else if (completedIndex > index)
        {
            updatedCompletedTasks.Add(completedIndex - 1);
        }
    }

    completedTasks.Clear();
    foreach (int completedIndex in updatedCompletedTasks)
    {
        completedTasks.Add(completedIndex);
    }

    Console.WriteLine("Task deleted.");
}
