using FootballClub.Domain;
using Microsoft.EntityFrameworkCore;
namespace FootballClub.Infrastructure.Data;
public class ClubContext(DbContextOptions<ClubContext> options) : DbContext(options)
{
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<Goal> Goals => Set<Goal>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Player>().HasOne(x => x.Team).WithMany(x => x.Players).HasForeignKey(x => x.TeamId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Match>().HasOne(x => x.Team).WithMany(x => x.Matches).HasForeignKey(x => x.TeamId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Goal>().HasOne(x => x.Match).WithMany(x => x.Goals).HasForeignKey(x => x.MatchId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Goal>().HasOne(x => x.Scorer).WithMany(x => x.ScoredGoals).HasForeignKey(x => x.ScorerId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Goal>().HasOne(x => x.Assister).WithMany(x => x.Assists).HasForeignKey(x => x.AssisterId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Player>().HasIndex(x => new { x.TeamId, x.Number }).IsUnique();
    }
}
