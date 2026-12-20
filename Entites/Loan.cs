using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entities;
using System.Threading.Tasks;

namespace Entities
{
   public class Loan
    {
        public int Id { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get; set; }

        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public int LibraryBookId { get; set; }
        public virtual LibraryBook LibraryBook { get; set; } = null!;
    }
}
