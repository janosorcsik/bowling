namespace bowling.test;

public class BowlingTests
{
    [Fact]
    public void WithoutSpareOrStrike()
    {
        var list = new List<int>
        {
            1, 2,
            3, 4,
            5, 3
        };

        const int expected = 1 + 2 + 3 + 4 + 5 + 3;

        var actual = new Bowling(list).Score();
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WithSpare()
    {
        var list = new List<int>
        {
            1, 2,
            3, 7,
            5, 3
        };

        const int expected = 1 + 2 + 3 + 7 + (5) + 5 + 3;

        var actual = new Bowling(list).Score();
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WithStrike()
    {
        var list = new List<int>
        {
            1, 2,
            10,
            5, 3
        };

        const int expected = 1 + 2 + 10 + (5 + 3) + 5 + 3;

        var actual = new Bowling(list).Score();
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WithDoubleStrike()
    {
        var list = new List<int>
        {
            10,
            10,
            5, 3
        };

        const int expected = 10 + (10) + 10 + (5 + 3) + 5 + 3;

        var actual = new Bowling(list).Score();
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WithDoubleSpare()
    {
        var list = new List<int>
        {
            3, 7,
            2, 8,
            5, 3
        };

        const int expected = 3 + 7 + (2) + 2 + 8 + (5) + 5 + 3;

        var actual = new Bowling(list).Score();
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void WithSpareAndStrike()
    {
        var list = new List<int>
        {
            3, 7,
            10,
            5, 3
        };

        const int expected = 3 + 7 + (10) + 10 + (5 + 3) + 5 + 3;

        var actual = new Bowling(list).Score();
        Assert.Equal(expected, actual);
    }
}
