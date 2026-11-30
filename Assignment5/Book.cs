namespace Assignment5
{
    public enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    public class Book
    {
        // Q1: private -> accessible ONLY inside the Book class
        private string password = "secret";

        // Q2: internal -> accessible anywhere inside the same assembly (project)
        internal int copiesInStock = 5;

        // Q3: public -> accessible from anywhere
        public string Title = string.Empty;

        // Q4: Genre property
        public Genre Genre { get; set; }
    }
}
