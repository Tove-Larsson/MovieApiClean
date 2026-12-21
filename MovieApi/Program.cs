using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Movie.Core.DomainContracts;
using Movie.Core.Dtos;
using Movie.Data;
using Movie.Data.Data;
using Movie.Data.Repositories;
using Movie.Presentation.Controllers;
using Movie.Service.Contracts;
using Movie.Services;
using MovieApi.ExceptionHandlers;
using MovieApi.Extensions;

namespace MovieApi
{
	public class Program
	{
		public static async Task Main(string[] args)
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
					Title = "Movie API",
					Version = "v1"
				});

				options.SwaggerDoc("v2", new OpenApiInfo
				{
					Title = "Movie API",
					Version = "v2"
				});

				// XML comments from the controllers (Movie.Presentation) and the DTOs (Movie.Core)
				var xmlFiles = new[]
				{
					$"{typeof(ActorsController).Assembly.GetName().Name}.xml",
					$"{typeof(MovieDto).Assembly.GetName().Name}.xml"
				};

				foreach (var xmlFile in xmlFiles)
				{
					var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

					if (File.Exists(xmlPath))
					{
						options.IncludeXmlComments(xmlPath);
					}
				}

				// JWT Bearer: adds the Authorize button in Swagger UI
				options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
				{
					Name = "Authorization",
					Type = SecuritySchemeType.Http,
					Scheme = "Bearer",
					BearerFormat = "JWT",
					In = ParameterLocation.Header,
					Description = "Paste the JWT token only, without the word 'Bearer'."
				});

				options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
				{
					[new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
				});
			});

			builder.Services.ConfigureIdentity();
			builder.Services.ConfigureJwt(builder.Configuration);

			var app = builder.Build();

			using (var scope = app.Services.CreateScope())
			{
				await IdentitySeeder.SeedAsync(scope.ServiceProvider);
			}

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
			app.UseAuthentication();
			app.UseAuthorization();

			app.MapControllers();

			app.Run();
		}
	}
}