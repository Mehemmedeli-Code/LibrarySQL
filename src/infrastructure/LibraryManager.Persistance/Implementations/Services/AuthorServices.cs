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
    public class AuthorServices : IAuthorService
    {
        private readonly AuthorRepository _authorRepository;

        public AuthorServices(AuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }



        //create Author
        public void CreateAuthor()
        {
            Helper.ColorfulWriteLine("Enter Author Name", ConsoleColor.Green);
            string name = Helper.GetStringInput();
            
            Helper.ColorfulWriteLine("Enter Author Surname", ConsoleColor.Green);
            string? surname = Helper.GetStringInputCanNull();

            Console.WriteLine("gender");
            Gender gender = Gender.Unknown;

            bool status = true;
            while (status)
            {
                switch (Helper.GetIntInput())
                {
                    case 1:
                        gender = Gender.Male;
                        status = false;
                        break;
                    case 2:
                        gender = Gender.Female;
                        status = false;
                        break;
                    case 3:
                        gender = Gender.Other;
                        status = false;
                        break;
                    case 4:
                        gender = Gender.Unknown;
                        status = false;
                        break;
                    //exit
                    case 0:
                        Console.Clear();
                        Helper.ColorfulWriteLine("Are you sure you want to exit ?", ConsoleColor.Yellow);

                        if (Helper.GetYesNoChoice())
                        {
                            Helper.ColorfulWriteLine("Exiting the program", ConsoleColor.DarkRed);
                            Helper.Pause();
                            Console.Clear();
                            return;
                        }
                        break;

                    //default
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
                Console.Clear();
            }

            Author newAuthor = new Author
            {
                Name = name,
                Surname = surname,
                Gender = gender
            };


            _authorRepository.AddAuthor(newAuthor);

            Helper.ColorfulWriteLine("Author created successfully!", ConsoleColor.Green);
        
        }

        public void DeleteAuthor()
        {
            throw new NotImplementedException();
        }

        public void GetAllAuthors()
        {
            List<Author> authors = _authorRepository.GetAllAuthors();

            foreach (var author in authors)
            {
                int booksCount = author.Books?.Count ?? 0;
                Console.WriteLine($"Id: {author.Id}, Name: {author.Name}, Books Count: {booksCount}");
            }
        }

        public void ShowAuthorBooks()
        {
            Console.Clear();
            GetAllAuthors();

            Helper.ColorfulWriteLine("Enter Author Id:", ConsoleColor.Green);
            int authorId = Helper.GetIntInput();
            Console.Clear();

            var author = _authorRepository.GetAuthorBooks(authorId);

            if (author == null)
            {
                Helper.ColorfulWriteLine("Author not found.", ConsoleColor.Red);
                return;
            }

            Console.WriteLine($"Author: {author.Name} {author.Surname} (ID: {author.Id})");

            if (author.Books != null && author.Books.Count > 0)
            {
                foreach (var book in author.Books)
                {
                    Console.WriteLine($"   - Book: {book.Name}, Pages: {book.PageCount}, Id: {book.Id}");
                }
            }
            else
            {
                Console.WriteLine("   This author has no books.");
            }
            Helper.Pause();
            Console.Clear();
        }









        public Author GetAuthorById()
        {
            throw new NotImplementedException();
        }

        public void UpdateAuthor()
        {
            throw new NotImplementedException();
        }
    }
}


       
     
       

