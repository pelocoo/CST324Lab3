

using System.Diagnostics;
using Azure.Core;
using Microsoft.AspNetCore.HttpLogging;
using MyGuitarShop.Data.Ado.Factories;
using MyGuitarShop.Data.Ado.Repository;
using MyGuitarShop.Data.Ado.Entities;
using MyGuitarShop.Common.Interfaces;
using MyGuitarShop.Common.DTOs;
using Microsoft.Extensions.DependencyInjection;
using System;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc.Controllers;
//using MyGuitarShop.Data.MongoDb.Services;



namespace CST324Lab3MyGuitarShop
{
    public static class Program
    {
        public static async Task Main(string[] args)
        {
            try
            {
                var builder = WebApplication.CreateBuilder(args);

                AddLogging(builder);

                AddServices(builder);

                builder.Host.UseDefaultServiceProvider(options =>
                {
                    options.ValidateOnBuild = true;
                    options.ValidateScopes = true;
                });

                // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
                if (builder.Environment.IsDevelopment())
                {
                    builder.Services.AddEndpointsApiExplorer();
                    builder.Services.AddSwaggerGen();
                }
                var app = builder.Build();

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }
                ConfigureApplication(app);
                await app.RunAsync();

            }
            catch (Exception ex)
            {

                if(Debugger.IsAttached) Debugger.Break();
                Console.WriteLine(ex.Message);
            }

           
        }

        private static void AddLogging(WebApplicationBuilder builder)
        {
            builder.Services.AddLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddFilter("Microsoft", LogLevel.Information)
                .AddFilter("Microsoft.AspNetCore.HttpLogging", LogLevel.Information)
                .AddConsole();
            }
            );

            builder.Services.AddHttpLogging(options =>
            {
                options.LoggingFields = HttpLoggingFields.RequestPath
                                    | HttpLoggingFields . RequestMethod
                                    | HttpLoggingFields.ResponseStatusCode;

            });
        }


        private static void ConfigureApplication(WebApplication app)
        {
            app.UseHttpLogging();

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

        }

        private static void AddServices(WebApplicationBuilder builder)
        {
            var connectionString = builder.Configuration.GetConnectionString("MyGuitarShop")
                ?? throw new InvalidOperationException("MyGuitarShop connetion string not found");

            builder.Services.AddSingleton(new SqlConnectionFactory(connectionString));

            builder.Services.AddScoped<IRepository<ProductDto>, ProductRepo>();



            //MongoDB Specific
            var mongoConnectionString = builder.Configuration.GetConnectionString("MongoDb") ?? throw new InvalidOperationException("MongoDb connection string not found."); 
            
            builder.Services.AddSingleton<IMongoClient, MongoClient>(_ => new MongoClient(mongoConnectionString)); 
            
            builder.Services.AddSingleton<IMongoDatabase>(sp => 
            { 
                var mongoClient = sp.GetRequiredService<IMongoClient>(); 
                return mongoClient.GetDatabase("MyGuitarShopCluster"); 
            });


            //builder.Services.AddScoped<MongoProductServices>();
                
            // Add services to the container
            builder.Services.AddControllers();
        }
    }
}
