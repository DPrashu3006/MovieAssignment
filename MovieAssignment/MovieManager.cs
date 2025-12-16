using MovieCollectionLibrary;
using System;
using System.Collections.Generic;

namespace MovieAssignment
{
    public class MovieManager
    {
        public static void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }
        static void Main(string[] args)
        {
            // This dictionary contains the collection of movies for each language seperately.
            Dictionary<string, MovieCollection> exist = new Dictionary<string, MovieCollection>();

            // Our operations are defined under the Operations class. So we need to create an instance to perform operations.
            Operations obj = new Operations();

            Console.WriteLine("-----------------Welcome to Movie Manager Application-----------------------\n");
            Console.WriteLine("These are the funcionalities you can access.");

            int choice;

            Notify notifyDelegate = new Notify(MovieManager.ShowMessage);

            do
            {

                Console.WriteLine("\nPlease Enter the corresponding number to use the services : ");
                Console.WriteLine("1. Add Movie.");
                Console.WriteLine("2. Remove Movie.");
                Console.WriteLine("3. Get the Count of Movies.");
                Console.WriteLine("4. Get the movie by id : ");
                Console.WriteLine("5. Save and Exit.");

                Console.Write("\nEnter your choice : ");

                while (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.Write("\nEnter valid number : ");
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\n-------------------------Add Movie------------------------------------\n");
                        Console.Write("Enter the langauge of movie you want to add : ");
                        string lang1 = Console.ReadLine();

                        // If our dictionary do not contain the collection of this language , just initiate one.
                        if (!exist.ContainsKey(lang1.ToLower()))
                        {
                            MovieCollection collection = new MovieCollection(lang1.ToLower(),notifyDelegate);
                            exist[lang1.ToLower()] = collection;
                        }

                        // Call the operation for this collection
                        obj.Add(exist[lang1.ToLower()]);
                        break;

                    case 2:
                        Console.WriteLine("\n---------------------Remove Movie----------------------------------\n");
                        Console.Write("Enter the langauge of movie you want to remove : ");
                        string lang2 = Console.ReadLine();

                        // If our dictionary do not contain the collection of this language , just initiate one.
                        if (!exist.ContainsKey(lang2.ToLower()))
                        {
                            MovieCollection collection = new MovieCollection(lang2.ToLower(),notifyDelegate);
                            exist[lang2.ToLower()] = collection;
                        }

                        // Call the operation for this collection
                        obj.Remove(exist[lang2.ToLower()]);

                        break;

                    case 3:
                        Console.WriteLine("\n------------------Get the Count of Movies--------------------\n");
                        Console.Write("Enter the langauge of movie you want to get the count of : ");
                        string lang3 = Console.ReadLine();

                        // If our dictionary do not contain the collection of this language , just initiate one.
                        if (!exist.ContainsKey(lang3.ToLower()))
                        {
                            MovieCollection collection = new MovieCollection(lang3.ToLower(), notifyDelegate);
                            exist[lang3.ToLower()] = collection;
                        }

                        // Call the operation for this collection
                        obj.Count(exist[lang3.ToLower()]);

                        break;

                    case 4:
                        Console.WriteLine("\n------------------------Get Movie by id-----------------------------\n");
                        Console.Write("Enter the langauge of movie you want : ");
                        string lang4 = Console.ReadLine();

                        // If our dictionary do not contain the collection of this language , just initiate one.
                        if (!exist.ContainsKey(lang4.ToLower()))
                        {
                            MovieCollection collection = new MovieCollection(lang4.ToLower(), notifyDelegate);
                            exist[lang4.ToLower()] = collection;
                        }

                        // Call the operation for this collection
                        obj.Get(exist[lang4.ToLower()]);
                        break;

                    case 5:

                        // Before exiting the application just save all the changes to the json file.
                        foreach (var key in exist.Keys)
                        {
                            exist[key].Serialize();
                        }
                        break;

                    default:
                        Console.WriteLine("\nWrong Input");
                        break;
                }

            } while (choice != 5);
        }
    }
}
