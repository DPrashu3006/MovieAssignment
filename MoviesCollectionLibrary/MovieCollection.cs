using System.Text.Json;

namespace MovieCollectionLibrary
{
    public delegate void Notify(string message);
    public class MovieCollection
    {

        public Notify myDelegate { get; set; }
        public string Language;
        public string pathForMovies;
        Dictionary<int,Movie> myDict;
        public MovieCollection(string language,Notify temp)
        {
            Language = language.ToLower();
            myDelegate = temp;

            string directoryPath = @"D:\MovieCollections";

            // If directory does not exists then create one.
            if (!Directory.Exists(directoryPath)) { 
                Directory.CreateDirectory(directoryPath);
            }

            // Create file name
            string file = language.ToLower() + ".json";

            string filePath = Path.Combine(directoryPath, file);

            // Create complete path for the file.
            pathForMovies = filePath;

            // If file does not exist then create one and initialize the empty json file.
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
                myDict = new Dictionary<int,Movie>();
                File.WriteAllText(filePath, "{}");
            }
            else {
                string jsonFromFile = File.ReadAllText(filePath);

                if (string.IsNullOrWhiteSpace(jsonFromFile))
                {
                    myDict = new Dictionary<int, Movie>();
                }
                else
                {
                    myDict = JsonSerializer.Deserialize<Dictionary<int, Movie>>(jsonFromFile) ?? new Dictionary<int, Movie>();
                }
            }
            
        }

        public void AddMovie(Movie movie)
        {
            int id = movie.Id;
            if (!myDict.ContainsKey(id))
            {
                myDict[id] = movie;
                myDelegate("\nMovie Added Successfully\n");
            }
            else
            {
                myDelegate("\nId already exists\n");
            }
        }

        public void RemoveMovie(int id)
        {
            if (myDict.ContainsKey(id)) { 
                myDict.Remove(id);
                myDelegate("\nMovie Removed Successfully\n");
            }
            else
            {
                myDelegate("\nId does not exists\n");
            }

        }

        public int GetCount()
        {
            return myDict.Count;
        }

        public Movie GetMovie(int id)
        {
            if (myDict.ContainsKey(id))
            {
                return myDict[id];
            }

            return null;
        }

        public void Serialize()
        {
            string json = JsonSerializer.Serialize(myDict,new JsonSerializerOptions { WriteIndented=true});
            File.WriteAllText(pathForMovies, json);
        }
    }
}
