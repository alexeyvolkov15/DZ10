namespace DZ10.Tumakov12;

internal delegate int BookComparison(Book first, Book second);

internal sealed class BookCollection
{
    private readonly Book[] books;

    public BookCollection(Book[] books)
    {
        this.books = (Book[])books.Clone();
    }

    public void Sort(BookComparison compare)
    {
        Array.Sort(books, compare.Invoke);
    }

    public void Print()
    {
        foreach (Book book in books)
            Console.WriteLine($"{book.Title} | {book.Author} | {book.Publisher}");
    }

    public static int CompareByTitle(Book first, Book second)
    {
        return string.Compare(first.Title, second.Title, StringComparison.CurrentCulture);
    }

    public static int CompareByAuthor(Book first, Book second)
    {
        return string.Compare(first.Author, second.Author, StringComparison.CurrentCulture);
    }

    public static int CompareByPublisher(Book first, Book second)
    {
        return string.Compare(first.Publisher, second.Publisher, StringComparison.CurrentCulture);
    }
}
