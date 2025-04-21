using System;
using System.Collections.Generic;

namespace BibliotecaApp.Domain.Models
{
    public class Author : BaseEntity
    {
        public string Name { get; set; }
        public string Bio { get; set; }
        public string Country { get; set; }
        
        // Relación con libros
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
        
        // Constructor por defecto
        public Author() { }
        
        // Constructor sobrecargado
        public Author(string name, string country)
        {
            Name = name;
            Country = country;
        }
        
        // Constructor sobrecargado con biografía
        public Author(string name, string country, string bio)
        {
            Name = name;
            Country = country;
            Bio = bio;
        }
        
        // Implementación del método abstracto
        public override string GetSummary()
        {
            return $"Autor: {Name} ({Country})";
        }
        
        // Sobrescritura del método virtual
        public override string GetType()
        {
            return "Autor";
        }
        
        // Sobrecarga del método IsValid
        public override bool IsValid()
        {
            return base.IsValid() && !string.IsNullOrEmpty(Name);
        }
        
        // Método para obtener información básica
        public string GetInfo()
        {
            return $"ID: {Id}, Nombre: {Name}, País: {Country}";
        }
        
        // Sobrecarga del método GetInfo
        public string GetInfo(bool includeBio)
        {
            if (includeBio && !string.IsNullOrEmpty(Bio))
                return $"ID: {Id}, Nombre: {Name}, País: {Country}, Bio: {Bio}";
            else
                return GetInfo();
        }
    }
}
