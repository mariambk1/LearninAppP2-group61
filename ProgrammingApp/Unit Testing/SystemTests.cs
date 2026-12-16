using ProgrammingApp;

namespace Unit_Testing;

public class SystemTests
{
    private static string TempFile(params string[] lines)
    {
        string path = Path.GetTempFileName();
        File.WriteAllLines(path, lines);
        return path;
    }

    // User story 1: As a user I want to import a program from a text file and run it,
    // to see where my character ends.
    [Fact]
    public void ImportAndRunProgram()
    {
        string path = TempFile("Repeat 4 times", "    Move 2", "    Turn Right");

        CommandProgram program = new FileImport().ImportFromTextFile(path);
        var grid = new Grid();
        program.Execute(grid);

        Assert.Equal(8, grid.GetTrace().Count);
        Assert.Equal((0, 0), (grid.GetPlayer().position.X, grid.GetPlayer().position.Y));
    }

    // User story 2: As a user I want a clear error when my file is wrong, so I can fix it.
    [Fact]
    public void InvalidFileHasLineNumber()
    {
        string path = TempFile("Move 1", "Turn Left", "Fly 3");

        var exception = Assert.Throws<FormatException>(
            () => new FileImport().ImportFromTextFile(path));

        Assert.Contains("line 3", exception.Message);
    }

    // User story 3: As a user I want to see the metrics of my program.
    [Fact]
    public void ImportedProgramMetrics()
    {
        string path = TempFile(
            "Repeat 2 times",
            "    Repeat 3 times",
            "        Move 1",
            "    Turn Left");

        var metrics = new Metrics(
            new FileImport().ImportFromTextFile(path).Commands);

        Assert.Equal(4, metrics.CommandCount);
        Assert.Equal(2, metrics.MaxNestingLevel);
        Assert.Equal(2, metrics.RepeatCount);
    }

    // User story 4: As a user I want to solve an exercise by reaching the target.
    [Fact]
    public void ReachingTargetSolvesExercise()
    {
        var grid = new Grid();
        grid.LoadExercise(TempFile("oooo", "o+oo", "ooox"));

        string program = TempFile("Move 3", "Turn Right", "Move 2");

        new FileImport().ImportFromTextFile(program).Execute(grid);

        Assert.True(grid.IsSuccessful());
    }

    // User story 5: As a user I want to be told when my program runs into a wall.
    [Fact]
    public void WallErrorKeepsTrace()
    {
        var grid = new Grid();
        grid.LoadExercise(TempFile("oo+o", "oooo"));

        string program = TempFile("Move 1", "Turn Left", "Turn Right", "Move 3");

        var imported = new FileImport().ImportFromTextFile(program);

        Assert.Throws<WallAheadError>(() => imported.Execute(grid));

        Assert.Equal(
            new[] { "Move 1", "Turn left", "Turn right" },
            grid.GetTrace());
        Assert.False(grid.IsSuccessful());
    }

    // User story 6: As a user I want a loop that stops at a wall,
    // so I don't have to count steps.
    [Fact]
    public void RepeatUntilWallStops()
    {
        var grid = new Grid();
        grid.LoadExercise(TempFile("oooooo+", "ooooooo"));

        string program = TempFile("RepeatUntil WallAhead", "    Move 1");

        new FileImport().ImportFromTextFile(program).Execute(grid);

        Assert.Equal((5, 0), (grid.GetPlayer().position.X, grid.GetPlayer().position.Y));
    }
}