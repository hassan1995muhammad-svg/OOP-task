public class ResultTests
{
    [Fact]
    public void Result_InitializesWithGivenValue()
    {
        var r = new Result(42);
        Assert.Equal(42, r.Value);
    }
}

public class IncrementCmdTests
{
    [Fact]
    public void Run_IncrementsValueByOne()
    {
        var r = new Result(5);
        var cmd = new IncrementCmd();
        cmd.Run(r);
        Assert.Equal(6, r.Value);
    }

    [Fact]
    public void Undo_DecrementsValueByOne()
    {
        var r = new Result(6);
        var cmd = new IncrementCmd();
        cmd.Undo(r);
        Assert.Equal(5, r.Value);
    }

    [Fact]
    public void RunThenUndo_RestoresOriginalValue()
    {
        var r = new Result(10);
        var cmd = new IncrementCmd();
        cmd.Run(r);
        cmd.Undo(r);
        Assert.Equal(10, r.Value);
    }
}

public class DecrementCmdTests
{
    [Fact]
    public void Run_DecrementsValueByOne()
    {
        var r = new Result(5);
        var cmd = new DecrementCmd();
        cmd.Run(r);
        Assert.Equal(4, r.Value);
    }

    [Fact]
    public void Undo_IncrementsValueByOne()
    {
        var r = new Result(4);
        var cmd = new DecrementCmd();
        cmd.Undo(r);
        Assert.Equal(5, r.Value);
    }

    [Fact]
    public void RunThenUndo_RestoresOriginalValue()
    {
        var r = new Result(10);
        var cmd = new DecrementCmd();
        cmd.Run(r);
        cmd.Undo(r);
        Assert.Equal(10, r.Value);
    }
}

public class DoubleCmdTests
{
    [Fact]
    public void Run_DoublesTheValue()
    {
        var r = new Result(5);
        var cmd = new DoubleCmd();
        cmd.Run(r);
        Assert.Equal(10, r.Value);
    }

    [Fact]
    public void Undo_HalvesTheValue()
    {
        var r = new Result(10);
        var cmd = new DoubleCmd();
        cmd.Undo(r);
        Assert.Equal(5, r.Value);
    }

    [Fact]
    public void RunThenUndo_RestoresOriginalValue()
    {
        var r = new Result(6);
        var cmd = new DoubleCmd();
        cmd.Run(r);
        cmd.Undo(r);
        Assert.Equal(6, r.Value);
    }
}

public class RandAddCmdTests
{
    [Fact]
    public void Run_IncreasesValueByPositiveAmount()
    {
        var r = new Result(10);
        var cmd = new RandAddCmd();
        cmd.Run(r);
        Assert.True(r.Value > 10);
    }

    [Fact]
    public void RunThenUndo_RestoresOriginalValue()
    {
        var r = new Result(10);
        var cmd = new RandAddCmd();
        cmd.Run(r);
        cmd.Undo(r);
        Assert.Equal(10, r.Value);
    }

}
