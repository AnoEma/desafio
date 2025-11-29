using Api.Repository.Querys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.DataConfiguration.Configurations;

public class CustomerOrderConfiguration : IEntityTypeConfiguration<CustomerOrder>
{
    public void Configure(EntityTypeBuilder<CustomerOrder> builder)
    {
        builder.HasKey(x => x.CodigoPedido);

        builder.HasMany(x => x.Itens)
            .WithOne()
            .HasForeignKey(x => x.CustomerOrderCodigoPedido)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
