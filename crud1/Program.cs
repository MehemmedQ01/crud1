namespace crud1
{
    public class Book
    {
        public string Id { get; set; }
        public string? Name { get; set; }
        public string? Author { get; set; }

        private int page;

        public Book(string? name, string? author, int page)
        {
            this.Id = Guid.NewGuid().ToString();
            Name = name;
            Author = author;
            this.page = page;
        }
        public Book()
        {

        }
        public override string ToString()
        {
            return $"id: {Id}\nName: {Name}\nAuthor: {Author}\nPage: {Page}";
        }
        public int Page
        {
            get { return page; }
            set
            {
                if (value > 30)
                {
                    page = value;
                }
            }
        }
    }

    public class Academy
    {
        //Book[]? books = new Book[10];
        public Book[]? books { get; set; } = new Book[10];

        //public void AddBook(Book newbook)
        //{

        //}

        public void ShowAllBooks()
        {
            foreach (var b in books)
            {
                Console.WriteLine(b);
                Console.WriteLine("__________________________");
            }
        }

        public int GetIndexById(string id)
        {
            for (int i = 0; i < books.Length; i++)
            {
                if (books[i].Id == id)
                {
                    return i;
                }
            }
            return -1;
        }

    }
}

internal class Program
{
    static void Main(string[] args)
    {
        Book book1 = new Book("Şerlok Holms", "Artur Konan Doyl", 320);
        Book book2 = new Book("Şerlok Holms", "Artur Konan Doyl", 320);
        //Console.WriteLine(book1);

        Academy academy = new Academy();
        academy.books[0] = book1;
        academy.books[1] = book2;

        academy.ShowAllBooks();
    }
}
}
