using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Infrastructure.Persistence
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;
    using WebAppLibrary.src.Library.Infrastructure.Persistence;

    namespace Library.Infrastructure.Persistence
    {
        public class LibraryDbContextFactory : IDesignTimeDbContextFactory<LibraryDbContext>
        {
            public LibraryDbContext CreateDbContext(string[] args)
            {
                var optionsBuilder = new DbContextOptionsBuilder<LibraryDbContext>();

                // Connection string usada em tempo de design (migrations)
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=123456");

                return new LibraryDbContext(optionsBuilder.Options);
            }
        }
    }

}
