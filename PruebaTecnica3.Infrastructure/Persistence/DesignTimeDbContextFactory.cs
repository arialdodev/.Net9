using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PruebaTecnica3.Infrastructure.Persistence
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<PruebaTecnica3DbContext>
    {
        public PruebaTecnica3DbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<PruebaTecnica3DbContext>();

            // Cadena de conexión solo para migraciones (puedes ajustarla)
            builder.UseSqlServer("Server=Breidy;Database=PruebaTecnica3;Trusted_Connection=True;TrustServerCertificate=True;");

            return new PruebaTecnica3DbContext(builder.Options);
        }
    }
}
