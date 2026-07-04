using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VisualProductSearch.Domain.Entities;

namespace VisualProductSearch.Infrastructure.Persistence.Configurations;

public class ModelConfiguration : IEntityTypeConfiguration<Model>
{
    public void Configure(EntityTypeBuilder<Model> builder)
    {
        builder.ToTable("model");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .HasColumnName("id")
            .HasDefaultValueSql("newid()");

        builder.Property(m => m.ModelCode)
            .HasColumnName("model_code")
            .HasColumnType("varchar(16)")
            .IsRequired();

        builder.Property(m => m.Name)
            .HasColumnName("name")
            .HasColumnType("varchar(24)")
            .IsRequired();

        builder.Property(m => m.CharCode)
            .HasColumnName("char_code")
            .HasColumnType("varchar(16)")
            .IsRequired();

        builder.Property(m => m.ImageUrl)
            .HasColumnName("image_url")
            .HasColumnType("varchar(255)")
            .IsRequired();

        // model_code dipakai sebagai kunci pencarian dari hasil ml-service, index membantu performa.
        builder.HasIndex(m => m.ModelCode);
    }
}
