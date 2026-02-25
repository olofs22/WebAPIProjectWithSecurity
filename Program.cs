using FluentValidation;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using Microsoft.EntityFrameworkCore;
using WebAPIProjectWithSecurity.Data;
using WebAPIProjectWithSecurity.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    builder.Services.AddHsts(options => //setup for hsts
    {
        options.Preload = false;
        options.IncludeSubDomains = false;
        options.MaxAge = TimeSpan.FromHours(1); 
        options.ExcludedHosts.Add("localhost");
    });

builder.Services.AddValidatorsFromAssemblyContaining<CreateItemRequestValidator>(); //Registers all validators in assembly or "file"

builder.Services.AddFluentValidationAutoValidation(); //Enables automatic validation for incoming requests

builder.Services.AddScoped<ItemService>(); //Registers service for dependyinjection

builder.Services.AddEndpointsApiExplorer(); //Not app.MapOpenApi, had issues check "documentation.txt" @ *1 for more information

builder.Services.AddSwaggerGen();          //^^

var app = builder.Build();

/*if (app.Environment.IsDevelopment())
    {
        
    }*/
app.UseHsts();

app.UseHttpsRedirection();

app.UseSwagger();

app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
