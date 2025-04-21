using System;
using System.Threading;
using System.Collections.Generic;

namespace BibliotecaApp.Presentation
{
    public static class ConsoleHelper
    {
        // Colores predefinidos
        public static ConsoleColor PrimaryColor = ConsoleColor.DarkCyan;
        public static ConsoleColor SecondaryColor = ConsoleColor.Cyan;
        public static ConsoleColor AccentColor = ConsoleColor.Yellow;
        public static ConsoleColor SuccessColor = ConsoleColor.Green;
        public static ConsoleColor ErrorColor = ConsoleColor.Red;
        public static ConsoleColor WarningColor = ConsoleColor.DarkYellow;
        
        // Mostrar el logo de la biblioteca
        public static void ShowLogo()
        {
            Console.ForegroundColor = PrimaryColor;
            Console.WriteLine(@"
    ██████╗ ██╗██████╗ ██╗     ██╗ ██████╗ ████████╗███████╗ ██████╗ █████╗ 
    ██╔══██╗██║██╔══██╗██║     ██║██╔═══██╗╚══██╔══╝██╔════╝██╔════╝██╔══██╗
    ██████╔╝██║██████╔╝██║     ██║██║   ██║   ██║   █████╗  ██║     ███████║
    ██╔══██╗██║██╔══██╗██║     ██║██║   ██║   ██║   ██╔══╝  ██║     ██╔══██║
    ██████╔╝██║██████╔╝███████╗██║╚██████╔╝   ██║   ███████╗╚██████╗██║  ██║
    ╚═════╝ ╚═╝╚═════╝ ╚══════╝╚═╝ ╚═════╝    ╚═╝   ╚══════╝ ╚═════╝╚═╝  ╚═╝
                                                                           
    ");
            Console.ResetColor();
        }
        
        // Mostrar un título con formato
        public static void ShowTitle(string title)
        {
            Console.Clear();
            Console.ForegroundColor = PrimaryColor;
            
            string border = new string('═', title.Length + 8);
            Console.WriteLine($"\n ╔{border}╗");
            Console.WriteLine($" ║   {title}   ║");
            Console.WriteLine($" ╚{border}╝\n");
            
            Console.ResetColor();
        }
        
        // Mostrar un menú con opciones
        public static void ShowMenu(string title, List<string> options)
        {
            ShowTitle(title);
            
            for (int i = 0; i < options.Count; i++)
            {
                Console.ForegroundColor = SecondaryColor;
                Console.Write($" [{i + 1}] ");
                Console.ResetColor();
                Console.WriteLine(options[i]);
            }
            
            Console.WriteLine();
            Console.ForegroundColor = AccentColor;
            Console.Write(" Seleccione una opción: ");
            Console.ResetColor();
        }
        
        // Mostrar un mensaje de éxito
        public static void ShowSuccess(string message)
        {
            Console.ForegroundColor = SuccessColor;
            Console.WriteLine($"\n ✓ {message}");
            Console.ResetColor();
            Console.WriteLine("\n Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }
        
        // Mostrar un mensaje de error
        public static void ShowError(string message)
        {
            Console.ForegroundColor = ErrorColor;
            Console.WriteLine($"\n ✗ {message}");
            Console.ResetColor();
            Console.WriteLine("\n Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }
        
        // Mostrar un mensaje de advertencia
        public static void ShowWarning(string message)
        {
            Console.ForegroundColor = WarningColor;
            Console.WriteLine($"\n ⚠ {message}");
            Console.ResetColor();
            Console.WriteLine("\n Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }
        
        // Mostrar una tabla de datos
        public static void ShowTable<T>(List<T> items, Func<T, string[]> rowSelector, string[] headers)
        {
            if (items == null || items.Count == 0)
            {
                ShowWarning("No hay elementos para mostrar.");
                return;
            }
            
            // Determinar el ancho de cada columna
            int[] columnWidths = new int[headers.Length];
            for (int i = 0; i < headers.Length; i++)
            {
                columnWidths[i] = headers[i].Length;
            }
            
            foreach (var item in items)
            {
                string[] row = rowSelector(item);
                for (int i = 0; i < row.Length; i++)
                {
                    if (row[i].Length > columnWidths[i])
                    {
                        columnWidths[i] = row[i].Length;
                    }
                }
            }
            
            // Crear la línea separadora
            string separator = "+";
            for (int i = 0; i < columnWidths.Length; i++)
            {
                separator += new string('-', columnWidths[i] + 2) + "+";
            }
            
            // Mostrar encabezados
            Console.WriteLine(separator);
            Console.Write("| ");
            for (int i = 0; i < headers.Length; i++)
            {
                Console.ForegroundColor = PrimaryColor;
                Console.Write(headers[i].PadRight(columnWidths[i]));
                Console.ResetColor();
                Console.Write(" | ");
            }
            Console.WriteLine();
            Console.WriteLine(separator);
            
            // Mostrar filas
            foreach (var item in items)
            {
                string[] row = rowSelector(item);
                Console.Write("| ");
                for (int i = 0; i < row.Length; i++)
                {
                    Console.Write(row[i].PadRight(columnWidths[i]) + " | ");
                }
                Console.WriteLine();
            }
            
            Console.WriteLine(separator);
        }
        
        // Mostrar una barra de progreso
        public static void ShowProgressBar(int progress, int total)
        {
            int progressBarWidth = 50;
            int filledWidth = (int)((double)progress / total * progressBarWidth);
            
            Console.Write("\r [");
            Console.ForegroundColor = SuccessColor;
            Console.Write(new string('█', filledWidth));
            Console.ResetColor();
            Console.Write(new string('░', progressBarWidth - filledWidth));
            Console.Write($"] {progress}/{total} ({(int)((double)progress / total * 100)}%)");
        }
        
        // Mostrar una animación de carga
        public static void ShowLoadingAnimation(string message, int durationMs)
        {
            string[] frames = { "⠋", "⠙", "⠹", "⠸", "⠼", "⠴", "⠦", "⠧", "⠇", "⠏" };
            int frameDelay = 100;
            int totalFrames = durationMs / frameDelay;
            
            for (int i = 0; i < totalFrames; i++)
            {
                Console.Write($"\r {frames[i % frames.Length]} {message}");
                Thread.Sleep(frameDelay);
            }
            Console.WriteLine();
        }
        
        // Solicitar un valor al usuario
        public static string Prompt(string message)
        {
            Console.ForegroundColor = AccentColor;
            Console.Write($" {message}: ");
            Console.ResetColor();
            return Console.ReadLine();
        }
        
        // Solicitar un valor al usuario con validación
        public static string PromptWithValidation(string message, Func<string, bool> validator, string errorMessage)
        {
            while (true)
            {
                string input = Prompt(message);
                if (validator(input))
                {
                    return input;
                }
                ShowError(errorMessage);
            }
        }
    }
}
