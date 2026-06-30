using Domain.Shared;
using Xunit;

namespace Shroomfall.UnitTests;

public class ChunkMathTests
{
  [Fact]
  public void ToChunk_WhenWorldPositionIsPositive_ReturnsExpectedChunkAndLocalCoordinates()
  {
    var result = ChunkMath.ToChunk(10, 15, 8);

    Assert.Equal((1, 1, 2, 7), result);
  }

  [Fact]
  public void ToChunk_WhenWorldPositionIsNegative_ReturnsAdjustedChunkAndLocalCoordinates()
  {
    var result = ChunkMath.ToChunk(-1, -1, 8);

    Assert.Equal((-1, -1, 7, 7), result);
  }

  [Fact]
  public void ToChunkOnly_WhenWorldPositionIsNegative_ReturnsAdjustedChunkCoordinates()
  {
    var result = ChunkMath.ToChunkOnly(-1, -1, 8);

    Assert.Equal((-1, -1), result);
  }
}
