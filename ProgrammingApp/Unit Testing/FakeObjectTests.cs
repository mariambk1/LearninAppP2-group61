using ProgrammingApp;

namespace Unit_Testing;

public class FakeObjectTests
{
    private class FakeCommand : ICommand
    {
        private readonly string name;
        private readonly List<string> log;

        public FakeCommand(string name, List<string> log)
        {
            this.name = name;
            this.log = log;
        }

        public void Execute(Player player, List<string> trace)
        {
            log.Add(name);
        }
    }

    private class FakeImport : IProgramImport
    {
        public string RequestedPath;

        public CommandProgram ImportFromTextFile(string filePath)
        {
            RequestedPath = filePath;
            return new CommandProgram(
                "fake",
                new List<ICommand> { new MoveCommand(2) });
        }
    }

    [Fact]
    public void RepeatRunsBodyEachIteration()
    {
        var log = new List<string>();
        var repeat = new RepeatCommand(2, new List<ICommand>
        {
            new FakeCommand("A", log),
            new FakeCommand("B", log)
        });

        repeat.Execute(new Player(), new List<string>());

        Assert.Equal(new[] { "A", "B", "A", "B" }, log);
    }

    [Fact]
    public void ProgramRunsCommandsInOrder()
    {
        var log = new List<string>();
        var program = new CommandProgram("order", new List<ICommand>
        {
            new FakeCommand("first", log),
            new FakeCommand("second", log)
        });

        program.Execute(new Grid());

        Assert.Equal(new[] { "first", "second" }, log);
    }

    [Fact]
    public void FakeImportedProgramRuns()
    {
        IProgramImport import = new FakeImport();

        CommandProgram program = import.ImportFromTextFile("random.txt");
        var grid = new Grid();
        program.Execute(grid);

        Assert.Equal(2, grid.GetPlayer().position.X);
    }
}