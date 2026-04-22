using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_EF01
{
    internal class Category
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }

        // Navigation Property
        public ICollection<Book>? Books { get; set; }
    }
}
