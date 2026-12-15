using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data;

public class GymDbContext : IdentityDbContext<ApplicationUser>
{
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Membership> Memberships => Set<Membership>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        ConfigureUser(modelBuilder.Entity<Member>(), "Members");
        ConfigureUser(modelBuilder.Entity<Trainer>(), "Trainers");
        modelBuilder.Entity<Member>().Property(m => m.CreatedAt).HasColumnName("JoinDate");

        var plan = modelBuilder.Entity<Plan>();
        plan.Property(p => p.CreatedAt).HasDefaultValueSql("GETDATE()");
        plan.Property(p => p.Price).HasPrecision(10, 2);
        plan.ToTable("Plans", table =>
            table.HasCheckConstraint("CK_Plans_Duration", "DurationDays BETWEEN 1 AND 365"));

        var session = modelBuilder.Entity<Session>();
        session.ToTable("Sessions", table =>
        {
            table.HasCheckConstraint("CK_Sessions_Capacity", "Capacity BETWEEN 1 AND 25");
            table.HasCheckConstraint("CK_Sessions_Dates", "EndDate > StartDate");
        });
        session.HasOne(s => s.Trainer).WithMany(t => t.Sessions)
            .HasForeignKey(s => s.TrainerId).OnDelete(DeleteBehavior.Cascade);

        // A member can subscribe to the same plan more than once.
        modelBuilder.HasSequence<int>("MembershipSequence");
        var membership = modelBuilder.Entity<Membership>();
        membership.HasKey(m => m.Id);
        membership.Property(m => m.Id).HasDefaultValueSql("NEXT VALUE FOR MembershipSequence");
        membership.Property(m => m.CreatedAt).HasDefaultValueSql("GETDATE()");
        membership.HasOne(m => m.Member).WithMany(m => m.Memberships)
            .HasForeignKey(m => m.MemberId).OnDelete(DeleteBehavior.Cascade);
        membership.HasOne(m => m.Plan).WithMany(p => p.Memberships)
            .HasForeignKey(m => m.PlanId).OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureUser<T>(EntityTypeBuilder<T> user, string tableName) where T : GymUser
    {
        user.Property(u => u.Name).IsUnicode(false).HasMaxLength(50);
        user.Property(u => u.Phone).IsUnicode(false).HasMaxLength(11);
        user.HasIndex(u => u.Email).IsUnique();
        user.Property(u => u.CreatedAt).HasDefaultValueSql("GETDATE()");
        user.ComplexProperty(u => u.Address);
        user.ToTable(tableName, table =>
        {
            table.HasCheckConstraint($"CK_{tableName}_Email", "Email LIKE '_%@_%._%'");
            table.HasCheckConstraint($"CK_{tableName}_Phone",
                "LEN(Phone) = 11 AND LEFT(Phone, 3) IN ('010','011','012','015') AND Phone NOT LIKE '%[^0-9]%'");
        });
    }
}
