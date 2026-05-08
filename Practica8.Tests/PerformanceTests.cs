using NUnit.Framework;
using Practica8;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Practica8.Tests
{
    [TestFixture]
    public class PerformanceTests
    {
        private GestorTasques _gestor;

        [SetUp]
        public void Setup()
        {
            _gestor = new GestorTasques();
            _gestor.LimpiarTodasLasTasques();
        }

        [TearDown]
        public void Teardown()
        {
            _gestor.LimpiarTodasLasTasques();
        }

        /// <summary>
        /// Prueba de rendimiento: Insertar 10,000 tareas
        /// Mide el tiempo y la memoria utilizada
        /// </summary>
        [Test]
        public void InsertarMuchasTareas_10000_MedirRendimiento()
        {
            // Arrange
            int cantidadTareas = 10000;
            var sw = Stopwatch.StartNew();
            var inicialMemory = GC.GetTotalMemory(true);

            // Act
            for (int i = 0; i < cantidadTareas; i++)
            {
                _gestor.AfegirTasca($"Tarea {i + 1}", DateTime.Now.AddDays(i % 365));
            }

            sw.Stop();
            var finalMemory = GC.GetTotalMemory(false);
            var memoryUsed = (finalMemory - inicialMemory) / (1024.0 * 1024.0); // MB

            // Assert
            int countActual = _gestor.ContarTasques();
            Assert.That(countActual, Is.EqualTo(cantidadTareas));

            // Log de resultados
            TestContext.WriteLine($"Tiempo total: {sw.ElapsedMilliseconds} ms");
            TestContext.WriteLine($"Promedio por tarea: {(double)sw.ElapsedMilliseconds / cantidadTareas:F3} ms");
            TestContext.WriteLine($"Memoria utilizada: {memoryUsed:F2} MB");
            TestContext.WriteLine($"Tareas insertadas: {countActual}");

            // Verificar que no toma más de 60 segundos (límite razonable para 10k inserciones)
            Assert.That(sw.ElapsedMilliseconds, Is.LessThan(60000), 
                "La inserción de 10,000 tareas no debería tomar más de 60 segundos");
        }

        /// <summary>
        /// Prueba de rendimiento: Obtener todas las tareas
        /// </summary>
        [Test]
        public void ObtenerMuchasTareas_10000_MedirRendimiento()
        {
            // Arrange - Insertar tareas primero
            int cantidadTareas = 10000;
            for (int i = 0; i < cantidadTareas; i++)
            {
                _gestor.AfegirTasca($"Tarea {i + 1}", DateTime.Now.AddDays(i % 365));
            }

            var sw = Stopwatch.StartNew();
            var inicialMemory = GC.GetTotalMemory(true);

            // Act
            var tareas = _gestor.ObtenerTasques();

            sw.Stop();
            var finalMemory = GC.GetTotalMemory(false);
            var memoryUsed = (finalMemory - inicialMemory) / (1024.0 * 1024.0); // MB

            // Assert
            Assert.That(tareas.Count, Is.EqualTo(cantidadTareas));

            // Log de resultados
            TestContext.WriteLine($"Tiempo para obtener {cantidadTareas} tareas: {sw.ElapsedMilliseconds} ms");
            TestContext.WriteLine($"Promedio por tarea: {(double)sw.ElapsedMilliseconds / cantidadTareas:F4} ms");
            TestContext.WriteLine($"Memoria utilizada: {memoryUsed:F2} MB");
        }
    }
}
