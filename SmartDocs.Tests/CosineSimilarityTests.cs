using SmartDocs.Application.Services;

namespace SmartDocs.Tests;

public class CosineSimilarityTests
{
    [Fact]
    public void IdenticalVectors_ShouldReturnOne()
    {
        var first = new float[] { 1, 0 };
        var second = new float[] { 1, 0 };
        var score = CosineSimilarity.Calculate(first, second);
        Assert.Equal(1.0, score, precision: 3);
    }

    [Fact]
    public void PerpendicularVectors_ShouldReturnZero()
    {
        var first = new float[] { 1, 0 };
        var second = new float[] { 0, 1 };
        var score = CosineSimilarity.Calculate(first, second);
        Assert.Equal(0.0, score, precision: 3);
    }

    [Fact]
    public void OppositeVectors_ShouldReturnMinusOne()
    {
        var first = new float[] { 1, 0 };
        var second = new float[] { -1, 0 };
        var score = CosineSimilarity.Calculate(first, second);
        Assert.Equal(-1.0, score, precision: 3);
    }

    [Fact]
    public void ZeroVector_ShouldReturnZero()
    {
        var first = new float[] { 0, 0 };
        var second = new float[] { 1, 1 };
        var score = CosineSimilarity.Calculate(first, second);
        Assert.Equal(0.0, score, precision: 3);
    }
}