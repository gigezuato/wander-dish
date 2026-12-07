using RecipeFinder.Services;

namespace RecipeFinder.Views
{
    public class MenuView
    {
        public int ShowMenu()
        {
            Console.WriteLine("========== RECIPE FINDER ==========");
            Console.WriteLine("1 - Search for a dish");
            Console.WriteLine("0 - Exit");
            Console.Write("Choose an option: ");

            if (int.TryParse(Console.ReadLine(), out int option))
            {
                return option;
            }
            
            return -1;
        }

        public string ShowSearchDishByName()
        {
            Console.WriteLine("Enter a dish name: ");
            string dishName = Console.ReadLine() ?? "";
        
            return dishName;
        }

    }
}
