using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Entities;

namespace Entities
{
    public class LibraryBook
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(120)]
        public string Author { get; set; } = string.Empty;

        public int PageCont { get; set; } = 200;

        [MaxLength(200)]
        public string? Notes { get; set; }

        public int LibrarySubjectId { get; set; }
        public virtual LibrarySubject LibrarySubject { get; set; } = null!;

        public virtual ICollection<BookChapter> Chapters { get; set; } = new List<BookChapter>();
        public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}