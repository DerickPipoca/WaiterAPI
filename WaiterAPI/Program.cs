using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using WaiterAPI.Data;
using WaiterAPI.Filters;
using WaiterAPI.Models.DTOs;
using WaiterAPI.Services.Auth;
using WaiterAPI.Services.Dishes;
using WaiterAPI.Services.Orders;
using WaiterAPI.Services.Tables;
using WaiterAPI.Services.Waiters;
using WaiterAPI.Settings;
using WaiterAPI.Validators.Auth;
using WaiterAPI.Validators.Dishes;
using WaiterAPI.Validators.OrderDishes;
using WaiterAPI.Validators.Orders;
using WaiterAPI.Validators.Tables;
using WaiterAPI.Validators.Waiters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JWT"));

builder.Services.AddAuthentication(opt =>
{
    opt.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(opt =>
{
    var jwtSettings = builder.Configuration.GetSection("JWT").Get<JwtSettings>();
    var key = Encoding.ASCII.GetBytes(jwtSettings.Key);
    opt.TokenValidationParameters = new TokenValidationParameters
    {

        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});
builder.Services.AddMvc(options => options.Filters.Add(typeof(ExceptionFilter)));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Insert the JWT token: {token}",
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme {
                Reference = new OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddAuthorization();
builder.Services.AddControllers();

builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IDishService, DishService>();
builder.Services.AddScoped<IWaiterService, WaiterService>();
builder.Services.AddScoped<ITableService, TableService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IValidator<CreateLoginDTO>, RegisterValidator>();
builder.Services.AddScoped<IValidator<LoginDTO>, LoginValidator>();
builder.Services.AddScoped<IValidator<CreateDishDTO>, CreateDishValidator>();
builder.Services.AddScoped<IValidator<CreateTableDTO>, CreateTableValidator>();
builder.Services.AddScoped<IValidator<CreateWaiterDTO>, CreateWaiterValidator>();
builder.Services.AddScoped<IValidator<CreateOrderDTO>, CreateOrderValidator>();
builder.Services.AddScoped<IValidator<DishQuantityDTO>, OrderDishesValidator>();

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<WaiterDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

var app = builder.Build();

//Create First login if don't have any
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var dbContext = scope.ServiceProvider.GetService<WaiterDbContext>();
    if (!await dbContext.Logins.AnyAsync())
    {
        var waiterService = scope.ServiceProvider.GetRequiredService<IWaiterService>();
        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
        var waiterSettings = builder.Configuration.GetSection("InitialWaiterSettings");
        var adminSettings = builder.Configuration.GetSection("InitialAdminSettings");

        var waiterDTO = new CreateWaiterDTO
        {
            Name = waiterSettings["Name"],
            Salary = decimal.Parse(waiterSettings["Salary"]),
            Phone = waiterSettings["Phone"]
        };

        var waiter = await waiterService.PostWaiter(waiterDTO);

        var adminDTO = new CreateLoginDTO
        {
            Username = adminSettings["Username"],
            Password = adminSettings["Password"],
            Role = adminSettings["Role"],
            WaiterId = waiter.Id
        };

        await authService.RegisterUser(adminDTO);
    }
}

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();