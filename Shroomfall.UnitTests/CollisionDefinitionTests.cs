using Contract.Enum.EntityDomain;
using Domain.Definition.EntityDomain.Component;
using Domain.Shared.DomainException;
using Xunit;

namespace Shroomfall.UnitTests;

public class CollisionDefinitionTests
{
  [Fact]
  public void Constructor_WithValidBoxShape_CreatesDefinition()
  {
    var definition = new CollisionDefinition(
        Guid.NewGuid(),
        "entity_1",
        CollisionShapeType.Box,
        width: 4,
        height: 2,
        radius: 0,
        isBlocking: true,
        layer: CollisionLayer.World,
        mask: CollisionLayer.World);

    Assert.Equal(CollisionShapeType.Box, definition.ShapeType);
    Assert.True(definition.IsBlocking);
    Assert.Equal(4f, definition.Width);
    Assert.Equal(2f, definition.Height);
  }

  [Fact]
  public void Constructor_WithNegativeWidth_ThrowsBadRequest()
  {
    var ex = Assert.Throws<BadRequest>(() => new CollisionDefinition(
        Guid.NewGuid(),
        "entity_1",
        CollisionShapeType.Box,
        width: -1,
        height: 2,
        radius: 0,
        isBlocking: true,
        layer: CollisionLayer.World,
        mask: CollisionLayer.World));

    Assert.Contains("Width cannot be negative", ex.Message);
  }

  [Fact]
  public void Constructor_WithCircleShapeAndZeroRadius_ThrowsBadRequest()
  {
    var ex = Assert.Throws<BadRequest>(() => new CollisionDefinition(
        Guid.NewGuid(),
        "entity_1",
        CollisionShapeType.Circle,
        width: 0,
        height: 0,
        radius: 0,
        isBlocking: true,
        layer: CollisionLayer.World,
        mask: CollisionLayer.World));

    Assert.Contains("Circle requires a radius greater than 0", ex.Message);
  }
}
