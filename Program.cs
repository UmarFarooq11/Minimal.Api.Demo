using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Minimal.Api.Demo.Data;
using Minimal.Api.Demo.Extensions;
using Minimal.Api.Demo.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("ProductDb"));

// ✅ Add FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

var app = builder.Build();

// ✅ Register Endpoints
app.RegisterEndpoints();

app.Run();
