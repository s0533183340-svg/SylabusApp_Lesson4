using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entities;
using System.Threading.Tasks;

namespace Entities
{
    public class Reservation
    {
        public int Id { get; set; }
        public DateTime ReservationDate { get; set; }
        public string Status { get; set; } = string.Empty;

        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public int LibraryBookId { get; set; }
        public virtual LibraryBook LibraryBook { get; set; } = null!;
    }
}
