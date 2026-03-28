using System.Security.Claims;

namespace DotNet10.SampleApp.Web.Services;

public interface IDemoUserStore
{
    DemoUser? Validate(string userName, string password);
    DemoUser? Find(string userName);
}

public sealed class DemoUserStore : IDemoUserStore
{
    private static readonly IReadOnlyDictionary<string, DemoUser> Users = new Dictionary<string, DemoUser>(StringComparer.OrdinalIgnoreCase)
    {
        ["admin"] = new DemoUser("admin", "Pass123$", "Operations Admin", "admin@mvcbook.local", "Admin"),
        ["reader"] = new DemoUser("reader", "Pass123$", "Book Reader", "reader@mvcbook.local", "Reader")
    };

    public DemoUser? Validate(string userName, string password)
    {
        return Users.TryGetValue(userName, out var user) && user.Password == password ? user : null;
    }

    public DemoUser? Find(string userName)
    {
        return Users.TryGetValue(userName, out var user) ? user : null;
    }
}

public sealed record DemoUser(string UserName, string Password, string DisplayName, string Email, string Role)
{
    public IReadOnlyList<Claim> ToClaims() =>
    [
        new Claim(ClaimTypes.Name, DisplayName),
        new Claim(ClaimTypes.NameIdentifier, UserName),
        new Claim(ClaimTypes.Email, Email),
        new Claim(ClaimTypes.Role, Role)
    ];
}
