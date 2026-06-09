public class Book
{
    public string Title { get; }
    public string Author { get; }
    public int Pages { get; set; }

    public Book(string title, string author, int pages = 0)
    {
        Title = title;
        Author = author;
        Pages = pages;
    }

    public string Describe() =>
        $"\"{Title}\" by {Author} ({Pages} pages)";
}
