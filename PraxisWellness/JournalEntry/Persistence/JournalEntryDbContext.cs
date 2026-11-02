using Microsoft.EntityFrameworkCore;

namespace PraxisWellness.JournalEntry.Persistence;

public sealed class JournalEntryDbContext(DbContextOptions<JournalEntryDbContext> options) : DbContext(options)
{
    public DbSet<Data.JournalEntry> JournalEntries { get; set; }
}