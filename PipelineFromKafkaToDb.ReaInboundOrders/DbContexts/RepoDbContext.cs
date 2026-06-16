using Microsoft.EntityFrameworkCore;

namespace PipelineFromKafkaToDb.ReaInboundOrders.DbContexts;

public class RepoDbContext : DbContext
{
    public RepoDbContext(DbContextOptions<RepoDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

    }
}
