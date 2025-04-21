using BibliotecaApp.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace BibliotecaApp.Data
{
    public class BibliotecaDbContext : DbContext
    {
        public BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Loan> Loans { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración de Author
            modelBuilder.Entity<Author>()
                .Property(a => a.CreatedAt)
                .HasDefaultValueSql("NOW()");
                
            // Configuración de Book
            modelBuilder.Entity<Book>()
                .Property(b => b.CreatedAt)
                .HasDefaultValueSql("NOW()");
                
            // Configuración de Loan
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId)
                .OnDelete(DeleteBehavior.Restrict);
                
            // Datos de ejemplo
            SeedData(modelBuilder);
        }
        
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Autores de ejemplo
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, Name = "Gabriel García Márquez", Country = "Colombia", Bio = "Escritor colombiano, premio Nobel de Literatura en 1982." },
                new Author { Id = 2, Name = "J.K. Rowling", Country = "Reino Unido", Bio = "Autora de la saga Harry Potter." },
                new Author { Id = 3, Name = "Miguel de Cervantes", Country = "España", Bio = "Autor de Don Quijote de la Mancha." }
            );
            
            // Libros de ejemplo
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Cien años de soledad", AuthorId = 1, YearPublished = 1967 },
                new Book { Id = 2, Title = "El amor en los tiempos del cólera", AuthorId = 1, YearPublished = 1985 },
                new Book { Id = 3, Title = "Harry Potter y la piedra filosofal", AuthorId = 2, YearPublished = 1997 },
                new Book { Id = 4, Title = "Don Quijote de la Mancha", AuthorId = 3, YearPublished = 1605 }
            );
        }
    }
}
