using System.ComponentModel.DataAnnotations.Schema;
using Bookstore.Domain.Addresses;
using Bookstore.Domain.Books;
using Bookstore.Domain.Carts;
using Bookstore.Domain.Customers;
using Bookstore.Domain.Offers;
using Bookstore.Domain.Orders;
using Bookstore.Domain.ReferenceData;

namespace Bookstore.Data
{
    // Temporary stub class to allow compilation - Entity Framework 6 is not compatible with .NET 8.0
    public class ApplicationDbContext
    {
        public ApplicationDbContext(string connectionString) { }
    }
}
