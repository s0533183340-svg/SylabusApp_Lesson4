using Entities;

namespace Entities
{
    public class BookChapter
    {
        public int Id { get; set; }
        public int LibraryBookId { get; set; }
        public virtual LibraryBook LibraryBook { get; set; } = null!;
        public string ChapterTitle { get; set; } = string.Empty;
    }
}