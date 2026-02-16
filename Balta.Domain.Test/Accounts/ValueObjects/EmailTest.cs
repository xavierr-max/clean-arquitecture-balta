using Balta.Domain.Accounts.ValueObjects;

namespace Balta.Domain.Test.Accounts.ValueObjects;

public class EmailTest
{
    [Theory]
    [InlineData("test@balta.io")]
    [InlineData("test@gmail.com")]
    [InlineData("test@hotmail.com")]
    public void ShouldCreateAnEmail(string address)
    {
        var email = Email.Create(address);
        Assert.Equal(address, email.Address);
    }
}