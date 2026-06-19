namespace VirtualOverride
{

    class Animal
    {
        public   virtual  void Sound()
        {
            Console.WriteLine("Animal Sound");

        }
            

    }
    
    class Dog : Animal
    {
        
        public override void  Sound()
        {
            Console.WriteLine("Dog Bark");

        }
    }
    class Cow : Animal
    {
        public void Sound()
        {
            Console.WriteLine("Cow Bla bla");

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Animal aa = new Dog();
            aa.Sound();
            Console.ReadLine();

        }
    }
}
