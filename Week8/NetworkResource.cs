namespace Week8;

public class NetworkResource : Resource, IDisposable
{
    public NetworkResource(string name) : base(name)
    {
    }
    public override void Open()
    {
        IsOpen = true;
        Console.WriteLine($"File {Name} opened");
    }

    public override void Close()
    {
        IsOpen = false;
        Console.WriteLine($"File {Name} closed");
    }

    public void Dispose()
    {
        Close();
        Console.WriteLine($"File {Name} disposed");
    }
}

