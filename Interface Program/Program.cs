namespace Interface_Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            C obj = new C();
            obj.Add(12, 6);
            obj.Sub(56, 45);
            obj.Multi(80, 33);

            
        }
    }


    public interface A
    {   
        void Add(int x, int y);
        void Sub(int x, int y);

    }
    
    public interface B
    {
        void Add(int x, int y);

        void Multi(int x, int y);

    }

    public interface Data
    {
        void Greet(string name);
        void Log(string message);


    }

    public class C : A, B
    {
        public void Add(int x, int y)
        {
            Console.WriteLine($" Add = {x+y}");
        }

        public void Sub(int x,int y)
        {
            Console.WriteLine($"Sub = {x - y}");

        }

        public void Multi(int x ,int y)
        {
            Console.WriteLine($"Multi ={x * y}");

        }
    }
}
