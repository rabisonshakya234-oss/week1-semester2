using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;
using week1.Data.DB;
using week1.Entities;
using week1.Middleware;
using week1.Services;
using week1.Services.Implementations;
using week1.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<Student>(
  builder.Configuration.GetSection("Student")
);

builder.Services.AddDbContext<AppDBContext>(
	(options) =>
	{
		options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres"));
	}
);

builder.Services.AddScoped<IModuleService, ModuleService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<JWTTokenService>();

builder.Services.AddAuthentication(
	options =>
	{
		options.DefaultAuthenticateScheme = "JwtBearerDefault";
		options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
		options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
	}
)
.AddJwtBearer(options =>
{
	var jwtOptions = builder.Configuration.GetSection("Jwt");
	
	options.TokenValidationParameters = new TokenValidationParameters
	{
		ValidateIssuer = true,
		ValidateAudience = true,
		ValidateLifetime = true,
		ValidateIssuerSigningKey = true,
		ValidIssuer = builder.Configuration["Jwt:issuer"],
		ValidAudience = builder.Configuration["Jwt:Audience"],
		IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"] ?? string.Empty)),
		ClockSkew = TimeSpan.Zero
	};
});

// Identity Framework registration
builder.Services.AddIdentity<User, IdentityRole>()
		/* `AddEntityFrameworkStores` is a method used in ASP.NET Core Identity framework to configure the Entity Framework Core stores for user and role management. It specifies that the application will use Entity Framework Core to store user and role information in a database. In the provided code snippet, `AddEntityFrameworkStores<AppDBContext>()` is configuring the application to use the `AppDBContext` class as the database context for storing user and role information. */
		.AddEntityFrameworkStores<AppDBContext>()
		.AddDefaultTokenProviders();

builder.Services.AddCors(options =>
{
	// Development - open to all origins
	options.AddPolicy("Production", policy =>
	{
		policy.AllowAnyOrigin()
			  .AllowAnyMethod()
			  .AllowAnyHeader();
	});
});

var app = builder.Build();

// Built-in Exception Handler Middleware
app.UseExceptionHandler(errorApp =>
{
	errorApp.Run(async context =>
	{
		context.Response.StatusCode = 500;
		context.Response.ContentType = "application/json";

		var exceptionFeature = context.Features.Get<IExceptionHandlerFeature>();

		if (exceptionFeature != null)
		{
			var error = new
			{
				Message = "An unexpected error occurred.",
				Detail = exceptionFeature.Error.Message
			};

			await context.Response.WriteAsJsonAsync(error);
		}
	});
});

app.UseAuthentication();
app.UseAuthorization();

// Custom Request Logging Middleware
app.UseRequestLogging();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("all");

using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<AppDBContext>();
	db.Database.Migrate();
}


app.UseHttpsRedirection();

app.UseAuthentication();   
app.UseAuthorization();

app.MapControllers();

app.Run();
