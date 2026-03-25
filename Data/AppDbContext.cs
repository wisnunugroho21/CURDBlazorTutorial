using CURDBlazorTutorial.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CURDBlazorTutorial.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
	public DbSet<Todo> Todos => Set<Todo>();
}
