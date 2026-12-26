using LibraryBackendApi.Data;
using LibraryBackendApi.Infrastructure;
using LibraryBackendApi.Interfaces;
using LibraryBackendApi.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<LibraryDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("LibraryDb"));
});
builder.Services.AddScoped<IBookRepository, EfBookRepository>();
builder.Services.AddScoped<BookService>();
builder.Services.AddOpenApi();
builder.Services.AddControllers();




var app = builder.Build();
app.MapControllers();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();
app.Run();
