using PraxisWellness.JournalEntry.Data;

namespace PraxisWellness.JournalEntry.Dtos;

public sealed class JournalEntryRequestDto(Data.JournalEntry JournalEntry)
{
    public DateTimeOffset Timestamp { get; set; }

    public int JournalEntryScore { get; set; }

    public bool MorningMedsTaken { get; set; }

    public bool AfternoonMedsTaken { get; set; }

    public bool EveningMedsTaken { get; set; }

    public StressLevel StressLevel { get; set; }

    public EnergyLevel EnergyLevel { get; set; }

    public MentalSymptoms MentalSymptoms { get; set; }

    public PhysicalSymptoms PhysicalSymptoms { get; set; }

    public string Notes { get; set; }

    public Mood Mood { get; set; }

    public int HoursOfSleep { get; set; }

    public string[] Emotions { get; set; } = [];

    public Data.JournalEntry ToJournalEntryEntity()
    {
        return new Data.JournalEntry(Guid.Empty,
            Timestamp,
            JournalEntryScore,
            MorningMedsTaken,
            AfternoonMedsTaken,
            EveningMedsTaken,
            StressLevel,
            EnergyLevel,
            MentalSymptoms,
            PhysicalSymptoms,
            Notes,
            Mood,
            HoursOfSleep,
            Emotions
        );
    }
}