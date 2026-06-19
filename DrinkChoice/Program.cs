namespace DrinkChoice
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter Your Choices :- 1.Amul Dark Chocalates 2.Adrak Wali Chai");
            int ch = Convert.ToInt32(Console.ReadLine());

            DrinkFactory factory = new DrinkFactory();
            IDrink drink = factory.GetSomeDrink(ch);
            Console.WriteLine($"Enjoy Your Drink = {drink.GetDrink()}");

        }

    }
    public interface IDrink
    {
        string GetDrink();

    }
        public class DrinkFactory
        {
            public IDrink GetSomeDrink(int ch)
            {
                IDrink drink = null;
                switch(ch)
                {
                    case 1:
                    {
                        drink = new ColdDrink();
                        break;
                    }
                    case 2:
                    {
                        drink = new HotDrink();
                        break;

                    }
                default:
                    {
                        Console.WriteLine("Invalid choice ");
                        break;

                    }
                }return drink;

            }
        }


        public class ColdDrink :IDrink
        {
            public string GetDrink()
        {
            return "Amul Dark Chocalates";

        }
        }

        public class HotDrink : IDrink
       {
             public string GetDrink() 
        {

            return "Adrak Wali Chai";

        }
    }
}
