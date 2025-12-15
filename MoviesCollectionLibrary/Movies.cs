using System;
namespace MovieCollectionLibrary
{
    public class Movie
    {
        public int Id { get; private set; }
        public string Title { get; set; }
        public string LeadActor { get; set; }
        public string LeadActress { get; set; }
        public string Director { get; set; }
        public int YearOfRelease { get; set; }

        public Movie(int id,string title)
        {
            Id = id;
            Title = title; 
        }
        public Movie(int id,string title,string leadActor,string leadActress,string director,int yearOfRelease)
        {
            Id = id;
            Title = title;
            LeadActor = leadActor;  
            LeadActress = leadActress;
            Director = director;
            YearOfRelease = yearOfRelease;
        }

        public Movie(int id,string title, int yearOfRelease)
        {
            Id = id;
            Title = title;
            YearOfRelease = yearOfRelease;
        }

        public Movie()
        {

        }
    }
}
