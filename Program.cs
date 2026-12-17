// Create Library Service object
ILibraryService library = new LibraryService();

// Create the first book
Book book1 = new Book
{
    Id = 1,
    Title = "The Hobbit",
    Author = "J.R.R. Tolkien"
};
// Create the scond book
Book book2 = new Book
{
    Id = 2,
    Title = "The Batman",
    Author = "Arfs on tal"
};
// Create the Therd book
Book book3 = new Book
{
    Id = 3,
    Title = "The Batout",
    Author = "Ebn Batouta"
};

// Add book to library
library.AddBook(book1);
library.AddBook(book2);
library.AddBook(book3);
library.RemoveBook(2);
library.DisplayBooks();
// Display all books
library.DisplayBooks();
//library.SearchBook("The Batman");
// Create first member
Member member1 = new Member
{
    Id = 1,
    Name = "Ahmad",
    Email = "ahmad@gmail.com"
};

// Create second member
Member member2 = new Member
{
    Id = 2,
    Name = "Mohamad",
    Email = "mohamad@gmail.com"
};

// Add members to library
library.AddMember(member1);
library.AddMember(member2);

// Display all members
library.DisplayMembers();
// Borrow The Hobbit for Ahmad
library.AddLoan(1, 1);
library.AddLoan(1, 1);
library.ReturnBook(1);
/// </summary>
// Class For Book
public class Book
{
    // Unique identifier for each book
    public int Id { get; set; }
 
    // Stores the book title
    public string Title { get; set; } = string.Empty;
    // Stores the author's name
    public string Author { get; set; } = string.Empty;

    // Indicates whether the book is available
    // A new book is available by default
    public bool IsAvailable { get; set; }  = true;
}
//Class For The Member
public class Member
{
 // Unique identifier for each Member
    public int Id { get; set; }
    //Name For Each Member
    public string Name { get; set;}  = string.Empty;

    //Email For Each Member
    public string Email { get; set;}  = string.Empty;
}

//Class for Loan
public class Loan
{
     // Unique identifier for each Loan
    public int Id { get; set; }

    // Name Of The Book Loand
    public int BookId { get; set; }
   //hayda Realited Book By ID
   // Name Of The Book Member
    public int MemberId { get; set; }
    //Hayda Realited Member By ID
    //Date For Loan The Book
    public DateTime LoanDate{ get; set;}
    //Date For Return Book
    public DateTime? ReturnDate { get; set;}
}
// Create Class LibraryService
//This Class Will Be Using ALL Fuction Service For This Library
public class LibraryService : ILibraryService
{
     // List to store all books in memory
    private List<Book> books = new List<Book>();

    // List to store all members in memory
    private List<Member> members = new List<Member>();
    
    // List to store all loans in memory
    private List<Loan> loans = new List<Loan>();
    // Adds a new book to the books list
    public void AddBook(Book book)
    {
        books.Add(book);
    }
    //End Adds Book
    //To DisplayBooks
        public void DisplayBooks()
{
    // Loop through all books in the list
    foreach (Book book in books)
    {
        // print title of book
        Console.WriteLine(book.Title);
    }
}
//End DisplayBooks
   // Removes a book using its unique ID
public void RemoveBook(int bookId)
{
    // Search for the book using its ID
    Book? book = books.FirstOrDefault(b => b.Id == bookId);

    // Check if the book exists
    if (book != null)
    {
        // Remove the book from the list
        books.Remove(book);

        Console.WriteLine("Book removed successfully!");
    }
    else
    {
        Console.WriteLine("Book not found!");
    }
  }
  //End Remove Book By ID
      // Searches for a book using its title
      public void SearchBook(string title)
    {
      // Find all books that match the entered title
      List<Book> foundBooks = books
        .Where(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
        .ToList();

     // Check if any books were found
      if (foundBooks.Count > 0)
    {
        // Display all matching books
        foreach (Book book in foundBooks)
        {
            Console.WriteLine($"ID: {book.Id}");
            Console.WriteLine($"Title: {book.Title}");
            Console.WriteLine($"Author: {book.Author}");
            Console.WriteLine("-------------------");
        }
    }
    else
    {
        Console.WriteLine("Book Not Found!");
    }
}
//End Seacrh
    // Adds a new member to the members list
    public void AddMember(Member member)
    {

        members.Add(member);
    }
    public void DisplayMembers()
{
    // نمر على جميع الأعضاء الموجودين في القائمة
    foreach (Member member in members)
    {
        // نعرض اسم كل عضو
        Console.WriteLine(member.Name);
    }
    
}
 public void AddLoan(int bookId, int memberId)
    {
        // Search for the book using its ID
       Book? book = books.FirstOrDefault(b => b.Id == bookId);

       // Check if the book exists
      if (book == null)
    {
      Console.WriteLine("Book not found!");
      return;
    }
     // Check if the book is available
      if (!book.IsAvailable)
     {
    Console.WriteLine("Book is already borrowed!");
    return;
   }
   // Search for the member using its ID
   Member? member = members.FirstOrDefault(m => m.Id == memberId);
   // Check if the member exists
   if (member == null)
  {
    Console.WriteLine("Member not found!");
    return;
  }
  // Create a new loan
  Loan loan = new Loan
  {
    Id = loans.Count + 1,
    BookId = bookId,
    MemberId = memberId,
    LoanDate = DateTime.Now,
    ReturnDate = null
  };
    // Add the new loan to the loans list
    loans.Add(loan);

   // Mark the book as unavailable
  book.IsAvailable = false;

   // Display success message
   Console.WriteLine("Book borrowed successfully!");
 }
  //Return Loan Method Here
  public void ReturnBook(int bookId)
  {
    // Search for the active loan using the book ID
    Loan? loan = loans.FirstOrDefault(l => l.BookId == bookId && l.ReturnDate == null); 
    // Check if the loan exists
    if (loan == null)
   {
    Console.WriteLine("No active loan found for this book!");
    return;
  }     
    // Set the return date
    loan.ReturnDate = DateTime.Now;
    // Search for the book using its ID
    Book? book = books.FirstOrDefault(b => b.Id == loan.BookId);
    // Mark the book as available
    if (book != null)
  {
      book.IsAvailable = true;
  }
      // Display success message
    Console.WriteLine("Book returned successfully!");
}
}


public interface ILibraryService
{
  // Book operations
    void AddBook(Book book);
    void DisplayBooks();
    // Removes a book using its unique ID
     void RemoveBook(int bookId);
     // Member operations
    void AddMember(Member member);
    void DisplayMembers();
    // Searches for a book using its title
    void SearchBook(string title);
    // Creates a new loan for a member
    void AddLoan(int bookId, int memberId);
    // Returns a borrowed book
    void ReturnBook(int bookId);
}
//Statmentt
