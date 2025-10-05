using LibraryManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Domain.Entities
{
    public class ReservedItem : BaseEntity
    {
        public string FinCode { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Relation to Book
        public int BookId { get; set; }
        public Book Book { get; set; }

        public Status Status { get; set; } = Status.Confirmed;
    }
}
