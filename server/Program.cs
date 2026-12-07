using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5070");
var conexion = builder.Configuration.GetConnectionString("MySql")
    ?? "Server=localhost;Port=3306;Database=semana5;User=root;";
builder.Services.AddDbContext<ClientesDb>(options =>
    options.UseMySql(conexion, new MySqlServerVersion(new Version(8, 0, 0))));
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();
app.UseCors();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<ClientesDb>().Database.EnsureCreated();
}

app.MapGet("/api/clientes", async (ClientesDb db) =>
    await db.Clientes.OrderBy(cliente => cliente.Id).ToListAsync());

app.MapPost("/api/clientes", async (Cliente cliente, ClientesDb db) =>
{
    if (string.IsNullOrWhiteSpace(cliente.Nombres) ||
        string.IsNullOrWhiteSpace(cliente.Apellidos))
        return Results.BadRequest();

    db.Clientes.Add(cliente);
    await db.SaveChangesAsync();
    return Results.Created($"/api/clientes/{cliente.Id}", cliente);
});

app.Run();

class ClientesDb(DbContextOptions<ClientesDb> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
}

class Cliente
{
    public int Id { get; set; }
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public string Direccion { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Cedula { get; set; } = "";
    public string Correo { get; set; } = "";
}
