using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Domain.Entities
{
    public class Book : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int PageCount { get; set; }

        // Relation to Author
        public int AuthorId { get; set; }
        public Author Author { get; set; }

        // Relation to ReservedItems
        public List<ReservedItem> ReservedItems { get; set; } = new();
    }
}
