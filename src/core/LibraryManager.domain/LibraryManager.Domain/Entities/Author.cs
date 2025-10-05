using LibraryManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Domain.Entities
{
    public class Author: BaseEntity
    {
        public string Name { get; set; }
        public string? Surname { get; set; }// Optional
        public Gender Gender { get; set; } = Gender.Unknown;

        public List<Book> Books { get; set; } = new();
    }
}
