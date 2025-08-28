using Microsoft.EntityFrameworkCore;

namespace Blog.Data
{
    public class BlogDataContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=localhost,1433;Database=Blog;User ID=sa;Password=Karlos123k?;TrustServerCertificate=True;");
            options.LogTo(System.Console.WriteLine);//Loga as querys executadas no console
        }
    }
}