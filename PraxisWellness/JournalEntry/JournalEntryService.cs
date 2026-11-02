using System.ComponentModel.DataAnnotations;
using PraxisWellness.JournalEntry.Abstractions;

namespace PraxisWellness.JournalEntry;

public sealed class JournalEntryService(IJournalEntryRepo journalEntryRepo) : IJournalEntryService
{
    public void Create(Dtos.JournalEntryRequestDto journalEntryDraft)
    {
        switch (journalEntryDraft)
        {
            case { JournalEntryScore: < 0 or > 10 }:
                throw new ValidationException(
                    $"{nameof(journalEntryDraft.JournalEntryScore)} must be between 0 and 10");
            case { HoursOfSleep: < 0 or > 24 }:
                throw new ValidationException(
                    $"{nameof(journalEntryDraft.JournalEntryScore)} must be between 0 and 24");
        }

        journalEntryRepo.CreateAsync(journalEntryDraft);
    }
}