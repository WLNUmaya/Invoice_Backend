using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using WebAPI6.Models;

namespace WebAPI6
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    //options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
                    options.JsonSerializerOptions.MaxDepth = 64;
                });
            /* builder.Services.AddCors(options =>
             {
                 options.AddPolicy("AllowReactApp", policyBuilder =>
                     policyBuilder.AllowAnyOrigin()
                                  .AllowAnyMethod()
                                  .AllowAnyHeader());
             });*/



            // Configure CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policyBuilder => policyBuilder.AllowAnyOrigin()
                                                  .AllowAnyMethod()
                                                  .AllowAnyHeader());
            });






            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<WebAPI6Context>(Options =>
                Options.UseSqlServer(builder.Configuration.GetConnectionString("InvoiceAppCon")));

            var app = builder.Build();

            
            app.UseCors("AllowAll");

            
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage(); // add this Nimesh
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
