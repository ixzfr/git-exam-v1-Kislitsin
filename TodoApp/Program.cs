public class Program
{
    private List<Task> taskList = new List<Task>();
    private int taskId = 1;
    public static void Main(string[] args)
    {

    }
    public void AddTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Название задачи не может быть пустым.");
            return;
        }
        taskList.Add(new Task(taskId++, title, Priority.Medium));
    }
    public void MarkDone(int id)
    {
        Task? task = taskList.Find(t => t.Id == id);

        if (task == null)
        {
            throw new ArgumentException($"Задача с ID {id} не найдена.");
        }

        task.Done = true;

        Console.WriteLine($"Задача {id} отмечена как выполненная.");
    }

}

public class Task
{
    public Task(int id, string title, Priority priority)
    {
        Id = id;
        Title = title;
        Done = false;
        Priority = priority;
    }

    public int Id { get; set; }
    public string Title { get; set; }
    public bool Done { get; set; }
    public Priority Priority { get; set; }
}
public enum Priority
{
    High,
    Medium,
    Low
}