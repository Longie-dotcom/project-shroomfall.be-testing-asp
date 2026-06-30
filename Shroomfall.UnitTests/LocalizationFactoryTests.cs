using Domain.Definition.LocalizationDomain;
using Domain.Shared;
using Xunit;

namespace Shroomfall.UnitTests;

public class LocalizationFactoryTests
{
  [Fact]
  public void ForAttribute_UsesParameterPrefixAndLowercaseKey()
  {
    var result = LocalizationFactory.ForAttribute("Attack_Damage");

    Assert.Equal("parameter.attack_damage.name", result.NameKey);
    Assert.Equal("parameter.attack_damage.description", result.DescriptionKey);
  }

  [Fact]
  public void ForItem_UsesItemPrefixAndLowercaseKey()
  {
    var result = LocalizationFactory.ForItem("Iron_Sword");

    Assert.Equal("item.iron_sword.name", result.NameKey);
    Assert.Equal("item.iron_sword.description", result.DescriptionKey);
  }

  [Fact]
  public void ForEntity_HandlesEmptyInputByUsingUnknownFallback()
  {
    var result = LocalizationFactory.ForEntity(" ");

    Assert.Equal("entity.unknown.name", result.NameKey);
    Assert.Equal("entity.unknown.description", result.DescriptionKey);
  }
}
