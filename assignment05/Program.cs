namespace assignment05
{
    internal class Program
    {
        class Book
        {
            private string password = "secret";
            internal int copiesInStock = 5;
            public string Title;
            public Genre BookGenre;

        }
        enum Genre
        {
            Fiction,
            NonFiction,
            Science
        }


        static void Main(string[] args)
        {
            #region Q1
            Book book = new Book();

            //Console.WriteLine(book.password);
            //compile error : 'Program.Book.password' is inaccessible due to its protection level

            #endregion

            #region Q2
            Console.WriteLine(book.copiesInStock);


            #endregion
            #region Q3
            book.Title = "Clean Code";

            Console.WriteLine(book.Title);
            #endregion
            #region Q4
            book.BookGenre = Genre.Science;

            Console.WriteLine(book.BookGenre);
            #endregion
            #region Q5
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);
            #endregion
            #region Q6
            int genreNumber = 1;

            Genre genre = (Genre)genreNumber;

            Console.WriteLine(genre);
            #endregion
            #region Q7
            Genre genre2 = Genre.Fiction;

            string genreText = genre2.ToString();

            Console.WriteLine(genreText);
            #endregion
            #region Q8
            string genreText2 = "Science";

            Genre genre3 = (Genre)Enum.Parse(typeof(Genre), genreText2);

            Console.WriteLine(genre3);
            #endregion

            #region Q9
            string genreText3 = "Mystery";
            if (Enum.TryParse(genreText3, out genre))
            {
                Console.WriteLine(genre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion
        }
    }
}
