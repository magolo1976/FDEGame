internal sealed record MissionSpec(string Title, string Objective, string Intro, string Lesson, string Prompt, string[] Hints, string Clue);
internal sealed record LabResult(bool Accepted, string Output, bool Done);
internal interface ILab
{
    LabResult Execute(string input);
}
