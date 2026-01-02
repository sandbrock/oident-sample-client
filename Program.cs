using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

var builder = WebApplication.CreateBuilder(args);

// Add authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie()
.AddOpenIdConnect(options =>
{
    options.Authority = "https://localhost:5001";
    options.ClientId = "sample-client";
    options.ClientSecret = "sample-secret";
    options.ResponseType = OpenIdConnectResponseType.Code;
    options.SaveTokens = true;
    options.GetClaimsFromUserInfoEndpoint = true;
    options.Scope.Add("openid");
    options.Scope.Add("profile");
    options.Scope.Add("email");
    options.UsePkce = true;
});

builder.Services.AddRazorPages();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

// Simple endpoints for demonstration
app.MapGet("/", () => Results.Content(@"
<!DOCTYPE html>
<html>
<head><title>OIdentNetLib Sample Client</title></head>
<body>
    <h1>OIdentNetLib Sample Client</h1>
    <p><a href='/login'>Login with Authorization Code + PKCE</a></p>
    <p><a href='/device'>Device Authorization Flow</a></p>
    <p><a href='/protected'>Protected Resource</a></p>
</body>
</html>", "text/html"));

app.MapGet("/login", () => Results.Challenge(new() { RedirectUri = "/protected" }));

app.MapGet("/protected", (HttpContext ctx) =>
{
    if (!ctx.User.Identity?.IsAuthenticated ?? true)
        return Results.Redirect("/login");
    
    var claims = ctx.User.Claims.Select(c => $"{c.Type}: {c.Value}");
    return Results.Content($@"
<!DOCTYPE html>
<html>
<head><title>Protected Resource</title></head>
<body>
    <h1>Protected Resource</h1>
    <h2>Claims:</h2>
    <ul>
        {string.Join("", claims.Select(c => $"<li>{c}</li>"))}
    </ul>
    <p><a href='/logout'>Logout</a></p>
</body>
</html>", "text/html");
});

app.MapGet("/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/");
});

app.MapGet("/device", () => Results.Content(@"
<!DOCTYPE html>
<html>
<head><title>Device Authorization Flow</title></head>
<body>
    <h1>Device Authorization Flow</h1>
    <p>This demonstrates the device authorization flow for input-constrained devices.</p>
    <button onclick='startDeviceFlow()'>Start Device Flow</button>
    <div id='result'></div>
    <script>
        async function startDeviceFlow() {
            const response = await fetch('https://localhost:5001/oauth/device_authorization', {
                method: 'POST',
                headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                body: 'client_id=sample-client&scope=openid profile'
            });
            const data = await response.json();
            document.getElementById('result').innerHTML = `
                <p>Go to: <a href='${data.verification_uri_complete}' target='_blank'>${data.verification_uri}</a></p>
                <p>Enter code: <strong>${data.user_code}</strong></p>
                <p>Polling for authorization...</p>
            `;
        }
    </script>
</body>
</html>", "text/html"));

app.Run();
