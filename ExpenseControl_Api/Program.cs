using ExpenseControl_Api.Application.Interface.Connection;
using ExpenseControl_Api.Application.Interface.Repository;
using ExpenseControl_Api.Application.Interface.Services;
using ExpenseControl_Api.Application.options;
using ExpenseControl_Api.Application.Repository;
using ExpenseControl_Api.Application.Services;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Controllers / Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// IConnectionFactory — registra passando a connection string do appsettings.json
builder.Services.AddSingleton<IConnectionFactory>(sp =>
    new SqlConnectionFactory(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não encontrada.")
    )
);

// (Opcional) Se algum serviço ainda injeta IDbConnection direto, crie por request via factory
builder.Services.AddScoped<IDbConnection>(sp =>
    sp.GetRequiredService<IConnectionFactory>().Create()
);

// JWT options
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)); // appsettings: Jwt:SecretKey

builder.Services
    .AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

// DI das camadas
builder.Services.AddScoped<IUserService, UsersService>();
builder.Services.AddScoped<IUsersRepository, UsersRepository>();
builder.Services.AddScoped<IExpensesService, ExpensesService>();
builder.Services.AddScoped<IExpensesRepository, ExpensesRepository>();
builder.Services.AddScoped<IGeralDataService, GeralDataService>();
builder.Services.AddScoped<IGeralDataRepository, GeralDataRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ORDEM IMPORTA
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
