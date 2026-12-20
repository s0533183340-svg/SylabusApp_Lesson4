using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Entities;
namespace Entities
{
    public class LibrarySubject
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string SubjectName { get; set; } = string.Empty;

        public virtual ICollection<LibraryBook> LibraryBooks { get; set; } = new List<LibraryBook>();
    }
}