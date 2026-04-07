using Microsoft.EntityFrameworkCore;
using AngularDotNetDemo.Models;

namespace AngularDotNetDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<TodoItemModel> Todos { get; set; }
    }
}
