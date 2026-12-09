
using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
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
				options.DefaultApiVersion = new ApiVersion(1, 0);
				options.AssumeDefaultVersionWhenUnspecified = true; 

				options.ReportApiVersions = true;
			})
			.AddApiExplorer(options =>
			{
				options.GroupNameFormat = "'v'VVV";
				options.SubstituteApiVersionInUrl = true;
			});

			builder.Services.AddSwaggerGen(options =>
			{
				options.SwaggerDoc("v1", new OpenApiInfo
				{
					Title = "Products API",
					Version = "v1"
				});

				options.SwaggerDoc("v2", new OpenApiInfo
				{
					Title = "Products API",
					Version = "v2"
				});
			});

			var app = builder.Build();

			if (app.Environment.IsDevelopment())
			{
				app.UseSwagger();
				app.UseSwaggerUI(options =>
				{
					options.SwaggerEndpoint("/swagger/v1/swagger.json", "Movie API v1");
					options.SwaggerEndpoint("/swagger/v2/swagger.json", "Movie API v2");
				});
			}

			app.UseExceptionHandler();
			app.UseHttpsRedirection();

			app.UseAuthorization();


			app.MapControllers();

			app.Run();
		}
	}
}
