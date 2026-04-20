namespace MyList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SimpleLinkedList<int> minLista = new SimpleLinkedList<int>();
            minLista.AddFirst(4444);
            minLista.AddFirst(3333);
            minLista.AddFirst(2222);
            minLista.AddFirst(1111);
            // skriver ut "count: 4"
            Console.WriteLine("count: " + minLista.Count());


        }
    }
}
