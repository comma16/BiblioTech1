using System;

namespace BibliotecaApp.Domain.Models
{
    // Clase abstracta base para todas las entidades
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Método abstracto que debe ser implementado por las clases derivadas
        public abstract string GetSummary();
        
        // Método virtual que puede ser sobrescrito
        public virtual string GetType()
        {
            return "Entidad Base";
        }
        
        // Método para validar la entidad
        public virtual bool IsValid()
        {
            return Id > 0;
        }
    }
}
