
using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Data;
using Movie.Data.Repositories;
using Movie.Service.Contracts;
using Movie.Services;
using MovieApi.ExceptionHandlers;

namespace MovieApi
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			var connectionString = builder.Configuration.GetConnectionString("MovieApiConnection");
			builder.Services.AddDbContext<MovieApiContext>(options =>
			options.UseSqlServer(connectionString));
			builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
			builder.Services.AddScoped<IServiceManager, ServiceManager>();
			builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
			builder.Services.AddProblemDetails();

			builder.Services.AddControllers(options => options.ReturnHttpNotAcceptable = true)
				.AddApplicationPart(typeof(ActorsController).Assembly);

			builder.Services.AddApiVersioning(options =>
			{
				options.AssumeDefaultVersionWhenUnspecified = true;
				options.DefaultApiVersion = new ApiVersion(1, 0);
				options.ReportApiVersions = true;
			});

			builder.Services.AddEndpointsApiExplorer();
			builder.Services.AddSwaggerGen();

			var app = builder.Build();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.UseSwagger();
				app.UseSwaggerUI();
			}

			app.UseExceptionHandler();
			app.UseHttpsRedirection();

			app.UseAuthorization();


			app.MapControllers();

			app.Run();
		}
	}
}
