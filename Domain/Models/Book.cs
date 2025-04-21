using System;
using System.Collections.Generic;

namespace BibliotecaApp.Domain.Models
{
    public class Book : BaseEntity
    {
        public string Title { get; set; }
        public int? YearPublished { get; set; }
        
        // Relación con autor
        public int? AuthorId { get; set; }
        public virtual Author Author { get; set; }
        
        // Relación con préstamos
        public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
        
        // Constructor por defecto
        public Book() { }
        
        // Constructor sobrecargado
        public Book(string title, int yearPublished)
        {
            Title = title;
            YearPublished = yearPublished;
        }
        
        // Constructor sobrecargado con autor
        public Book(string title, int yearPublished, int authorId)
        {
            Title = title;
            YearPublished = yearPublished;
            AuthorId = authorId;
        }
        
        // Implementación del método abstracto
        public override string GetSummary()
        {
            return $"Libro: {Title} ({YearPublished})";
        }
        
        // Sobrescritura del método virtual
        public override string GetType()
        {
            return "Libro";
        }
        
        // Sobrecarga del método IsValid
        public override bool IsValid()
        {
            return base.IsValid() && !string.IsNullOrEmpty(Title);
        }
        
        // Método sobrecargado para mostrar información
        public string GetInfo()
        {
            return $"ID: {Id}, Título: {Title}, Año: {YearPublished}";
        }
        
        // Sobrecarga del método GetInfo
        public string GetInfo(bool includeAuthor)
        {
            if (includeAuthor && Author != null)
                return $"ID: {Id}, Título: {Title}, Año: {YearPublished}, Autor: {Author.Name}";
            else
                return GetInfo();
        }
    }
}
