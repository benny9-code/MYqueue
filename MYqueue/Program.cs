namespace QueueTester
{
    internal class MyQueue
    {
        private List<int> Items {  get; set; }
        //private int Count {  get; set; }
        //private int Head {  get; set; }
        //private int Tail { get; set; }
        public MyQueue() { }
        public void Enqueue()
        {
            //Add to Queue
            //list.Add()
        }
        public void Dequeue()
        {
            //Remove from queue
            //take from 0
        }
        public void Peek()
        {
            //look at next item that will be dequeue
            // take from 0
        }
        public int Count()
        {
            return Items.Count;
        }
    }
}


public class Program
{
    static void Main()
    {
        //List<int> List = new List<int> { 1, 2, 3, 4, 5, 6, 7};
        //Console.WriteLine(List[3]);

        Queue<int> q = new Queue<int>();
        q.Enqueue(1);
        q.Enqueue(2);
        q.Enqueue(3);
        q.Enqueue(4);
        int item = q.Peek();
        item = q.Dequeue();
        item = q.Dequeue();
        Console.WriteLine(item);
    }
}