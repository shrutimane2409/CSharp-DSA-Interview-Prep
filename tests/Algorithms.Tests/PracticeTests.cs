using Algorithms;
using Xunit;

namespace Algorithms.Tests;

public class PracticeTests
{
    [Fact] public void FrequenciesCountsRepeatedValues()
    {
        var actual = Practice.Frequencies(new[] { -2, 4, -2 });
        Assert.Equal(2, actual[-2]);
        Assert.Equal(1, actual[4]);
        Assert.Empty(Practice.Frequencies(Array.Empty<int>()));
    }
    [Fact] public void PairRequiresTwoDistinctPositions()
    {
        Assert.True(Practice.HasPairWithSum(new[] { -1, 2, 4, 9 }, 8));
        Assert.False(Practice.HasPairWithSum(new[] { 4 }, 8));
        Assert.True(Practice.HasPairWithSum(new[] { int.MaxValue, int.MaxValue }, 2L * int.MaxValue));
    }
    [Fact] public void WindowsHandleNegativesAndInvalidWidth()
    {
        Assert.Equal(-3L, Practice.MaxWindowSum(new[] { -5, -2, -1 }, 2));
        Assert.Equal(7L, Practice.MaxWindowSum(new[] { 1, 3, 4, 0 }, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Practice.MaxWindowSum(new[] { 1 }, 0));
    }
    [Fact] public void LowerBoundFindsFirstDuplicateAndMissing()
    {
        Assert.Equal(1, Practice.LowerBound(new[] { 1, 3, 3, 5 }, 3));
        Assert.Equal(4, Practice.LowerBound(new[] { 1, 3, 3, 5 }, 6));
        Assert.Equal(0, Practice.LowerBound(Array.Empty<int>(), 3));
    }
    [Theory]
    [InlineData("", true)] [InlineData("([]{})", true)] [InlineData("([)]", false)]
    [InlineData("]", false)] [InlineData("(", false)] [InlineData("a", false)]
    public void BracketsRespectNesting(string value, bool expected) =>
        Assert.Equal(expected, Practice.BalancedBrackets(value));
    [Fact] public void BfsHandlesCyclesAndUnreachableNodes()
    {
        var graph = new Dictionary<int, int[]> { [1] = new[] { 2, 3 }, [2] = new[] { 1, 4 }, [3] = new[] { 4 } };
        Assert.Equal(2, Practice.ShortestHops(graph, 1, 4));
        Assert.Equal(0, Practice.ShortestHops(graph, 1, 1));
        Assert.Equal(-1, Practice.ShortestHops(graph, 1, 8));
    }
    [Fact] public void DynamicProgrammingCanChooseNoValues()
    {
        Assert.Equal(12L, Practice.MaxNonAdjacentSum(new[] { 2, 7, 9, 3, 1 }));
        Assert.Equal(0L, Practice.MaxNonAdjacentSum(new[] { -5, -1 }));
        Assert.Equal(0L, Practice.MaxNonAdjacentSum(Array.Empty<int>()));
    }
    [Fact] public void TreeHeightHandlesEmptyAndUnbalancedTrees()
    {
        Assert.Equal(0, Practice.Height(null));
        Assert.Equal(3, Practice.Height(new Practice.Node(1, new Practice.Node(2, new Practice.Node(3)))));
    }
}
