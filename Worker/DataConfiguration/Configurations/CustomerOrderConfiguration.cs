using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Worker.Repository.Customer.Commands;

namespace Worker.DataConfiguration.Configurations;

public class CustomerOrderConfiguration: IEntityTypeConfiguration<CustomerOrder>
{
    public void Configure(EntityTypeBuilder<CustomerOrder> builder)
    {
        builder.HasKey(x => x.CodigoPedido);

        builder.HasMany(x => x.Itens)
            .WithOne()
            .HasForeignKey(x => x.Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}