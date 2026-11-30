using AssetSphere.Helpers;
using Xunit;

namespace AssetSphere.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void HashPassword_ThenVerify_Succeeds()
    {
        var (hash, salt) = PasswordHasher.HashPassword("Secret@123");
        Assert.True(PasswordHasher.VerifyPassword("Secret@123", hash, salt));
    }

    [Fact]
    public void VerifyPassword_WrongPassword_Fails()
    {
        var (hash, salt) = PasswordHasher.HashPassword("Secret@123");
        Assert.False(PasswordHasher.VerifyPassword("WrongPassword", hash, salt));
    }

    [Theory]
    [InlineData("short1!", false)]        // too short
    [InlineData("alllowercase1!", false)]  // no uppercase
    [InlineData("ALLUPPERCASE1!", false)]  // no lowercase
    [InlineData("NoDigitsHere!", false)]   // no digit
    [InlineData("NoSpecial123", false)]    // no special char
    [InlineData("Valid@Pass1", true)]
    public void IsPolicyCompliant_EnforcesAllRules(string password, bool expected)
    {
        Assert.Equal(expected, PasswordHasher.IsPolicyCompliant(password, out _));
    }
}
