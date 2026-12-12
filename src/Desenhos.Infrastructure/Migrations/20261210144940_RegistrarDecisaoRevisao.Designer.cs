using System;
using Desenhos.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace Desenhos.Infrastructure.Migrations
{
    [DbContext(typeof(DesenhosDbContext))]
    [Migration("20261210144940_RegistrarDecisaoRevisao")]
    partial class RegistrarDecisaoRevisao
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.16")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("Desenhos.Domain.Desenho", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Codigo")
                        .IsRequired()
                        .HasMaxLength(40)
                        .HasColumnType("nvarchar(40)");

                    b.Property<string>("Titulo")
                        .IsRequired()
                        .HasMaxLength(160)
                        .HasColumnType("nvarchar(160)");

                    b.HasKey("Id");

                    b.HasIndex("Codigo")
                        .IsUnique();

                    b.ToTable("Desenhos");
                });

            modelBuilder.Entity("Desenhos.Domain.Revisao", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Codigo")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<DateTimeOffset?>("DecididaEm")
                        .HasColumnType("datetimeoffset");

                    b.Property<Guid>("DesenhoId")
                        .HasColumnType("uniqueidentifier");

                    b.Property<DateTimeOffset>("EnviadaEm")
                        .HasColumnType("datetimeoffset");

                    b.Property<string>("MotivoRejeicao")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<string>("Situacao")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .HasMaxLength(24)
                        .HasColumnType("nvarchar(24)");

                    b.HasKey("Id");

                    b.HasIndex("DesenhoId", "Codigo")
                        .IsUnique();

                    b.ToTable("Revisoes");
                });

            modelBuilder.Entity("Desenhos.Domain.Revisao", b =>
                {
                    b.HasOne("Desenhos.Domain.Desenho", null)
                        .WithMany()
                        .HasForeignKey("DesenhoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                });
#pragma warning restore 612, 618
        }
    }
}
