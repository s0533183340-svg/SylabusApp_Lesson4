using System.Collections.Generic;
using Entities;

namespace Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}