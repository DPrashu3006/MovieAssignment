using System;
using MovieCollectionLibrary;

namespace MovieAssignment
{
    public class Operations
    {
        public void Add(MovieCollection collection)
        {
            int id;
            string title;
            string leadActor;
            string leadActress;
            string director;
            int yearOfRelease;

            Console.Write("\nEnter the id for the movie you want to add : ");
            id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the title for the movie you want to add : ");
            title = Console.ReadLine();

            Console.Write("Enter the lead actor for the movie you want to add : ");
            leadActor = Console.ReadLine();

            Console.Write("Enter the lead actress for the movie you want to add : ");
            leadActress = Console.ReadLine();

            Console.Write("Enter the director for the movie you want to add : ");
            director = Console.ReadLine();

            Console.Write("Enter the year of release for the movie you want to add : ");
            yearOfRelease = Convert.ToInt32(Console.ReadLine());

            Movie obj = new Movie(id,title,leadActor,leadActress, director,yearOfRelease);

            collection.AddMovie(obj);
        }

        public void Remove(MovieCollection collection)
        {
            Console.Write("\nEnter the id of the movie you want to remove : ");
            int id = Convert.ToInt32(Console.ReadLine());

            collection.RemoveMovie(id);
        }

        public void Count(MovieCollection collection)
        {
            Console.WriteLine($"\nCount of movies in {collection.Language} is : {collection.GetCount()}");
        }

        public void Get(MovieCollection collection)
        {
            Console.Write("\nEnter the id of the movie you want : ");
            int id = Convert.ToInt32(Console.ReadLine());

            Movie movie = collection.GetMovie(id);

            if(movie == null)
            {
                Console.WriteLine("Id does not exist\n");
            }
            else
            {
                Console.WriteLine($"\nId of the movie is {movie.Id}");
                Console.WriteLine($"Title of the movie is {movie.Title}");
                Console.WriteLine($"Lead Actor of the movie is {movie.LeadActor}");
                Console.WriteLine($"Lead Actress of the movie is {movie.LeadActress}");
            }
        }
            
    }
}
