using System;
using HelpDesk.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace HelpDesk.Api.Data.Migrations;

[DbContext(typeof(HelpDeskDbContext))]
partial class HelpDeskDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.8");
        modelBuilder.HasAnnotation("Relational:MaxIdentifierLength", 128);
        modelBuilder.UseIdentityColumns();
        modelBuilder.Entity("HelpDesk.Api.Models.Ticket", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int").UseIdentityColumn();
            b.Property<DateTime>("CreatedDate").HasColumnType("datetime2");
            b.Property<string>("Description").IsRequired().HasMaxLength(1000).HasColumnType("nvarchar(1000)");
            b.Property<string>("Priority").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<string>("RaisedBy").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            b.Property<string>("Status").IsRequired().HasColumnType("nvarchar(max)");
            b.Property<string>("Title").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
            b.HasKey("Id"); b.ToTable("Tickets");
        });
    }
}
