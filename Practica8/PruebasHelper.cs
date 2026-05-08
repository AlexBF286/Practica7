using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace Practica8
{
    /// <summary>
    /// Clase helper para realizar pruebas de rendimiento y seguridad
    /// </summary>
    public class PruebasHelper
    {
        public static void DemostrarInyeccionSQL()
        {
            Console.WriteLine("=== DEMOSTRACIÓN DE INYECCIÓN SQL (VERSIÓN VULNERABLE) ===");
            Console.WriteLine("");
            Console.WriteLine("Este código muestra cómo se vería una versión VULNERABLE:");
            Console.WriteLine("");
            Console.WriteLine("CÓDIGO VULNERABLE (NO HAGAS ESTO):");
            Console.WriteLine(@"
// ❌ NUNCA HACER ESTO - VULNERABLE A SQL INJECTION
string descripcion = entrada_usuario; // Ej: Tarea', '2026-01-01', 0); DROP TABLE Tasques; --
string query = ""INSERT INTO Tasques (descripcion, fecha) VALUES ('"" + descripcion + ""', '2026-01-01')"";
SQLiteCommand cmd = new SQLiteCommand(query, conn);
cmd.ExecuteNonQuery();

// Si el usuario ingresa: Tarea', '2026-01-01', 0); DROP TABLE Tasques; --
// Se ejecutaría:
// INSERT INTO Tasques (descripcion, fecha) VALUES ('Tarea', '2026-01-01', 0); DROP TABLE Tasques; --, '2026-01-01')
// ¡¡LA TABLA SERÍA ELIMINADA!!
");

            Console.WriteLine("");
            Console.WriteLine("CÓDIGO SEGURO (LO QUE USAMOS):");
            Console.WriteLine(@"
// ✅ SEGURO - PARÁMETROS PARAMETRIZADOS
string query = ""INSERT INTO Tasques (descripcion, fecha) VALUES (@descripcion, @fecha)"";
SQLiteCommand cmd = new SQLiteCommand(query, conn);
cmd.Parameters.AddWithValue(""@descripcion"", descripcion);
cmd.Parameters.AddWithValue(""@fecha"", fecha);
cmd.ExecuteNonQuery();

// La entrada del usuario se trata como DATO, no como código SQL
// El SQL injection es imposible porque la estructura SQL está separada de los datos
");
        }

        public static void InsertarMuchasTareasParaRendimiento(GestorTasques gestor, int cantidad)
        {
            Console.WriteLine($"Insertando {cantidad} tareas para prueba de rendimiento...");
            var sw = Stopwatch.StartNew();

            for (int i = 0; i < cantidad; i++)
            {
                gestor.AfegirTasca($"Tarea de rendimiento {i + 1}", DateTime.Now.AddDays(i % 365));

                if ((i + 1) % 1000 == 0)
                {
                    Console.WriteLine($"  Progreso: {i + 1}/{cantidad} insertadas");
                }
            }

            sw.Stop();
            Console.WriteLine($"Inserción completada en {sw.ElapsedMilliseconds} ms ({sw.Elapsed.TotalSeconds:F2} segundos)");
        }

        public static void GenerarInformeRendimiento(GestorTasques gestor, int cantidadTareas)
        {
            Console.WriteLine("\n=== INFORME DE RENDIMIENTO ===");
            Console.WriteLine($"Cantidad de tareas en BD: {gestor.ContarTasques()}");

            // Medir tiempo de lectura
            var sw = Stopwatch.StartNew();
            var tareas = gestor.ObtenerTasques();
            sw.Stop();

            Console.WriteLine($"Tiempo para obtener {tareas.Count} tareas: {sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"Promedio por tarea: {(double)sw.ElapsedMilliseconds / tareas.Count:F4} ms");
        }
    }
}
