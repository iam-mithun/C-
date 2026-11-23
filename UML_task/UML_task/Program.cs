using System.Security.Cryptography.X509Certificates;
using UML_task;
public class Program
{
    public static void Main(string[] args)
    {
        Book book1 = new Book("Journey", "Mithun", true, "225027");

        BookNew bn1 = new BookNew("The Charming Sky", "Troxer", "717824", true);


        Console.WriteLine(book1.getAuthor());
        Console.WriteLine(book1.getTitle());
        Console.WriteLine($"Available: {book1.getIsAvailable()}");
        Console.WriteLine(book1.getIsbn());

        book1.setIsAvailable(false);

        Console.WriteLine(bn1.ToString());

        Console.WriteLine(book1.ToString());
    }
}




//book {"title=? author= isAvailable=? jsbn=?}

