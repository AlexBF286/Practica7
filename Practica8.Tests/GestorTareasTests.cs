using NUnit.Framework;
using Practica8;
using System;
using System.IO;

namespace Practica8.Tests
{
    [TestFixture]
    public class GestorTareasTests
    {
        private GestorTasques _gestor;
        private string _testDbPath;

        [SetUp]
        public void Setup()
        {
            // Usar una BD de prueba diferente
            _testDbPath = Path.Combine(Path.GetTempPath(), "TestTareas.db");
            if (File.Exists(_testDbPath))
            {
                File.Delete(_testDbPath);
            }

            _gestor = new GestorTasques();
        }

        [TearDown]
        public void Teardown()
        {
            // Limpiar BD de prueba
            if (File.Exists(_testDbPath))
            {
                try { File.Delete(_testDbPath); } catch { }
            }
        }

        /// <summary>
        /// Prueba: Validación de descripción vacía
        /// Debería lanzar ArgumentException
        /// </summary>
        [Test]
        public void AfegirTasca_ConDescripcionVacia_LanzaArgumentException()
        {
            // Arrange
            string descripcionVacia = "";
            DateTime fecha = DateTime.Now;

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
                _gestor.AfegirTasca(descripcionVacia, fecha)
            );

            Assert.That(ex.Message, Does.Contain("vacía"));
        }

        /// <summary>
        /// Prueba: Validación con espacios en blanco
        /// También debería lanzar excepción
        /// </summary>
        [Test]
        public void AfegirTasca_ConDescripcionEspacios_LanzaArgumentException()
        {
            // Arrange
            string descripcionEspacios = "   ";
            DateTime fecha = DateTime.Now;

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
                _gestor.AfegirTasca(descripcionEspacios, fecha)
            );

            Assert.That(ex.Message, Does.Contain("vacía"));
        }

        /// <summary>
        /// Prueba: Añadir tarea válida
        /// Debería completarse sin errores
        /// </summary>
        [Test]
        public void AfegirTasca_ConDatosValidos_AnadeTasquaExitosamente()
        {
            // Arrange
            string descripcion = "Tarea de prueba";
            DateTime fecha = DateTime.Now;
            int countAntes = _gestor.ContarTasques();

            // Act
            _gestor.AfegirTasca(descripcion, fecha);

            // Assert
            int countDespues = _gestor.ContarTasques();
            Assert.That(countDespues, Is.EqualTo(countAntes + 1));
        }

        /// <summary>
        /// Prueba: Obtener tareas
        /// </summary>
        [Test]
        public void ObtenerTasques_RetornaListaTasques()
        {
            // Arrange
            _gestor.AfegirTasca("Tarea 1", DateTime.Now);
            _gestor.AfegirTasca("Tarea 2", DateTime.Now);

            // Act
            var tasques = _gestor.ObtenerTasques();

            // Assert
            Assert.That(tasques, Is.Not.Null);
            Assert.That(tasques.Count, Is.GreaterThanOrEqualTo(2));
        }

        /// <summary>
        /// Prueba: Eliminar tarea
        /// </summary>
        [Test]
        public void EliminarTasca_ConIdValido_EliminaTasca()
        {
            // Arrange
            _gestor.AfegirTasca("Tarea a eliminar", DateTime.Now);
            var tasques = _gestor.ObtenerTasques();
            int id = tasques[0].id;
            int countAntes = _gestor.ContarTasques();

            // Act
            _gestor.EliminarTasca(id);

            // Assert
            int countDespues = _gestor.ContarTasques();
            Assert.That(countDespues, Is.EqualTo(countAntes - 1));
        }

        /// <summary>
        /// Prueba de Seguridad: Inyección SQL
        /// Valida que el código sea inmune a SQL injection
        /// </summary>
        [Test]
        public void AfegirTasca_ConInyeccionSQL_NuejaExecutarMaliciosamente()
        {
            // Arrange
            string inyeccion = "Tarea', '2026-01-01', 0); DROP TABLE Tasques; --";
            DateTime fecha = DateTime.Now;

            // Act & Assert
            // Esta tarea debe añadirse sin ejecutar la instrucción DROP TABLE
            _gestor.AfegirTasca(inyeccion, fecha);

            // Si llegamos aquí, la tabla NO fue eliminada (parámetros seguros funcionan)
            int count = _gestor.ContarTasques();
            Assert.That(count, Is.GreaterThan(0));

            // Verificar que la tabla existe
            var tasques = _gestor.ObtenerTasques();
            Assert.That(tasques, Is.Not.Null);
        }

        /// <summary>
        /// Prueba: Validación de ID inválido
        /// </summary>
        [Test]
        public void EliminarTasca_ConIdInvalido_LanzaArgumentException()
        {
            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
                _gestor.EliminarTasca(-1)
            );

            Assert.That(ex.Message, Does.Contain("mayor a 0"));
        }
    }
}
