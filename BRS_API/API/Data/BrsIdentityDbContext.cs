using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BRS_API.Data;

public class BrsIdentityDbContext : IdentityDbContext<BrsUser, IdentityRole, string>
{
    public BrsIdentityDbContext(DbContextOptions<BrsIdentityDbContext> options)
        : base(options)
    {
    }

    public DbSet<ProgramEntity> Programs { get; set; }
    public DbSet<ProgramUserEntity> ProgramUsers { get; set; }
    public DbSet<UserAccountPreferenceEntity> UserAccountPreferences { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<BrsUser>(entity =>
        {
            entity.Property(u => u.FirstName).HasMaxLength(50);
            entity.Property(u => u.LastName).HasMaxLength(50);
            entity.Property(u => u.PartnerToken).HasMaxLength(256);
            entity.Property(u => u.LegacyUserId);
        });

        builder.Entity<ProgramUserEntity>(entity =>
        {
            entity.HasKey(pu => new { pu.ProgramId, pu.UserAccountId });

            entity.HasOne(pu => pu.Program)
                .WithMany(p => p.ProgramUsers)
                .HasForeignKey(pu => pu.ProgramId);
        });

        builder.Entity<UserAccountPreferenceEntity>(entity =>
        {
            entity.HasIndex(p => p.UserAccountId);
        });
    }
}
