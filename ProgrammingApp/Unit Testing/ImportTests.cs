using ProgrammingApp;
namespace Unit_Testing;

public class FileImportTests
{
    private static List<ICommand> Parse(string text)
    {
        string[] lines = text.Split('\n');
        int lineIndex = 0;

        return new FileImport().ReadCommands(lines, ref lineIndex, 0);
    }

    [Fact]
    public void ParsesMoveSteps()
    {
        var commands = Parse("Move 3");
        var move = Assert.IsType<MoveCommand>(Assert.Single(commands));

        Assert.Equal(3, move.Steps);
    }

    [Theory]
    [InlineData("Turn Left", TurnDirection.Left)]
    [InlineData("Turn Right", TurnDirection.Right)]
    public void ParsesTurnDirection(
        string text,
        TurnDirection expectedDirection)
    {
        var commands = Parse(text);
        var turn = Assert.IsType<TurnCommand>(Assert.Single(commands));

        Assert.Equal(expectedDirection, turn.Direction);
    }

    [Fact]
    public void ParsesRepeatCount()
    {
        var commands = Parse("Repeat 3 times\n" + "    Move 1");
        var repeat =Assert.IsType<RepeatCommand>(Assert.Single(commands));

        Assert.Equal(3, repeat.Times);
    }

    [Fact]
    public void ParsesRepeatBody()
    {
        var commands = Parse("Repeat 3 times\n" + "    Move 2");
        var repeat = Assert.IsType<RepeatCommand>(Assert.Single(commands));
        var move = Assert.IsType<MoveCommand>(Assert.Single(repeat.Commands));

        Assert.Equal(2, move.Steps);
    }

    [Theory]
    [InlineData("WallAhead", RepeatUntilCondition.WallAhead)]
    [InlineData("GridEdge", RepeatUntilCondition.GridEdge)]
    public void ParsesRepeatUntilCondition(string conditionText, RepeatUntilCondition expectedCondition)
    {
        var commands = Parse($"RepeatUntil {conditionText}\n" + "    Move 1");
        var until =Assert.IsType<RepeatUntilCommand>(Assert.Single(commands));

        Assert.Equal(expectedCondition, until.Condition);
    }

    [Fact]
    public void ParsesNestedRepeatUntilBody()
    {
        var commands = Parse("Repeat 2 times\n" + "    RepeatUntil WallAhead\n" + "        Move 4");
        var repeat = Assert.IsType<RepeatCommand>(Assert.Single(commands));
        var until = Assert.IsType<RepeatUntilCommand>(Assert.Single(repeat.Commands));
        var move =Assert.IsType<MoveCommand>(Assert.Single(until.Commands));

        Assert.Equal(4, move.Steps);
    }

    [Theory]
    [InlineData("Jump 1")]
    [InlineData("RepeatUntil UnknownCondition\n    Move 1")]
    [InlineData("Repeat 2 times\n  Move 1")]
    [InlineData("Repeat 2 times")]
    public void InvalidProgramThrowsFormatException(string text)
    {
        Assert.Throws<FormatException>(() => Parse(text));
    }

    private static string TempFile(params string[] lines)
    {
        string path = Path.GetTempFileName();
        File.WriteAllLines(path, lines);
        return path;
    }


    [Fact]
    public void ImportAndRunProgram()
    {
        string path = TempFile("Repeat 4 times", "    Move 2", "    Turn Right");

        CommandProgram program = new FileImport().ImportFromTextFile(path);
        var grid = new Grid();
        program.Execute(grid);

        Assert.Equal(8, grid.GetTrace().Count);
        Assert.Equal((0, 0), (grid.GetPlayer().Position.X, grid.GetPlayer().Position.Y));
    }

    [Fact]
    public void InvalidFileHasLineNumber()
    {
        string path = TempFile("Move 1", "Turn Left", "Fly 3");

        var exception = Assert.Throws<FormatException>(
            () => new FileImport().ImportFromTextFile(path));

        Assert.Contains("line 3", exception.Message);
    }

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

    [Fact]
    public void ReachingTargetSolvesExercise()
    {
        var grid = new Grid();
        grid.LoadExercise(TempFile("oooo", "o+oo", "ooox"));

        string program = TempFile("Move 3", "Turn Right", "Move 2");

        new FileImport().ImportFromTextFile(program).Execute(grid);

        Assert.True(grid.IsSuccessful());
    }

}