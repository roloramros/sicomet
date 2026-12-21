using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SiCoMet.Web.Components;
using SiCoMet.Web.Components.Account;
using SiCoMet.Web.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;

        // Bloqueo permanente tras intentos fallidos: no se desbloquea solo con el tiempo,
        // requiere que un Calibrador lo desbloquee y restablezca la contraseña desde /usuarios.
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromDays(36500); // ~100 años
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, CustomUserClaimsPrincipalFactory>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAuditoriaService, AuditoriaService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddSingleton<CertificadoService>();
builder.Services.AddAuthorization(Politicas.Registrar);
builder.Services.AddScoped<PermisosService>();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

var app = builder.Build();

// Como la app corre detrás de Nginx (reverse proxy), esto permite leer la IP real
// del cliente desde el header X-Forwarded-For en vez de ver siempre 127.0.0.1.
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// Descarga/visualización de certificados de calibración (PDF). Pasa siempre por aquí
// para comprobar sesión y rol; la carpeta de certificados no es pública.
app.MapGet("/certificados/{calibracionId:int}", async (
    int calibracionId,
    HttpContext contexto,
    ApplicationDbContext db,
    CertificadoService certificados) =>
{
    var datos = await db.Calibraciones
        .AsNoTracking()
        .Where(c => c.Id == calibracionId)
        .Select(c => new { c.CertificadoArchivoRuta, c.CertificadoArchivoNombre })
        .FirstOrDefaultAsync();

    if (datos?.CertificadoArchivoRuta is null) return Results.NotFound();

    var completa = certificados.RutaCompleta(datos.CertificadoArchivoRuta);
    if (completa is null || !File.Exists(completa)) return Results.NotFound();

    var nombre = datos.CertificadoArchivoNombre ?? "certificado.pdf";
    contexto.Response.Headers.ContentDisposition = $"inline; filename*=UTF-8''{Uri.EscapeDataString(nombre)}";
    contexto.Response.Headers.XContentTypeOptions = "nosniff";
    return Results.File(completa, "application/pdf", enableRangeProcessing: true);
})
.RequireAuthorization(Politicas.VerModulos);

// Certificados de aforo de tanques (PDF): mismas reglas que los de calibración.
app.MapGet("/certificados/aforo/{aforoId:int}", async (
    int aforoId,
    HttpContext contexto,
    ApplicationDbContext db,
    CertificadoService certificados) =>
{
    var datos = await db.AforosTanque
        .AsNoTracking()
        .Where(a => a.Id == aforoId)
        .Select(a => new { a.CertificadoArchivoRuta, a.CertificadoArchivoNombre })
        .FirstOrDefaultAsync();

    if (datos?.CertificadoArchivoRuta is null) return Results.NotFound();

    var completa = certificados.RutaCompleta(datos.CertificadoArchivoRuta);
    if (completa is null || !File.Exists(completa)) return Results.NotFound();

    var nombre = datos.CertificadoArchivoNombre ?? "certificado-aforo.pdf";
    contexto.Response.Headers.ContentDisposition = $"inline; filename*=UTF-8''{Uri.EscapeDataString(nombre)}";
    contexto.Response.Headers.XContentTypeOptions = "nosniff";
    return Results.File(completa, "application/pdf", enableRangeProcessing: true);
})
.RequireAuthorization(Politicas.VerModulos);

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

// Seed de roles y usuario administrador inicial
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var dbSeed = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Migración única: el rol "Administrador" pasa a llamarse "Calibrador".
    // Antes existía otro rol "Calibrador" (sin uso) que se elimina primero; si tuviera
    // usuarios, pasan a "Usuario". Se renombra conservando el Id, así los usuarios
    // asignados mantienen el rol. Si ya no existe "Administrador", no hace nada.
    const string RolAdministradorAnterior = "Administrador";
    var rolAdministrador = await roleManager.FindByNameAsync(RolAdministradorAnterior);
    if (rolAdministrador != null)
    {
        await using var transaccion = await dbSeed.Database.BeginTransactionAsync();

        var rolCalibradorAnterior = await roleManager.FindByNameAsync(Roles.Calibrador);
        if (rolCalibradorAnterior != null)
        {
            foreach (var usuario in await userManager.GetUsersInRoleAsync(Roles.Calibrador))
            {
                Exigir(await userManager.RemoveFromRoleAsync(usuario, Roles.Calibrador));
                if (!await userManager.IsInRoleAsync(usuario, Roles.Usuario))
                    Exigir(await userManager.AddToRoleAsync(usuario, Roles.Usuario));
            }
            Exigir(await roleManager.DeleteAsync(rolCalibradorAnterior));
        }

        Exigir(await roleManager.SetRoleNameAsync(rolAdministrador, Roles.Calibrador));
        Exigir(await roleManager.UpdateAsync(rolAdministrador));

        await transaccion.CommitAsync();
    }

    static void Exigir(IdentityResult resultado)
    {
        if (!resultado.Succeeded)
            throw new InvalidOperationException("Migración de roles fallida: " +
                string.Join("; ", resultado.Errors.Select(e => e.Description)));
    }

    // Migración única: los usuarios creados cuando se entraba con el correo tienen el correo
    // como nombre de usuario. Se les asigna la parte anterior a la @ (en minúsculas) si es
    // válida y está libre; si no, se deja como está y se puede cambiar desde /usuarios.
    var usuariosConCorreo = userManager.Users.Where(u => u.UserName != null && u.UserName.Contains("@")).ToList();
    foreach (var usuario in usuariosConCorreo)
    {
        var propuesto = NombreUsuario.Normalizar(usuario.UserName!.Split('@')[0]);
        if (!NombreUsuario.EsValido(propuesto) || await userManager.FindByNameAsync(propuesto) is not null)
        {
            app.Logger.LogWarning("No se pudo asignar nombre de usuario automático a {Correo}; cámbielo en /usuarios.", usuario.UserName);
            continue;
        }

        var resultado = await userManager.SetUserNameAsync(usuario, propuesto);
        if (!resultado.Succeeded)
            app.Logger.LogWarning("Error al asignar el usuario {Propuesto}: {Errores}", propuesto,
                string.Join("; ", resultado.Errors.Select(e => e.Description)));
    }

    foreach (var role in Roles.Todos)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    string adminEmail = "admin@sicomet.local";
    string adminPassword = "Admin*2026!";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = "admin",
            Email = adminEmail,
            EmailConfirmed = true,
            NombreCompleto = "Administrador del Sistema"
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, Roles.Calibrador);
        }
    }
}

app.Run();
