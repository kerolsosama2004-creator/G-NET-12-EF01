using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_EF01
{
    internal class Author
    {
        public int Id { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Bio { get; set; }
        public DateTime DateOfBirth { get; set; }

        // Navigation Property
        public ICollection<Book>? Books { get; set; }
    }
}
