using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace G_NET_12_EF01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region EF Core Migrations Commands
            //using var context = new BookStoreContext();

            //// Ensure database is created
            //context.Database.EnsureCreated();

            //Console.WriteLine("Database Created Successfully!");

            //// Optional: Add sample data
            //var author = new Author
            //{
            //    FirstName = "John",
            //    LastName = "Doe",
            //    Email = "john@example.com",
            //    Bio = "Fiction writer",
            //    DateOfBirth = new DateTime(1980, 1, 1)
            //};

            //var category = new Category
            //{
            //    Name = "Programming",
            //    Description = "Tech books",
            //    IsActive = true
            //};

            //var book = new Book
            //{
            //    Title = "EF Core Guide",
            //    ISBN = "123456789",
            //    Price = 50,
            //    Pages = 300,
            //    PublishedYear = 2024,
            //    InStock = true,
            //    Author = author,
            //    Category = category
            //};

            //context.Books.Add(book);
            //context.SaveChanges();

            //Console.WriteLine("Sample Data Inserted!");
            #endregion
        }
    }
}
