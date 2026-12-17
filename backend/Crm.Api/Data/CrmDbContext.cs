using Crm.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Crm.Api.Data;

public class CrmDbContext(DbContextOptions<CrmDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CrmTask> Tasks => Set<CrmTask>();
    public DbSet<Interaction> Interactions => Set<Interaction>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var users = model.Entity<User>();
        users.Property(u => u.Name).HasMaxLength(100);
        users.Property(u => u.Email).HasMaxLength(254);
        users.HasIndex(u => u.Email).IsUnique();
        users.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);

        var customers = model.Entity<Customer>();
        customers.Property(c => c.Name).HasMaxLength(150);
        customers.Property(c => c.Company).HasMaxLength(150);
        customers.Property(c => c.Email).HasMaxLength(254);
        customers.Property(c => c.Phone).HasMaxLength(40);
        customers.Property(c => c.Description).HasMaxLength(2000);
        customers.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
        customers.HasIndex(c => new { c.ManagerId, c.Status });
        customers.HasOne(c => c.Manager).WithMany().HasForeignKey(c => c.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        var tasks = model.Entity<CrmTask>();
        tasks.Property(t => t.Title).HasMaxLength(200);
        tasks.Property(t => t.Description).HasMaxLength(2000);
        tasks.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
        tasks.Property(t => t.Priority).HasConversion<string>().HasMaxLength(20);
        tasks.HasIndex(t => new { t.AssignedToUserId, t.Status, t.Deadline });
        tasks.HasOne(t => t.Customer).WithMany().HasForeignKey(t => t.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
        tasks.HasOne(t => t.AssignedToUser).WithMany().HasForeignKey(t => t.AssignedToUserId)
            .OnDelete(DeleteBehavior.Restrict);

        var interactions = model.Entity<Interaction>();
        interactions.Property(i => i.Description).HasMaxLength(2000);
        interactions.Property(i => i.Type).HasConversion<string>().HasMaxLength(20);
        interactions.HasIndex(i => new { i.CustomerId, i.CreatedAt });
        interactions.HasOne(i => i.Customer).WithMany().HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
        interactions.HasOne(i => i.CreatedByUser).WithMany().HasForeignKey(i => i.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Если администратор успел сменить владельца, устаревшие правки не пройдут.
        customers.Property(c => c.ManagerId).IsConcurrencyToken();
        tasks.Property(t => t.AssignedToUserId).IsConcurrencyToken();
    }
}
