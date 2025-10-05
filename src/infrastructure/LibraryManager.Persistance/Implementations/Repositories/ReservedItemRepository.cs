using LibraryManager.Application.Interfaces.Repositories;
using LibraryManager.Domain.Entities;
using LibraryManager.Domain.Enums;
using LibraryManager.Persistance.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Persistance.Implementations.Repositories
{
    public class ReservedItemRepository : IReservationRepository
    {
        private readonly AppDbContext _context;
        public ReservedItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddReservedItem(ReservedItem reservedItem)
        {
            _context.ReservedItems.Add(reservedItem);
            _context.SaveChanges();
        }

        public ReservedItem? GetReservationById(int id)
        {
            return _context.ReservedItems.Include(r => r.Book).FirstOrDefault(r => r.Id == id);
        }

        public bool HasActiveReservation(int bookId, DateTime start, DateTime end)
        {
            return _context.ReservedItems.Any(r =>
                r.BookId == bookId &&
                (r.Status == Status.Confirmed || r.Status == Status.Started) &&
                (
                    (start >= r.StartDate && start <= r.EndDate) || // başlangıç çakışması
                    (end >= r.StartDate && end <= r.EndDate) ||     // bitiş çakışması
                    (r.StartDate >= start && r.EndDate <= end)      // tamamen aralık içinde
                ));
        }

        public List<ReservedItem> GetAllReservation()
        {
            return _context.ReservedItems.ToList();
        }
    }
}
