namespace bowling;

public record Bowling(IReadOnlyList<int> Rolls)
{
    private record Frame(int First, int Second);

    private const int AllPins = 10;

    public int Score()
    {
        var frames = new List<Frame>();
        for (var i = 0; i < Rolls.Count; i++)
        {
            if (Rolls[i] == AllPins)
            {
                frames.Add(new Frame(AllPins, 0));
            }
            else
            {
                var nextIndex = i + 1;
                if (nextIndex >= Rolls.Count)
                {
                    break;
                }

                frames.Add(new Frame(Rolls[i], Rolls[nextIndex]));
                i = nextIndex;
            }
        }

        var sum = 0;
        for (var i = 0; i < frames.Count; i++)
        {
            var frame = frames[i];
            var sumOfFrames = frame.First + frame.Second;
            if (frame.First == AllPins)
            {
                var nextFrame = GetNext(frames, i + 1);
                sum += (nextFrame.First + nextFrame.Second);
            }
            else
            {
                if (sumOfFrames == AllPins)
                {
                    var nextFrame = GetNext(frames, i + 1);
                    sum += nextFrame.First;
                }
            }

            sum += sumOfFrames;
        }

        return sum;
    }

    private static Frame GetNext(IReadOnlyList<Frame> frames, int nextIndex)
    {
        return nextIndex < frames.Count ? frames[nextIndex] : new Frame(0, 0);
    }
}
