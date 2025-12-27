using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using blog.Infrastructure.Persistence.Context;
using blog.Domain.Port.In;
using blog.Domain.Port.Out;
using blog.Domain.Services.Interfaces;
using blog.Domain.Services.Implementation;
using blog.Infrastructure.Adapters.Out.Persistence;
using blog.Infrastructure.Mappers;
using blog.API.Middleware;
using blog.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Configurar Controllers con manejo de referencias circulares
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext con MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Configuración de JWT
var jwtSecretKey = builder.Configuration["Jwt:SecretKey"] ?? "MiClaveSecretaSuperSegura12345678901234567890";
var key = Encoding.UTF8.GetBytes(jwtSecretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Manejo global de excepciones
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Dependency Injection - Auth Service
builder.Services.AddScoped<IAuthDomainService, AuthDomainService>();
builder.Services.AddScoped<IAuthUseCase, AuthApplicationService>();

// Dependency Injection - Mappers
builder.Services.AddScoped<CategoriaMapper>();
builder.Services.AddScoped<UsuarioMapper>();
builder.Services.AddScoped<RolMapper>();
builder.Services.AddScoped<BlogMapper>();
builder.Services.AddScoped<ComentarioMapper>();
builder.Services.AddScoped<LikeMapper>();
builder.Services.AddScoped<TagMapper>();
builder.Services.AddScoped<ParametroMapper>();

// Dependency Injection - Repositories
builder.Services.AddScoped<CategoriaRepository>();
builder.Services.AddScoped<RolRepository>();
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<BlogRepository>();
builder.Services.AddScoped<ComentarioRepository>();
builder.Services.AddScoped<LikeRepository>();
builder.Services.AddScoped<TagRepository>();
builder.Services.AddScoped<ParametroRepository>();

// Dependency Injection - Adapters (Ports OUT)
builder.Services.AddScoped<ICategoriaRepositoryPort, CategoriaRepositoryAdapter>();
builder.Services.AddScoped<IRolRepositoryPort, RolRepositoryAdapter>();
builder.Services.AddScoped<IUsuarioRepositoryPort, UsuarioRepositoryAdapter>();
builder.Services.AddScoped<IBlogRepositoryPort, BlogRepositoryAdapter>();
builder.Services.AddScoped<IComentarioRepositoryPort, ComentarioRepositoryAdapter>();
builder.Services.AddScoped<ILikeRepositoryPort, LikeRepositoryAdapter>();
builder.Services.AddScoped<ITagRepositoryPort, TagRepositoryAdapter>();
builder.Services.AddScoped<IParametroRepositoryPort, ParametroRepositoryAdapter>();

// Dependency Injection - Services (Ports IN)
builder.Services.AddScoped<ICategoriaUseCase, CategoriaDomainService>();
builder.Services.AddScoped<ICategoriaDomainService, CategoriaDomainService>();
builder.Services.AddScoped<IRolUseCase, RolDomainService>();
builder.Services.AddScoped<IRolDomainService, RolDomainService>();
builder.Services.AddScoped<IUsuarioUseCase, UsuarioDomainService>();
builder.Services.AddScoped<IUsuarioDomainService, UsuarioDomainService>();
builder.Services.AddScoped<IBlogUseCase, BlogDomainService>();
builder.Services.AddScoped<IBlogDomainService, BlogDomainService>();
builder.Services.AddScoped<IComentarioUseCase, ComentarioDomainService>();
builder.Services.AddScoped<IComentarioDomainService, ComentarioDomainService>();
builder.Services.AddScoped<ILikeUseCase, LikeDomainService>();
builder.Services.AddScoped<ILikeDomainService, LikeDomainService>();
builder.Services.AddScoped<ITagUseCase, TagDomainService>();
builder.Services.AddScoped<ITagDomainService, TagDomainService>();
builder.Services.AddScoped<IParametroUseCase, ParametroDomainService>();
builder.Services.AddScoped<IParametroDomainService, ParametroDomainService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware
app.UseExceptionHandler();
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
