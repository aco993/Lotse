namespace Lotse.Web.Services;

/// <summary>
/// The notes a learner writes in the 20 minutes before the oral exam, per simulation, for this circuit. In the exam
/// the notes go into the room; here they stay visible above Teil 2 and Teil 3 of the same simulation. Not stored:
/// they are a scrap of paper, not a result.
/// </summary>
public sealed class TelcPrepNotes
{
    private readonly Dictionary<Guid, string> _notes = [];

    public string Get(Guid simulation) => _notes.GetValueOrDefault(simulation, "");

    public void Set(Guid simulation, string text) => _notes[simulation] = text;
}
