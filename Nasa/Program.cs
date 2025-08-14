using Nasa.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Adaugă linia de mai jos:
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=nasa_catalog.db")); // sau SQL Server dacă vrei

var app = builder.Build();