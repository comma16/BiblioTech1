using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using BibliotecaApp.Business;
using BibliotecaApp.Data;
using BibliotecaApp.Domain.Models;
using BibliotecaApp.Presentation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System.IO;
using Npgsql;

namespace BibliotecaApp.Presentation
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Registrar el mapeo de tipos para BigInteger
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
            
            // Configuración
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            // Mostrar pantalla de bienvenida
            Console.Clear();
            ConsoleHelper.ShowLogo();
            ConsoleHelper.ShowLoadingAnimation("Iniciando el sistema", 1500);
            
            // Configurar servicios
            ConsoleHelper.ShowLoadingAnimation("Configurando servicios", 1000);
            var serviceProvider = ConfigureServices(configuration);
            
            // Obtener servicios
            var bookService = serviceProvider.GetRequiredService<IBookService>();
            var authorService = serviceProvider.GetRequiredService<IAuthorService>();
            var loanService = serviceProvider.GetRequiredService<ILoanService>();
            var dbContext = serviceProvider.GetRequiredService<BibliotecaDbContext>();

            try
            {
                // Asegurar que la base de datos existe
                ConsoleHelper.ShowLoadingAnimation("Conectando a la base de datos", 2000);
                await dbContext.Database.EnsureCreatedAsync();
                ConsoleHelper.ShowSuccess("Conexión a la base de datos establecida correctamente");
                
                bool salir = false;
                while (!salir)
                {
                    var options = new List<string>
                    {
                        "Gestionar Libros",
                        "Gestionar Autores",
                        "Gestionar Préstamos",
                        "Salir"
                    };
                    
                    ConsoleHelper.ShowMenu("SISTEMA DE GESTIÓN DE BIBLIOTECA", options);
                    
                    string opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1":
                            await GestionarLibros(bookService, authorService);
                            break;
                        case "2":
                            await GestionarAutores(authorService);
                            break;
                        case "3":
                            await GestionarPrestamos(loanService, bookService);
                            break;
                        case "4":
                            salir = true;
                            ConsoleHelper.ShowLoadingAnimation("Cerrando el sistema", 1000);
                            ConsoleHelper.ShowSuccess("¡Gracias por usar el Sistema de Gestión de Biblioteca!");
                            break;
                        default:
                            ConsoleHelper.ShowError("Opción no válida");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.ShowError($"Error al inicializar la base de datos: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                Console.WriteLine("Presione cualquier tecla para salir...");
                Console.ReadKey();
            }
        }

        private static IServiceProvider ConfigureServices(IConfiguration configuration)
        {
            var services = new ServiceCollection();

            // Registrar DbContext
            services.AddDbContext<BibliotecaDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            // Registrar servicios
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<ILoanService, LoanService>();
            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IAuthorRepository, AuthorRepository>();
            services.AddScoped<ILoanRepository, LoanRepository>();

            return services.BuildServiceProvider();
        }

        private static async Task GestionarLibros(IBookService bookService, IAuthorService authorService)
        {
            bool volver = false;
            while (!volver)
            {
                var options = new List<string>
                {
                    "Ver todos los libros",
                    "Buscar libro por ID",
                    "Agregar nuevo libro",
                    "Actualizar libro",
                    "Eliminar libro",
                    "Volver al menú principal"
                };
                
                ConsoleHelper.ShowMenu("GESTIÓN DE LIBROS", options);
                
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        ConsoleHelper.ShowLoadingAnimation("Cargando libros", 800);
                        var libros = await bookService.GetAllBooksAsync();
                        
                        ConsoleHelper.ShowTitle("LISTA DE LIBROS");
                        
                        ConsoleHelper.ShowTable(
                            libros.ToList(),
                            libro => new string[] 
                            { 
                                libro.Id.ToString(), 
                                libro.Title, 
                                libro.Author?.Name ?? "Sin autor", 
                                libro.YearPublished?.ToString() ?? "Desconocido" 
                            },
                            new string[] { "ID", "Título", "Autor", "Año" }
                        );
                        
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "2":
                        string idStr = ConsoleHelper.PromptWithValidation(
                            "Ingrese el ID del libro",
                            s => int.TryParse(s, out _),
                            "ID inválido. Debe ser un número entero."
                        );
                        
                        int libroId = int.Parse(idStr);
                        ConsoleHelper.ShowLoadingAnimation("Buscando libro", 500);
                        
                        var libro = await bookService.GetBookByIdAsync(libroId);
                        if (libro != null)
                        {
                            ConsoleHelper.ShowTitle("DETALLES DEL LIBRO");
                            Console.WriteLine($" ID: {libro.Id}");
                            Console.WriteLine($" Título: {libro.Title}");
                            Console.WriteLine($" Autor: {libro.Author?.Name ?? "Sin autor"}");
                            Console.WriteLine($" Año: {libro.YearPublished}");
                            Console.WriteLine($" Fecha de registro: {libro.CreatedAt.ToShortDateString()}");
                        }
                        else
                        {
                            ConsoleHelper.ShowError("Libro no encontrado");
                        }
                        
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "3":
                        ConsoleHelper.ShowTitle("AGREGAR NUEVO LIBRO");
                        
                        string titulo = ConsoleHelper.PromptWithValidation(
                            "Título",
                            s => !string.IsNullOrWhiteSpace(s),
                            "El título no puede estar vacío"
                        );
                        
                        string anioStr = ConsoleHelper.Prompt("Año de publicación (Enter para omitir)");
                        int? anio = !string.IsNullOrWhiteSpace(anioStr) && int.TryParse(anioStr, out int a) ? a : null;
                        
                        // Mostrar autores disponibles
                        ConsoleHelper.ShowLoadingAnimation("Cargando autores", 500);
                        var autores = await authorService.GetAllAuthorsAsync();
                        
                        ConsoleHelper.ShowTitle("AUTORES DISPONIBLES");
                        ConsoleHelper.ShowTable(
                            autores.ToList(),
                            autor => new string[] { autor.Id.ToString(), autor.Name, autor.Country },
                            new string[] { "ID", "Nombre", "País" }
                        );
                        
                        string autorIdStr = ConsoleHelper.Prompt("ID del autor (0 para ninguno)");
                        int.TryParse(autorIdStr, out int autorId);
                        
                        var nuevoLibro = new Book
                        {
                            Title = titulo,
                            YearPublished = anio,
                            AuthorId = autorId > 0 ? autorId : null
                        };
                        
                        ConsoleHelper.ShowLoadingAnimation("Guardando libro", 800);
                        await bookService.AddBookAsync(nuevoLibro);
                        ConsoleHelper.ShowSuccess("Libro agregado correctamente");
                        break;

                    case "4":
                        string idActualizarStr = ConsoleHelper.PromptWithValidation(
                            "Ingrese el ID del libro a actualizar",
                            s => int.TryParse(s, out _),
                            "ID inválido. Debe ser un número entero."
                        );
                        
                        int idActualizar = int.Parse(idActualizarStr);
                        ConsoleHelper.ShowLoadingAnimation("Buscando libro", 500);
                        
                        var libroExistente = await bookService.GetBookByIdAsync(idActualizar);
                        if (libroExistente != null)
                        {
                            ConsoleHelper.ShowTitle("ACTUALIZAR LIBRO");
                            Console.WriteLine($" Libro actual: {libroExistente.Title} ({libroExistente.YearPublished})");
                            
                            string nuevoTitulo = ConsoleHelper.Prompt($"Nuevo título ({libroExistente.Title})");
                            if (!string.IsNullOrWhiteSpace(nuevoTitulo))
                            {
                                libroExistente.Title = nuevoTitulo;
                            }
                            
                            string nuevoAnio = ConsoleHelper.Prompt($"Nuevo año de publicación ({libroExistente.YearPublished})");
                            if (!string.IsNullOrWhiteSpace(nuevoAnio) && int.TryParse(nuevoAnio, out int anioActualizado))
                            {
                                libroExistente.YearPublished = anioActualizado;
                            }
                            
                            ConsoleHelper.ShowLoadingAnimation("Actualizando libro", 800);
                            await bookService.UpdateBookAsync(libroExistente);
                            ConsoleHelper.ShowSuccess("Libro actualizado correctamente");
                        }
                        else
                        {
                            ConsoleHelper.ShowError("Libro no encontrado");
                        }
                        break;

                    case "5":
                        string idEliminarStr = ConsoleHelper.PromptWithValidation(
                            "Ingrese el ID del libro a eliminar",
                            s => int.TryParse(s, out _),
                            "ID inválido. Debe ser un número entero."
                        );
                        
                        int idEliminar = int.Parse(idEliminarStr);
                        
                        // Confirmar eliminación
                        string confirmacion = ConsoleHelper.PromptWithValidation(
                            "¿Está seguro de eliminar este libro? (S/N)",
                            s => s.ToUpper() == "S" || s.ToUpper() == "N",
                            "Respuesta inválida. Ingrese S para confirmar o N para cancelar."
                        );
                        
                        if (confirmacion.ToUpper() == "S")
                        {
                            ConsoleHelper.ShowLoadingAnimation("Eliminando libro", 800);
                            var resultado = await bookService.DeleteBookAsync(idEliminar);
                            if (resultado)
                            {
                                ConsoleHelper.ShowSuccess("Libro eliminado correctamente");
                            }
                            else
                            {
                                ConsoleHelper.ShowError("No se pudo eliminar el libro. Verifique que exista y no tenga préstamos asociados");
                            }
                        }
                        break;

                    case "6":
                        volver = true;
                        break;

                    default:
                        ConsoleHelper.ShowError("Opción no válida");
                        break;
                }
            }
        }

        private static async Task GestionarAutores(IAuthorService authorService)
        {
            bool volver = false;
            while (!volver)
            {
                var options = new List<string>
                {
                    "Ver todos los autores",
                    "Buscar autor por ID",
                    "Agregar nuevo autor",
                    "Actualizar autor",
                    "Eliminar autor",
                    "Volver al menú principal"
                };
                
                ConsoleHelper.ShowMenu("GESTIÓN DE AUTORES", options);
                
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        ConsoleHelper.ShowLoadingAnimation("Cargando autores", 800);
                        var autores = await authorService.GetAllAuthorsAsync();
                        
                        ConsoleHelper.ShowTitle("LISTA DE AUTORES");
                        
                        ConsoleHelper.ShowTable(
                            autores.ToList(),
                            autor => new string[] { autor.Id.ToString(), autor.Name, autor.Country },
                            new string[] { "ID", "Nombre", "País" }
                        );
                        
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "2":
                        string idStr = ConsoleHelper.PromptWithValidation(
                            "Ingrese el ID del autor",
                            s => int.TryParse(s, out _),
                            "ID inválido. Debe ser un número entero."
                        );
                        
                        int autorId = int.Parse(idStr);
                        ConsoleHelper.ShowLoadingAnimation("Buscando autor", 500);
                        
                        var autor = await authorService.GetAuthorByIdAsync(autorId);
                        if (autor != null)
                        {
                            ConsoleHelper.ShowTitle("DETALLES DEL AUTOR");
                            Console.WriteLine($" ID: {autor.Id}");
                            Console.WriteLine($" Nombre: {autor.Name}");
                            Console.WriteLine($" País: {autor.Country}");
                            Console.WriteLine($" Biografía: {autor.Bio}");
                            Console.WriteLine($" Fecha de registro: {autor.CreatedAt.ToShortDateString()}");
                        }
                        else
                        {
                            ConsoleHelper.ShowError("Autor no encontrado");
                        }
                        
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "3":
                        ConsoleHelper.ShowTitle("AGREGAR NUEVO AUTOR");
                        
                        string nombre = ConsoleHelper.PromptWithValidation(
                            "Nombre",
                            s => !string.IsNullOrWhiteSpace(s),
                            "El nombre no puede estar vacío"
                        );
                        
                        string pais = ConsoleHelper.Prompt("País");
                        string bio = ConsoleHelper.Prompt("Biografía");
                        
                        var nuevoAutor = new Author
                        {
                            Name = nombre,
                            Country = pais,
                            Bio = bio
                        };
                        
                        ConsoleHelper.ShowLoadingAnimation("Guardando autor", 800);
                        await authorService.AddAuthorAsync(nuevoAutor);
                        ConsoleHelper.ShowSuccess("Autor agregado correctamente");
                        break;

                    case "4":
                        string idActualizarStr = ConsoleHelper.PromptWithValidation(
                            "Ingrese el ID del autor a actualizar",
                            s => int.TryParse(s, out _),
                            "ID inválido. Debe ser un número entero."
                        );
                        
                        int idActualizar = int.Parse(idActualizarStr);
                        ConsoleHelper.ShowLoadingAnimation("Buscando autor", 500);
                        
                        var autorExistente = await authorService.GetAuthorByIdAsync(idActualizar);
                        if (autorExistente != null)
                        {
                            ConsoleHelper.ShowTitle("ACTUALIZAR AUTOR");
                            Console.WriteLine($" Autor actual: {autorExistente.Name} ({autorExistente.Country})");
                            
                            string nuevoNombre = ConsoleHelper.Prompt($"Nuevo nombre ({autorExistente.Name})");
                            if (!string.IsNullOrWhiteSpace(nuevoNombre))
                            {
                                autorExistente.Name = nuevoNombre;
                            }
                            
                            string nuevoPais = ConsoleHelper.Prompt($"Nuevo país ({autorExistente.Country})");
                            if (!string.IsNullOrWhiteSpace(nuevoPais))
                            {
                                autorExistente.Country = nuevoPais;
                            }
                            
                            string nuevaBio = ConsoleHelper.Prompt($"Nueva biografía ({autorExistente.Bio})");
                            if (!string.IsNullOrWhiteSpace(nuevaBio))
                            {
                                autorExistente.Bio = nuevaBio;
                            }
                            
                            ConsoleHelper.ShowLoadingAnimation("Actualizando autor", 800);
                            await authorService.UpdateAuthorAsync(autorExistente);
                            ConsoleHelper.ShowSuccess("Autor actualizado correctamente");
                        }
                        else
                        {
                            ConsoleHelper.ShowError("Autor no encontrado");
                        }
                        break;

                    case "5":
                        string idEliminarStr = ConsoleHelper.PromptWithValidation(
                            "Ingrese el ID del autor a eliminar",
                            s => int.TryParse(s, out _),
                            "ID inválido. Debe ser un número entero."
                        );
                        
                        int idEliminar = int.Parse(idEliminarStr);
                        
                        // Confirmar eliminación
                        string confirmacion = ConsoleHelper.PromptWithValidation(
                            "¿Está seguro de eliminar este autor? (S/N)",
                            s => s.ToUpper() == "S" || s.ToUpper() == "N",
                            "Respuesta inválida. Ingrese S para confirmar o N para cancelar."
                        );
                        
                        if (confirmacion.ToUpper() == "S")
                        {
                            ConsoleHelper.ShowLoadingAnimation("Eliminando autor", 800);
                            var resultado = await authorService.DeleteAuthorAsync(idEliminar);
                            if (resultado)
                            {
                                ConsoleHelper.ShowSuccess("Autor eliminado correctamente");
                            }
                            else
                            {
                                ConsoleHelper.ShowError("No se pudo eliminar el autor. Verifique que exista y no tenga libros asociados");
                            }
                        }
                        break;

                    case "6":
                        volver = true;
                        break;

                    default:
                        ConsoleHelper.ShowError("Opción no válida");
                        break;
                }
            }
        }

        private static async Task GestionarPrestamos(ILoanService loanService, IBookService bookService)
        {
            bool volver = false;
            while (!volver)
            {
                var options = new List<string>
                {
                    "Ver todos los préstamos",
                    "Buscar préstamo por ID",
                    "Registrar nuevo préstamo",
                    "Registrar devolución",
                    "Volver al menú principal"
                };
                
                ConsoleHelper.ShowMenu("GESTIÓN DE PRÉSTAMOS", options);
                
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        ConsoleHelper.ShowLoadingAnimation("Cargando préstamos", 800);
                        var prestamos = await loanService.GetAllLoansAsync();
                        
                        ConsoleHelper.ShowTitle("LISTA DE PRÉSTAMOS");
                        
                        ConsoleHelper.ShowTable(
                            prestamos.ToList(),
                            prestamo => new string[] 
                            { 
                                prestamo.Id.ToString(), 
                                prestamo.Book?.Title ?? "Desconocido", 
                                prestamo.BorrowerName, 
                                prestamo.LoanDate.ToShortDateString(),
                                prestamo.ReturnDate.HasValue ? "Devuelto" : "Prestado"
                            },
                            new string[] { "ID", "Libro", "Prestatario", "Fecha préstamo", "Estado" }
                        );
                        
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "2":
                        string idStr = ConsoleHelper.PromptWithValidation(
                            "Ingrese el ID del préstamo",
                            s => int.TryParse(s, out _),
                            "ID inválido. Debe ser un número entero."
                        );
                        
                        int prestamoId = int.Parse(idStr);
                        ConsoleHelper.ShowLoadingAnimation("Buscando préstamo", 500);
                        
                        var prestamo = await loanService.GetLoanByIdAsync(prestamoId);
                        if (prestamo != null)
                        {
                            string estado = prestamo.ReturnDate.HasValue ? $"Devuelto el {prestamo.ReturnDate.Value.ToShortDateString()}" : "Prestado";
                            
                            ConsoleHelper.ShowTitle("DETALLES DEL PRÉSTAMO");
                            Console.WriteLine($" ID: {prestamo.Id}");
                            Console.WriteLine($" Libro: {prestamo.Book?.Title ?? "Desconocido"}");
                            Console.WriteLine($" Prestatario: {prestamo.BorrowerName}");
                            Console.WriteLine($" Fecha de préstamo: {prestamo.LoanDate.ToShortDateString()}");
                            Console.WriteLine($" Fecha de devolución prevista: {prestamo.DueDate.ToShortDateString()}");
                            Console.WriteLine($" Estado: {estado}");
                            
                            // Mostrar días de retraso si corresponde
                            if (!prestamo.ReturnDate.HasValue && DateTime.Now > prestamo.DueDate)
                            {
                                int diasRetraso = (int)(DateTime.Now - prestamo.DueDate).TotalDays;
                                Console.ForegroundColor = ConsoleHelper.ErrorColor;
                                Console.WriteLine($" Días de retraso: {diasRetraso}");
                                Console.ResetColor();
                            }
                        }
                        else
                        {
                            ConsoleHelper.ShowError("Préstamo no encontrado");
                        }
                        
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "3":
                        // Mostrar libros disponibles
                        ConsoleHelper.ShowLoadingAnimation("Cargando libros disponibles", 800);
                        var libros = await bookService.GetAvailableBooksAsync();
                        
                        ConsoleHelper.ShowTitle("LIBROS DISPONIBLES PARA PRÉSTAMO");
                        
                        if (libros.Count() == 0)
                        {
                            ConsoleHelper.ShowWarning("No hay libros disponibles para préstamo");
                            break;
                        }
                        
                        ConsoleHelper.ShowTable(
                            libros.ToList(),
                            libro => new string[] 
                            { 
                                libro.Id.ToString(), 
                                libro.Title, 
                                libro.Author?.Name ?? "Sin autor", 
                                libro.YearPublished?.ToString() ?? "Desconocido" 
                            },
                            new string[] { "ID", "Título", "Autor", "Año" }
                        );
                        
                        string libroIdStr = ConsoleHelper.PromptWithValidation(
                            "ID del libro a prestar",
                            s => int.TryParse(s, out _),
                            "ID inválido. Debe ser un número entero."
                        );
                        
                        int libroId = int.Parse(libroIdStr);
                        ConsoleHelper.ShowLoadingAnimation("Verificando libro", 500);
                        
                        var libro = await bookService.GetBookByIdAsync(libroId);
                        if (libro != null)
                        {
                            string prestatario = ConsoleHelper.PromptWithValidation(
                                "Nombre del prestatario",
                                s => !string.IsNullOrWhiteSpace(s),
                                "El nombre del prestatario no puede estar vacío"
                            );
                            
                            string diasStr = ConsoleHelper.Prompt("Días de préstamo (Enter para 14 días por defecto)");
                            int dias = !string.IsNullOrWhiteSpace(diasStr) && int.TryParse(diasStr, out int d) ? d : 14;
                            
                            var nuevoPrestamo = new Loan
                            {
                                BookId = libroId,
                                BorrowerName = prestatario,
                                LoanDate = DateTime.Now,
                                DueDate = DateTime.Now.AddDays(dias)
                            };
                            
                            ConsoleHelper.ShowLoadingAnimation("Registrando préstamo", 800);
                            await loanService.AddLoanAsync(nuevoPrestamo);
                            ConsoleHelper.ShowSuccess("Préstamo registrado correctamente");
                        }
                        else
                        {
                            ConsoleHelper.ShowError("Libro no encontrado");
                        }
                        break;

                    case "4":
                        // Mostrar préstamos activos
                        ConsoleHelper.ShowLoadingAnimation("Cargando préstamos activos", 800);
                        var prestamosActivos = await loanService.GetActiveLoansAsync();
                        
                        ConsoleHelper.ShowTitle("PRÉSTAMOS ACTIVOS");
                        
                        if (prestamosActivos.Count() == 0)
                        {
                            ConsoleHelper.ShowWarning("No hay préstamos activos para devolver");
                            break;
                        }
                        
                        ConsoleHelper.ShowTable(
                            prestamosActivos.ToList(),
                            prestamo => new string[] 
                            { 
                                prestamo.Id.ToString(), 
                                prestamo.Book?.Title ?? "Desconocido", 
                                prestamo.BorrowerName, 
                                prestamo.LoanDate.ToShortDateString(),
                                prestamo.DueDate.ToShortDateString(),
                                DateTime.Now > prestamo.DueDate ? $"Retrasado ({(int)(DateTime.Now - prestamo.DueDate).TotalDays} días)" : "En tiempo"
                            },
                            new string[] { "ID", "Libro", "Prestatario", "Fecha préstamo", "Fecha devolución", "Estado" }
                        );
                        
                        string idDevolucionStr = ConsoleHelper.PromptWithValidation(
                            "ID del préstamo a devolver",
                            s => int.TryParse(s, out _),
                            "ID inválido. Debe ser un número entero."
                        );
                        
                        int idDevolucion = int.Parse(idDevolucionStr);
                        
                        ConsoleHelper.ShowLoadingAnimation("Registrando devolución", 800);
                        var resultado = await loanService.ReturnLoanAsync(idDevolucion);
                        if (resultado)
                        {
                            ConsoleHelper.ShowSuccess("Devolución registrada correctamente");
                        }
                        else
                        {
                            ConsoleHelper.ShowError("No se pudo registrar la devolución. Verifique que el préstamo exista y esté activo");
                        }
                        break;

                    case "5":
                        volver = true;
                        break;

                    default:
                        ConsoleHelper.ShowError("Opción no válida");
                        break;
                }
            }
        }
    }
}
