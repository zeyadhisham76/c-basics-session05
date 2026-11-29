using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace RouteAssignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 
            Book book1 = new Book();
            //Console.WriteLine(book1.password); -> // it will not be displayed due to it's private access modifier
            #endregion

            #region Q2
            Console.WriteLine(book1.CopiesInStock);//will display result as internal access modifier can be accessed within the same project
            #endregion

            #region Q3
            book1.Title = "A Clockwork Orange";
            Console.WriteLine(book1.Title);
            #endregion

            #region Q4
            book1.Genre = Genre.Science;
            Console.WriteLine(book1.Genre);
            #endregion
            
            #region Q5
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);
            #endregion
            
            #region Q6
            int genreNumber = 1;
            Console.WriteLine((Genre)genreNumber);
            #endregion
            
            #region Q7
            Genre genre = Genre.Fiction;
            genre.ToString();
            Console.WriteLine(genre);
            #endregion
            
            #region Q8
            string genreText1 = "Science";
            Genre genreNew = (Genre)Enum.Parse(typeof(Genre),genreText1);
            Console.WriteLine(genreNew);
            #endregion
            
            #region Q9
            string genreText2 = "Mystery";
            if(Enum.TryParse(genreText2, out Genre newGenre))
            {
                Console.WriteLine(newGenre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion
        }
        enum Genre {Fiction, NonFiction, Science };
        class Book 
        {
            public Genre Genre { get; set; }
            public string Title { get; set; }
            private string password = "secret";
            internal int CopiesInStock = 5;
        }
    }
}