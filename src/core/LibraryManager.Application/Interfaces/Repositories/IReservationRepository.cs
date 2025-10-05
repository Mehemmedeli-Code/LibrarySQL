using LibraryManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Application.Interfaces.Repositories
{
    public interface IReservationRepository
    {
        void AddReservedItem(ReservedItem reservedItem);
        ReservedItem? GetReservationById(int authoReservedItemId);
        bool HasActiveReservation(int bookId, DateTime start, DateTime end);
    }
}
