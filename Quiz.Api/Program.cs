using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Quiz.Api.Application.Abstractions;
using Quiz.Api.Application.Admin.Attempts;
using Quiz.Api.Application.Admin.Quotes;
using Quiz.Api.Application.Admin.Users;
using Quiz.Api.Application.Quiz;
using Quiz.Api.Common.Errors;
using Quiz.Api.Common.Exceptions;
using Quiz.Api.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default"));
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("web", p =>
        p.WithOrigins("http://localhost:5173")
         .AllowAnyHeader()
         .AllowAnyMethod());
});

builder.Services.AddScoped<IQuizService, QuizService>();
builder.Services.AddScoped<IUserAdminService, UserAdminService>();
builder.Services.AddScoped<IQuoteAdminService, QuoteAdminService>();
builder.Services.AddScoped<IAttemptAdminService, AttemptAdminService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exceptionHandlerFeature = context.Features.Get<IExceptionHandlerFeature>();
        var ex = exceptionHandlerFeature?.Error;

        if (ex is null)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new ApiErrorResponse { Error = "An unexpected error occurred." });
            return;
        }

        var (statusCode, message) = ex switch
        {
            NotFoundException nf => (StatusCodes.Status404NotFound, nf.Message),
            ConflictException cf => (StatusCodes.Status409Conflict, cf.Message),
            ArgumentException ae => (StatusCodes.Status400BadRequest, ae.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new ApiErrorResponse { Error = message});
    });
});
app.UseCors("web");

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbSeeder.SeedAsync(db);
}

app.Run();
