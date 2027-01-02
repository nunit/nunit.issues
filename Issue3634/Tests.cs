using NUnit.Framework;

namespace Issue3634;

public class Tests
{
    [Test]
    public void Sync() => Assert.Pass();

    [Test]
    public async Task AsyncCompleted()
    {
        await Task.CompletedTask;
        Assert.Pass();
    }

    [Test]
    public async Task AsyncYield()
    {
        await Task.Yield();
        Assert.Pass();
    }

    // The test from the issue.
    [Test]
    public async Task AsyncDelay()
    {
        await Task.Delay(100);
        Assert.Pass();
    }
}
