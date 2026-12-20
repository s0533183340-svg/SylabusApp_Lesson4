using DAL;

public class LibraryBookDAL
{
    public List<Entities.LibraryBook> GetAll()
    {
        using var db = new LibraryContext();
        return db.LibraryBooks.ToList();
    }

    public void AddNew(Entities.LibraryBook book)
    {
        using var db = new LibraryContext();
        db.LibraryBooks.Add(book);
        db.SaveChanges();
    }
}