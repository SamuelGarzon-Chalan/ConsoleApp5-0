class SimpleQueue
{
    private string[] items = new string[10];
    private int count = 0;

    public void Enqueue(string item)
    {
        items[count] = item;
        count++;
    }

    public string Dequeue()
    {
        string removedItem = items[0];

        // Mover todos los elementos a la izquierda
        for (int i = 0; i < count - 1; i++)
        {
            items[i] = items[i + 1];
        }

        count--;

        return removedItem;
    }
}
class Program
{
    static void Main()
    {
        SimpleQueue queue = new SimpleQueue();

        queue.Enqueue("Knight");
        queue.Enqueue("Mage");
        queue.Enqueue("Archer");

        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Dequeue());
    }
}