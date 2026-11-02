using PraxisWellness.JournalEntry.Dtos;

namespace PraxisWellness.JournalEntry.Abstractions;

public interface IJournalEntryRepo
{
    Task CreateAsync(JournalEntryRequestDto journalEntryDraft);
}