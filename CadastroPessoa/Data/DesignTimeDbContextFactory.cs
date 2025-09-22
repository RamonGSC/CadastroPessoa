using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CadastroPessoa.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // Usa SQLite apontando para o arquivo de banco de dados
            optionsBuilder.UseSqlite("Data Source=cadastroPessoa.db");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
