using Microsoft.EntityFrameworkCore;
using TiendaAPI.Data; 
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var baseDatosActiva = builder.Configuration.GetValue<string>("DatabaseProvider");

// 2. Configuramos el DbContext con el Switch
builder.Services.AddDbContext<TiendaContext>(options =>
{
    switch (baseDatosActiva)
    {
        case "SqlServer":
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            break;

        case "Postgres":
            // Aquí usamos la cadena que configuramos previamente
            options.UseNpgsql(builder.Configuration.GetConnectionString("TiendaConnection.postgres"));
            break;

        case "MariaDB":
            options.UseMySql(builder.Configuration.GetConnectionString("TiendaConnection.mariadb"), new MySqlServerVersion(new Version(8, 0, 21)));
            break;
            
        case "Oracle":
            options.UseOracle(builder.Configuration.GetConnectionString("TiendaConnection.oracle"));
            break;

        default:
            // Por defecto a Postgres si no encuentra nada o si prefieres SQL Server
            options.UseNpgsql(builder.Configuration.GetConnectionString("TiendaConnection.postgres"));
            break;
    }
});
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
