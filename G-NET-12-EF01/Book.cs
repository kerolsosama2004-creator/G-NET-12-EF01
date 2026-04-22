using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_EF01
{
    internal class Book
    {
        public int Id { get; set; }   // PK by convention

        public string? Title { get; set; }
        public string? ISBN { get; set; }
        public decimal Price { get; set; }
        public int Pages { get; set; }
        public int PublishedYear { get; set; }
        public bool InStock { get; set; }

        // Relationships
        public int AuthorId { get; set; }
        public Author? Author { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
