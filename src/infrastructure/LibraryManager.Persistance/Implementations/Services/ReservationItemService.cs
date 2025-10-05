using LibraryManager.Application.Interfaces.Repositories;
using LibraryManager.Application.Interfaces.Services;
using LibraryManager.Application.Utilities;
using LibraryManager.Domain.Entities;
using LibraryManager.Domain.Enums;
using LibraryManager.Persistance.Implementations.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Persistance.Implementations.Services
{
    public class ReservationItemService : IReservationItemService
    {
        private readonly BookRepository _bookRepository;
        private readonly AuthorRepository _authorRepository;
        private readonly ReservedItemRepository _reservedItemRepository;

        public ReservationItemService(BookRepository bookRepository, AuthorRepository authorRepository, ReservedItemRepository reservedItemRepository)
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
            _reservedItemRepository = reservedItemRepository;
        }
        public void CreateReservationItem()
        {
            //get Book ID

            Helper.ColorfulWriteLine("Enter Book Id to reserve:", ConsoleColor.Green);
            int bookId =Helper.GetIntInput();
            Book? book = _bookRepository.GetBookById(bookId);
            if (book == null)
            {
                Helper.ColorfulWriteLine("Book not found.", ConsoleColor.Red);
                return;
            }

            if (_bookRepository.IsBookReserved(bookId))
            {
                Helper.ColorfulWriteLine("This book is currently reserved and cannot be reserved again.", ConsoleColor.Red);
                return;
            }

            Helper.ColorfulWriteLine("Enter your FIN code:", ConsoleColor.Green);
            string finCode = Helper.GetStringInput();


            DateTime startDate;
            while (true)
            {
                Helper.ColorfulWriteLine("Enter start date (dd.MM.yyyy):", ConsoleColor.Green);
                string startInput = Helper.GetStringInput();

                if (DateTime.TryParseExact(startInput, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out startDate))
                    break;
                else
                    Helper.ColorfulWriteLine("Invalid date format! Example: 05.10.2025", ConsoleColor.Red);
            }


            DateTime endDate;
            while (true)
            {
                Helper.ColorfulWriteLine("Enter end date (dd.MM.yyyy):", ConsoleColor.Green);
                string endInput = Helper.GetStringInput();

                if (DateTime.TryParseExact(endInput, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out endDate))
                {
                    if (endDate > startDate)
                        break;
                    else
                        Helper.ColorfulWriteLine("End date must be after start date!", ConsoleColor.Red);
                }
                else
                    Helper.ColorfulWriteLine("Invalid date format! Example: 10.10.2025", ConsoleColor.Red);
            }

            if (_reservedItemRepository.HasActiveReservation(bookId, startDate, endDate))
            {
                Helper.ColorfulWriteLine("This book is already reserved during the selected period!", ConsoleColor.Red);
                return;
            }

            ReservedItem newReservation = new ReservedItem
            {
                BookId = bookId,
                FinCode = finCode,
                StartDate = startDate,
                EndDate = endDate,
                Status = Status.Confirmed
            };

            _reservedItemRepository.AddReservedItem(newReservation);
            Helper.ColorfulWriteLine("Book reserved successfully!", ConsoleColor.Green);
        }


        public void CahangeReservationItemStatus()
        {
            throw new NotImplementedException();
        }

        public void GetAllReservationItems()
        {
            var reservations = _reservedItemRepository.GetAllReservation();

            if (!reservations.Any())
            {
                Helper.ColorfulWriteLine("No reservations found.", ConsoleColor.Yellow);
                return;
            }

            foreach (var r in reservations)
            {
                Helper.ColorfulWriteLine(
                    $"ID: {r.Id} | FIN: {r.FinCode} | BookID: {r.BookId} | Start: {r.StartDate:dd.MM.yyyy} | End: {r.EndDate:dd.MM.yyyy} | Status: {r.Status}",
                    ConsoleColor.Cyan);
            }
        }

    }
}
