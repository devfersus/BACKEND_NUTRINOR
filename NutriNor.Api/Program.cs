using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using NutriNor.Almacen.Infraestructura;
using NutriNor.Api.Extensiones;
using NutriNor.Api.Middleware;
using NutriNor.Api.Servicios;
using NutriNor.Bancos.Infraestructura;
using NutriNor.Caja.Infraestructura;
using NutriNor.Compartido.Infraestructura;
using NutriNor.Compras.Infraestructura;
using NutriNor.Contactos.Infraestructura;
using NutriNor.Inventario.Infraestructura;
using NutriNor.Produccion.Infraestructura;
using NutriNor.Ventas.Infraestructura;
using System.Text;

// Habilitar comportamiento legado de timestamps de Npgsql (DateTime ↔ TIMESTAMP)
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// Registrar encodings de Windows (necesario para ESC/POS con CP1252)
System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

var builder = WebApplication.CreateBuilder(args);

// ── Controladores + Swagger ──────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "NutriNor API", Version = "v1" });

    // Soporte para Bearer token en Swagger UI
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        In           = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description  = "Ingrese el token JWT: Bearer {token}",
        Name         = "Authorization",
        Type         = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme       = "bearer",
        BearerFormat = "JWT"
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ── Excepciones globales (ProblemDetails) ────────────────────────────────
builder.Services.AddExceptionHandler<ManejadorExcepcionesGlobal>();
builder.Services.AddProblemDetails();

// ── Caché en memoria (para tokens JWT) ──────────────────────────────────
builder.Services.AddMemoryCache();

// ── Base de datos NutriNor ────────────────────────────────────────────────
builder.Services.AgregarDbContextNutriNor(
    NormalizarCadenaConexion(builder.Configuration.GetConnectionString("NutriNorDb")!));

// ── Módulos ──────────────────────────────────────────────────────────────
builder.Services.AgregarAuth();
builder.Services.AgregarContactos();
builder.Services.AgregarBancos();
builder.Services.AgregarInventario();
builder.Services.AgregarAlmacen();
builder.Services.AgregarProduccion();
builder.Services.AgregarVentas();
builder.Services.AgregarCaja();
builder.Services.AgregarCompras();

// ── Servicios internos API ────────────────────────────────────────────────
builder.Services.AddSingleton<EscPosService>();

// ── JWT Authentication ───────────────────────────────────────────────────
var jwtCfg = builder.Configuration.GetSection("Jwt");
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer           = true,
            ValidateAudience         = true,
            ValidateLifetime         = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer              = jwtCfg["Issuer"],
            ValidAudience            = jwtCfg["Audience"],
            IssuerSigningKey         = new SymmetricSecurityKey(
                                           Encoding.UTF8.GetBytes(jwtCfg["SecretKey"]!))
        };
    });

// ── CORS ─────────────────────────────────────────────────────────────────
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("NutriNorFrontend", policy =>
    {
        policy.WithOrigins(
                builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                ?? ["http://localhost:5173"])
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials(); // necesario para cookies HttpOnly
    });
});

var app = builder.Build();

// ── Pipeline ─────────────────────────────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "NutriNor API v1"));

app.UseExceptionHandler();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseCors("NutriNorFrontend");

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseAuthentication();
app.UseMiddleware<TokenCacheValidationMiddleware>();
app.UseAuthorization();
app.UseMiddleware<PermisosPerfilMiddleware>();

app.MapControllers();

app.Run();

// Acepta también la cadena en formato URL (postgresql://usuario:clave@host/base?sslmode=require),
// que es la que entregan Neon, Render y otros proveedores.
static string NormalizarCadenaConexion(string cadena)
{
    cadena = cadena.Trim().Trim('"', '\'');
    if (!cadena.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
        !cadena.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        return cadena;

    var uri = new Uri(cadena);
    var credenciales = uri.UserInfo.Split(':', 2);
    var b = new Npgsql.NpgsqlConnectionStringBuilder
    {
        Host = uri.Host,
        Port = uri.Port > 0 ? uri.Port : 5432,
        Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
        Username = Uri.UnescapeDataString(credenciales[0]),
        Password = credenciales.Length > 1 ? Uri.UnescapeDataString(credenciales[1]) : null,
        SslMode = Npgsql.SslMode.Require,
    };
    var consulta = System.Web.HttpUtility.ParseQueryString(uri.Query);
    if (string.Equals(consulta["channel_binding"], "require", StringComparison.OrdinalIgnoreCase))
        b.ChannelBinding = Npgsql.ChannelBinding.Require;
    return b.ConnectionString;
}
