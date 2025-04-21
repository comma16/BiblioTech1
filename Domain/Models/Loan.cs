using System;

namespace BibliotecaApp.Domain.Models
{
    public class Loan : BaseEntity
    {
        public int BookId { get; set; }
        public string BorrowerName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        
        // Relación con libro
        public virtual Book Book { get; set; }
        
        // Constructor por defecto
        public Loan() { }
        
        // Constructor sobrecargado
        public Loan(int bookId, string borrowerName)
        {
            BookId = bookId;
            BorrowerName = borrowerName;
            LoanDate = DateTime.Now;
            DueDate = DateTime.Now.AddDays(14); // 2 semanas por defecto
        }
        
        // Constructor sobrecargado con fecha de devolución personalizada
        public Loan(int bookId, string borrowerName, int loanDays)
        {
            BookId = bookId;
            BorrowerName = borrowerName;
            LoanDate = DateTime.Now;
            DueDate = DateTime.Now.AddDays(loanDays);
        }
        
        // Implementación del método abstracto
        public override string GetSummary()
        {
            string status = ReturnDate.HasValue ? "Devuelto" : "Prestado";
            return $"Préstamo: {BorrowerName} - {status}";
        }
        
        // Sobrescritura del método virtual
        public override string GetType()
        {
            return "Préstamo";
        }
        
        // Sobrecarga del método IsValid
        public override bool IsValid()
        {
            return base.IsValid() && BookId > 0 && !string.IsNullOrEmpty(BorrowerName);
        }
        
        // Método para calcular días de retraso
        public int GetDaysOverdue()
        {
            if (ReturnDate.HasValue)
                return 0;
                
            return DateTime.Now > DueDate ? (int)(DateTime.Now - DueDate).TotalDays : 0;
        }
        
        // Sobrecarga del método para calcular días de retraso en una fecha específica
        public int GetDaysOverdue(DateTime referenceDate)
        {
            if (ReturnDate.HasValue)
                return 0;
                
            return referenceDate > DueDate ? (int)(referenceDate - DueDate).TotalDays : 0;
        }
    }
}
