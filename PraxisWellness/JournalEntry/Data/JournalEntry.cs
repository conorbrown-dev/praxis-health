using PraxisWellness.JournalEntry.Dtos;

namespace PraxisWellness.JournalEntry.Data;

public sealed class JournalEntry(
    Guid Id,
    DateTimeOffset Timestamp,
    int JournalEntryScore,
    bool MorningMedsTaken,
    bool AfternoonMedsTaken,
    bool EveningMedsTaken,
    StressLevel StressLevel,
    EnergyLevel EnergyLevel,
    MentalSymptoms MentalSymptoms,
    PhysicalSymptoms PhysicalSymptoms,
    string Notes,
    Mood Mood,
    int HoursOfSleep,
    string[] Emotions)
{

    public static JournalEntry FromRequestDto(JournalEntryRequestDto journalEntryRequestDto)
    {
        return new JournalEntry(Guid.Empty,
            journalEntryRequestDto.Timestamp,
            journalEntryRequestDto.JournalEntryScore,
            journalEntryRequestDto.MorningMedsTaken,
            journalEntryRequestDto.AfternoonMedsTaken,
            journalEntryRequestDto.EveningMedsTaken,
            journalEntryRequestDto.StressLevel,
            journalEntryRequestDto.EnergyLevel,
            journalEntryRequestDto.MentalSymptoms,
            journalEntryRequestDto.PhysicalSymptoms,
            journalEntryRequestDto.Notes,
            journalEntryRequestDto.Mood,
            journalEntryRequestDto.HoursOfSleep,
            journalEntryRequestDto.Emotions
        );
    }
}