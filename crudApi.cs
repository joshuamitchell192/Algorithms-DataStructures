

public class Item
{
    public Guid Id { get; set; }

    public string Task { get; set; }
    public string Status { get; set; }

    public Item(string task, string status)
    {
        Id = new Guid();
        Task = task;
        Status = status;
    }
}

public class ItemDto
{
    public string Id { get; set; }
    public string Task { get; set; }
    public string Status { get; set; }

    public ItemDto(string id, string task, string status)
    {
        Id = id;
        Task = task;
        Status = status;
    }

    public ItemDto(Item item)
    {
        Id = item.Id.ToString();
        Task = item.Task;
        Status = item.Status;
    }

    public string toJsonString()
    {
        string jsonString =
            $"{{ id: {Id}, task: {Task}, status: {Status} }}";

        return jsonString;
    }
}

public class TodoList
{
    private Dictionary<Guid, Item> Items { get; set; } = new Dictionary<Guid, Item>();



    public bool AddItem(string task, string status)
    {
        Item newItem = new(task, status);
        Items[newItem.Id] = newItem;

        return true;
    }

    public Item GetItem(Guid id)
    {
        return Items[id];
    }

    public Item[] GetAll()
    {
        return Items.Values.ToArray();
    }
}

public interface IHandler
{
    public string HandleGet(Guid id);

}

public class Handler
{
    private TodoList todoList = new TodoList();
    public string handleGet(Guid id)
    {
        Item item = todoList.GetItem(id);
        ItemDto dto = new ItemDto(item);
        string response = dto.toJsonString();

        return response;
    }

    public string handleAddItem(string task, string status)
    {
        bool res = todoList.AddItem(task, status);

        return res ? "Success" : "Failed";
    }

    public string handleGetAll()
    {
        Item[] items = todoList.GetAll();
        string[] itemDtoStrings = items.Select((v) => new ItemDto(v).toJsonString()).ToArray();

        string response = $"[ {string.Join(", ", itemDtoStrings)} ]";

        return response;
    }
}

// n - number of operations
// Create task  status
// Read_ALL
// 
public class Server
{
    private Handler handler = new();
    // 
    public void ProcessRequest(string request)
    {
        string[] args = request.Split(" ");

        string response = "";

        if (args.Length == 0)
        {
            response = "Bad request - Empty request";
        }

        switch (args[0])
        {
            case "CREATE":
                string task = args[1];
                string status = args[2];
                response = handler.handleAddItem(task, status);
                break;

            case "READ_ALL":
                response = handler.handleGetAll();
                break;

            case "READ":
                break;

            case "UPDATE":
                break;

            case "DELETE":
                break;
        }

        Console.WriteLine(response);
    }
}