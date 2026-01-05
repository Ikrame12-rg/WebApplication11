using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebApplication11.Data;
using WebApplication11.GraphQL;
using WebApplication11.Services;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------
// Database (SQLite)
// ----------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=tournament.db"));

// ----------------------------
// Services
// ----------------------------
builder.Services.AddSingleton<JwtService>();

// ----------------------------
// GraphQL
// ----------------------------
builder.Services
    .AddGraphQLServer()
    .AddAuthorization()
    .AddQueryType<Queries>()
    .AddMutationType<Mutations>();

// ----------------------------
// Authentication (JWT)
// ----------------------------
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes("SUPER_SECRET_KEY_123"))
        };
    });

// ----------------------------
// App pipeline
// ----------------------------
var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapGraphQL();

app.Run();
