using Microsoft.EntityFrameworkCore;
using PraxisWellness.JournalEntry.Abstractions;
using PraxisWellness.JournalEntry.Dtos;

namespace PraxisWellness.JournalEntry.Persistence;

public sealed class JournalEntryRepo(JournalEntryDbContext dbContext) : IJournalEntryRepo
{
    public async Task CreateAsync(Dtos.JournalEntryRequestDto journalEntryDraft)
    {
        var journalEntryEntity = journalEntryDraft.ToJournalEntryEntity();

        await dbContext.JournalEntries.AddAsync(journalEntryEntity);
        await dbContext.SaveChangesAsync();
    }
}