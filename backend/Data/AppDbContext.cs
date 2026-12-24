using backend.Models;
using Microsoft.EntityFrameworkCore;

// DbContext: какие таблицы видит программа. Имена таблиц/столбцов настроены явно —
// один в один со schema.sql из ЛР9 (users, software_products, license_requests, snake_case).
namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<SoftwareProduct> SoftwareProducts => Set<SoftwareProduct>();
    public DbSet<LicenseRequest> LicenseRequests => Set<LicenseRequest>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<RequestStatus> RequestStatuses => Set<RequestStatus>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            e.Property(x => x.Login).HasColumnName("login").HasMaxLength(100);
            e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(200);
            e.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(500);
            e.Property(x => x.Role).HasColumnName("role").HasMaxLength(50);
            e.HasIndex(x => x.Login).IsUnique();
            // Ревью 9.3: роль — FK на справочник roles (вместо CHECK). Код роли остаётся строкой в API.
            e.HasOne<Role>().WithMany().HasForeignKey(x => x.Role).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<SoftwareProduct>(e =>
        {
            e.ToTable("software_products");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(200);
            e.HasIndex(x => x.Name).IsUnique();
        });

        mb.Entity<LicenseRequest>(e =>
        {
            e.ToTable("license_requests");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            e.Property(x => x.Number).HasColumnName("number").HasMaxLength(50);
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(80);
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(500);
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20);
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.ProductId).HasColumnName("product_id");
            e.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
            e.Property(x => x.AssigneeUserId).HasColumnName("assignee_user_id");

            e.HasIndex(x => x.Number).IsUnique();
            // Индексы из ЛР9 — те же имена:
            e.HasIndex(x => x.Status).HasDatabaseName("license_requests_status_idx");
            e.HasIndex(x => x.ProductId).HasDatabaseName("license_requests_product_id_idx");

            // Ревью 9.3: статус — FK на справочник request_statuses (вместо CHECK).
            e.HasOne<RequestStatus>().WithMany().HasForeignKey(x => x.Status).OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.AssigneeUser).WithMany().HasForeignKey(x => x.AssigneeUserId).OnDelete(DeleteBehavior.Restrict);
        });

        // Справочники (ревью 9.3): данные заливаются миграцией (HasData), чтобы FK сходился сразу.
        mb.Entity<Role>(e =>
        {
            e.ToTable("roles");
            e.HasKey(x => x.Code);
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(50);
            e.Property(x => x.NameRu).HasColumnName("name_ru").HasMaxLength(100);
            e.HasData(
                new Role { Code = "Teacher", NameRu = "Преподаватель" },
                new Role { Code = "SoftwareAdmin", NameRu = "Администратор ПО" },
                new Role { Code = "Manager", NameRu = "Руководитель" });
        });

        mb.Entity<RequestStatus>(e =>
        {
            e.ToTable("request_statuses");
            e.HasKey(x => x.Code);
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(20);
            e.Property(x => x.NameRu).HasColumnName("name_ru").HasMaxLength(50);
            e.HasData(
                new RequestStatus { Code = "New", NameRu = "Новая" },
                new RequestStatus { Code = "InProgress", NameRu = "В работе" },
                new RequestStatus { Code = "Closed", NameRu = "Закрыта" },
                new RequestStatus { Code = "Cancelled", NameRu = "Отменена" });
        });
    }
}
