using Balta.Domain.Accounts.ValueObjects;
using Balta.Domain.Accounts.ValueObjects.Exceptions;

namespace Balta.Domain.Test.Accounts.ValueObjects;

public class NameTest
{
    //private readonly Name _name = new("Andre", "Baltieri");
    private readonly Name _name = Name.Create("Andre", "Baltieri");

    [Fact]
    public void ShouldOverrideToStringMethod()
    {
        Assert.Equal("Andre Baltieri", _name.ToString());
    }

    [Fact]
    public void ShouldImplicitConvertStringToName()
    {
        string data = _name;
        Assert.Equal("Andre Baltieri", data);
    }

    [Fact]
    public void ShouldCreateNewName()
    {
        var name = Name.Create("Andre", "Baltieri");
        Assert.Equal(_name, name);
    }

    [Fact]
    public void ShouldFailFirstNameLengthIsNotValid()
    {
        Assert.Throws<InvalidFirstNameLengthException>(
            () => Name.Create("A", "Baltieri"));
    }
    
    [Fact]
    public void ShouldFailLastNameLengthIsNotValid()
    {
        Assert.Throws<InvalidFirstNameLengthException>(
            () => Name.Create("Andre", "B"));
    }
}