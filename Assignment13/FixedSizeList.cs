namespace Assignment13;

public class FixedSizeList<T>
{
    private T[] items;  
    private int count;  

    public int Capacity { get; set; } 

    public FixedSizeList(int capacity)
    {
        if (capacity <= 0)
            Console.WriteLine ("Capacity must be greater than zero");
        else
        {
            Capacity = capacity;
            items = new T[capacity];
            count = 0;
        }
       
    }

    public void Add(T item)
    {
        if (count >= Capacity)
            Console.WriteLine("List is full Cannot add more elements");

        else
        {
            items[count] = item;
            count++;
        }
       
    }

    public T Get(int index)
    {
        if (index < 0 || index >= count)
            Console.WriteLine("Invalid index");

        return items[index];
     
    }
    
}