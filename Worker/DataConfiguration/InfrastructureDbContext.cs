using Microsoft.EntityFrameworkCore;
using Worker.Repository.Customer.Commands;

namespace Worker.DataConfiguration;

public class InfrastructureDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<CustomerOrder> CustomerOrders { get; set; }
}
