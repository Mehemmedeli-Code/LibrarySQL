using LibraryManager.Application.Interfaces.Repositories;
using LibraryManager.Application.Utilities;
using LibraryManager.Domain.Entities;
using LibraryManager.Persistance.Data;
using LibraryManager.Persistance.Implementations.Repositories;
using LibraryManager.Persistance.Implementations.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
namespace LibraryManager.ConsoleApp
{
    internal class ManagmentApplication
    {
        private   readonly AppDbContext _context;

        public BookRepository _bookRepository;
        public BookService _bookService;

        public AuthorRepository _authorRepository;
        public AuthorServices _authorServices;

        public ReservedItemRepository _reservedItemRepository;
        public ReservationItemService _reservationItemService;
        
 
        public ManagmentApplication(AppDbContext context)
        {
            _context = context;
            _authorRepository = new AuthorRepository(_context);
            _bookRepository = new BookRepository(_context);
            _reservedItemRepository = new ReservedItemRepository(_context);

            _authorServices = new AuthorServices(_authorRepository);
            _bookService = new BookService(_bookRepository, _authorRepository);
            _reservationItemService = new ReservationItemService(_bookRepository, _authorRepository, _reservedItemRepository);        }





        public void run()
        {
            while (true)
            {
                Helper.PrintMainMenu();
                AuthorServices authorServices = new AuthorServices(_authorRepository);
                BookService bookServices = new BookService(_bookRepository, _authorRepository);
                ReservationItemService reservationItemService = new ReservationItemService(_bookRepository, _authorRepository, _reservedItemRepository);
                switch (Helper.GetIntInput())
                {
                    case 1:
                        //Create Book
                        bookServices.CreateBook();
                        break;
                    case 2:
                        //Delete Book
                        bookServices.DeleteBook();
                        break;
                    case 3:
                        //Get Book by Id
                        bookServices.ShowBookById();
                        break;
                    case 4:
                        //Show All Books
                        bookServices.GetAllBooks();
                        break;
                    case 5:
                        //Create Author
                        authorServices.CreateAuthor();
                        break;
                    case 6:
                        //Show All Authors
                        authorServices.GetAllAuthors();
                        break;
                    case 7:
                        //Show Author's Books
                        authorServices.ShowAuthorBooks();
                        break;
                    case 8:
                        //Reserve Book
                        reservationItemService.CreateReservationItem();
                        break;

                    case 9:
                        //Reservation List
                        _reservationItemService.GetAllReservationItems();
                        break;
                    case 10:
                        //Change Reservation Status

                        break;
                    case 11:
                        //11.User's Reservations List

                        break;
                    case 0:
                        //Exit
                        Console.Clear();
                        Helper.ColorfulWriteLine("Are you sure you want to exit the application ? :(", ConsoleColor.Yellow);
                        if (Helper.GetYesNoChoice())
                        {
                            Console.Clear();
                            Helper.ColorfulWriteLine("Exiting the application. Goodbye!", ConsoleColor.Red);
                            return;
                        }
                        Console.Clear();
                        break;
                    default:
                        //Default
                        Console.Clear();
                        Helper.ColorfulWriteLine("Invalid choice. Please try again.", ConsoleColor.Red);
                        break;
                
                }
            }
        }
    }
}
