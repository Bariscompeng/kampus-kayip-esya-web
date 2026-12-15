using KampusKayipEsya.Web.BackgroundJobs;
using KampusKayipEsya.Web.Controllers.Api;
using KampusKayipEsya.Web.Data;
using KampusKayipEsya.Web.Hubs;
using KampusKayipEsya.Web.Models;
using KampusKayipEsya.Web.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("'ConnectionStrings:DefaultConnection' bulunamadı. README'deki user-secrets adımına bakın.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Hazır Identity UI sayfaları yok; kayıt/giriş kendi AccountController'ımızda (okul e-postası kontrolü için).
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        // AddDefaultIdentity bunu 128 yapıyordu; mevcut migration şeması değişmesin.
        options.Stores.MaxLengthForKeys = 128;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<TurkishIdentityErrorDescriber>();

builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.FromMinutes(1));

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
if (Encoding.UTF8.GetByteCount(jwtOptions.Key) < JwtOptions.MinKeyBytes)
    throw new InvalidOperationException($"'Jwt:Key' en az {JwtOptions.MinKeyBytes} bayt olmalı. README'deki user-secrets adımına bakın.");
builder.Services.AddSingleton(jwtOptions);
builder.Services.AddScoped<ITokenService, TokenService>();

// Varsayılan şema Identity çerezi kalır; JWT yalnızca ApiControllerBase'den türeyen uçlarda devreye girer.
builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
        options.Events = new ApiJwtBearerEvents();
    });

builder.Services.AddSingleton<IEmailDomainValidator>(new EmailDomainValidator(
    builder.Configuration.GetSection("AllowedEmailDomains").Get<string[]>() ?? []));
builder.Services.AddScoped<IPhotoService, PhotoService>();
builder.Services.AddScoped<IItemService, ItemService>();
builder.Services.AddScoped<IClaimService, ClaimService>();
builder.Services.AddScoped<IOfficeService, OfficeService>();
builder.Services.AddScoped<IUserAdminService, UserAdminService>();
builder.Services.AddScoped<IStatsService, StatsService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IMatchingService, MatchingService>();
builder.Services.AddScoped<IReportService, ReportService>();

var emailOptions = builder.Configuration.GetSection("Email").Get<EmailOptions>() ?? new EmailOptions();
builder.Services.AddSingleton(emailOptions);
builder.Services.AddSingleton<IEmailQueue, EmailQueue>();
builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
builder.Services.AddHostedService<EmailWorker>();

var archiveOptions = builder.Configuration.GetSection("Archive").Get<ArchiveOptions>() ?? new ArchiveOptions();
if (archiveOptions.Days < 1 || archiveOptions.IntervalHours < 1)
    throw new InvalidOperationException("'Archive:Days' ve 'Archive:IntervalHours' en az 1 olmalı.");
builder.Services.AddSingleton(archiveOptions);
builder.Services.AddScoped<IArchiveService, ArchiveService>();
builder.Services.AddHostedService<ArchiveWorker>();

builder.Services.AddSignalR()
    .AddJsonProtocol(options => options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// API'ye tarayıcıdan (Flutter web testi) erişim: listedeki kökenler, geliştirmede ayrıca localhost'un her portu.
// Token başlıkla gittiği için çerez/kimlik bilgisi paylaşılmaz. iOS yerel uygulaması CORS'a takılmaz.
var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
var gelistirmeMi = builder.Environment.IsDevelopment();
builder.Services.AddCors(options => options.AddPolicy(ApiControllerBase.CorsPolicy, policy => policy
    .SetIsOriginAllowed(origin =>
        corsOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase)
        || (gelistirmeMi && Uri.TryCreate(origin, UriKind.Absolute, out var adres) && adres.IsLoopback))
    .AllowAnyHeader()
    .AllowAnyMethod()));
builder.Services.AddProblemDetails();
// Razor çıktısında Türkçe karakterler (ü, ş, ı…) HTML varlığına çevrilmeden yazılır.
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(options =>
    options.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(System.Text.Unicode.UnicodeRanges.All));
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        // ProblemDetails.errors anahtarları da camelCase çıksın.
        options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Kampüs Kayıp Eşya API", Version = "v1" });
    options.DocInclusionPredicate((_, api) => api.RelativePath?.StartsWith("api/") == true);
    options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "/api/auth/login yanıtındaki token"
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, document)] = []
    });
});

var app = builder.Build();

// dotnet ef komutları da Program.cs'i çalıştırır; o sırada veritabanına dokunma.
if (!EF.IsDesignTime)
    await IdentitySeeder.SeedRolesAndAdminAsync(app.Services);

if (!EF.IsDesignTime && app.Configuration.GetValue<bool>("DemoData:Seed"))
    await DemoDataSeeder.SeedAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    // API hataları HTML sayfası yerine ProblemDetails döner.
    app.UseWhen(c => c.Request.Path.StartsWithSegments("/api"), api => api.UseExceptionHandler());
}

// Gövdesiz 404/4xx yanıtlarında tarayıcı yerine sitenin kendi durum sayfası gösterilir; API yolları etkilenmez.
app.UseWhen(c => !c.Request.Path.StartsWithSegments("/api"),
    site => site.UseStatusCodePagesWithReExecute("/Home/Durum/{0}"));

app.UseHttpsRedirection();
// wwwroot'taki derleme zamanı dosyalarını MapStaticAssets sıkıştırılmış (br/gzip) ve önbellek başlıklarıyla sunar.
// UseStaticFiles yalnızca çalışma anında yüklenen ilan fotoğrafları (/uploads) için; tüm wwwroot'a açılırsa
// isteği önce o yakalar ve dosyalar sıkıştırılmadan gider.
var yuklemeKlasoru = Path.Combine(app.Environment.WebRootPath, "uploads");
Directory.CreateDirectory(yuklemeKlasoru);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(yuklemeKlasoru),
    RequestPath = "/uploads"
});
app.UseRouting();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapHub<ChatHub>(ChatHub.Adres);

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
