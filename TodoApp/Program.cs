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

        taskList.Add(new Task(taskId++, title));
    }
}

public class Task
{
    public Task(int id, string title)
    {
        Id = id;
        Title = title;
        Done = false;
    }

    public int Id { get; set; }
    public string Title { get; set; }
    public bool Done { get; set; }
}
