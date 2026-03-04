using facilityBooking.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace facilityBooking.Data
{
    public class BookingDatacs : IdentityDbContext<IdentityUser>
    {

        public BookingDatacs(DbContextOptions<BookingDatacs> options) : base(options)
        {

        }
        public DbSet<BookingModel>? booking { get; set; }
    }
    
}
