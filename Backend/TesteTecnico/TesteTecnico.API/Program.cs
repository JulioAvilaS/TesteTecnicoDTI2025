using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TesteTecnico.Domain.Interfaces;
using TesteTecnico.Infrastructure.Data;
using TesteTecnico.Infrastructure.Services;

namespace TesteTecnico.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<LeadDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddScoped<ILeadRepository, LeadRepository>();


            builder.Services.AddMediatR(cfg =>
            {
                // Escaneia o Assembly da API (onde este código está)
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

                //Escaneia o Assembly da Application, onde os IRequestHandlers estão.
                cfg.RegisterServicesFromAssembly(typeof(TesteTecnico.Application.AppAssemblyMarker).Assembly);
            });

            builder.Services.AddScoped<IEmailService, FakeEmailService>();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<LeadDbContext>();
                    context.Database.Migrate();
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred while migrating the database.");
                }
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
