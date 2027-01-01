using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using OrderService.Api.ExceptionHandlers;
using OrderService.Application.Interfaces.ExternalService;
using OrderService.Application.Interfaces.Repositories.CartRepository;
using OrderService.Application.Interfaces.Repositories.OrderRepository;
using OrderService.Application.Interfaces.Repositories.WishlistRepository;
using OrderService.Application.Interfaces.Services.CartService;
using OrderService.Application.Interfaces.Services.OrderService;
using OrderService.Application.Interfaces.Services.WishlistService;
using OrderService.Application.Mapping;
using OrderService.Application.Services;
using OrderService.Application.Services.CartService;
using OrderService.Application.Services.OrderService;
using OrderService.Application.Services.OrderServices;
using OrderService.Application.Services.WishlistService;
using OrderService.Infrastructure.ExternalService;
using OrderService.Infrastructure.Persistence;
using OrderService.Infrastructure.Persistence.Repositories.CartRepository;
using OrderService.Infrastructure.Persistence.Repositories.OrderRepository;
using OrderService.Infrastructure.Persistence.Repositories.WishlistRepository;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen(options =>
{
// Define JWT Bearer authentication
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

// Apply JWT authentication to API endpoints
options.AddSecurityRequirement(document =>
    new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var jwtSettings = builder.Configuration.GetSection("JwtSettings");

var secretKey = jwtSettings["SecretKey"] ??
    throw new InvalidOperationException("JwtSecretKey is missing ");

//Jwt configuration
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

//Registering DbContext
builder.Services.AddDbContext<OrderDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultString")));

//registering services
builder.Services.AddScoped<ICartRepository,CartRepository>();
builder.Services.AddScoped<ICartService,CartService>();

//Registering HttpClient
builder.Services.AddHttpClient<IProductServiceClient, ProductServiceClient>(
    client =>
    {
        client.BaseAddress = new Uri(
            builder.Configuration["ServiceUrls:ProductService"]!);
    }).AddStandardResilienceHandler(options =>
    {
        options.Retry.MaxRetryAttempts = 2;
        options.Retry.Delay = TimeSpan.FromSeconds(1);
        options.Retry.DisableForUnsafeHttpMethods();

        options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(5);
        options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(20);
    });

builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient<IUserServiceClient, UserServiceClient>(
    client =>
    {
        client.BaseAddress = new Uri(
            builder.Configuration["ServiceUrls:UserService"]!);
    }).AddStandardResilienceHandler(
    options =>
    {
        options.Retry.MaxRetryAttempts = 2;
        options.Retry.Delay = TimeSpan.FromSeconds(1);
        options.Retry.DisableForUnsafeHttpMethods();

        options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(5);
        options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(20);
    });


//wishlist registration
builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
builder.Services.AddScoped<IWishlistService, WishlistService>();

//order registration
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderServices>();

//adminOrder registering 
builder.Services.AddScoped<IAdminOrderRepository, AdminOrderRepository>();
builder.Services.AddScoped<IAdminOrderService, AdminOrderService>();

builder.Services.AddAutoMapper(
    cfg => { },
    typeof(AdminOrderMapping).Assembly);

//registering global exception handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
