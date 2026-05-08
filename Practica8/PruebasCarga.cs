using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Practica8
{
    /// <summary>
    /// Utilidad para realizar pruebas de carga y rendimiento en el Gestor de Tareas
    /// </summary>
    public class PruebasCarga
    {
        private GestorTasques _gestor;

        public PruebasCarga(GestorTasques gestor)
        {
            _gestor = gestor ?? throw new ArgumentNullException(nameof(gestor));
        }

        /// <summary>
        /// Realiza una prueba de carga insertando múltiples tareas
        /// </summary>
        /// <returns>Información de la prueba realizada</returns>
        public ResultadoPrueba InsertarMuchasTareas(int cantidad)
        {
            var resultado = new ResultadoPrueba { Cantidad = cantidad };
            var sw = Stopwatch.StartNew();

            try
            {
                var inicialMemory = GC.GetTotalMemory(true);

                for (int i = 0; i < cantidad; i++)
                {
                    _gestor.AfegirTasca(
                        $"Tarea de prueba {i + 1}",
                        DateTime.Now.AddDays(i % 365)
                    );

                    // Reportar progreso cada 1000 registros
                    if ((i + 1) % 1000 == 0)
                    {
                        resultado.Progreso = (i + 1);
                    }
                }

                sw.Stop();
                var finalMemory = GC.GetTotalMemory(false);

                resultado.TiempoMs = sw.ElapsedMilliseconds;
                resultado.TiempoPromedioPorRegistroMs = (double)sw.ElapsedMilliseconds / cantidad;
                resultado.MemoriaUsadaMB = (finalMemory - inicialMemory) / (1024.0 * 1024.0);
                resultado.Exitoso = true;
                resultado.TareasActualesEnBD = _gestor.ContarTasques();
            }
            catch (Exception ex)
            {
                sw.Stop();
                resultado.Exitoso = false;
                resultado.ErrorMensaje = ex.Message;
            }

            return resultado;
        }

        /// <summary>
        /// Realiza una prueba de lectura de múltiples tareas
        /// </summary>
        public ResultadoPrueba LeerMuchasTareas()
        {
            var resultado = new ResultadoPrueba();
            var sw = Stopwatch.StartNew();

            try
            {
                var inicialMemory = GC.GetTotalMemory(true);
                var tareas = _gestor.ObtenerTasques();
                sw.Stop();
                var finalMemory = GC.GetTotalMemory(false);

                resultado.Cantidad = tareas.Count;
                resultado.TiempoMs = sw.ElapsedMilliseconds;
                resultado.TiempoPromedioPorRegistroMs = tareas.Count > 0 
                    ? (double)sw.ElapsedMilliseconds / tareas.Count 
                    : 0;
                resultado.MemoriaUsadaMB = (finalMemory - inicialMemory) / (1024.0 * 1024.0);
                resultado.Exitoso = true;
                resultado.TareasActualesEnBD = tareas.Count;
            }
            catch (Exception ex)
            {
                sw.Stop();
                resultado.Exitoso = false;
                resultado.ErrorMensaje = ex.Message;
            }

            return resultado;
        }

        /// <summary>
        /// Limpia todas las tareas para preparar nuevas pruebas
        /// </summary>
        public void LimpiarBD()
        {
            _gestor.LimpiarTodasLasTasques();
        }
    }

    /// <summary>
    /// Resultado de una prueba de rendimiento
    /// </summary>
    public class ResultadoPrueba
    {
        public bool Exitoso { get; set; }
        public int Cantidad { get; set; }
        public long TiempoMs { get; set; }
        public double TiempoPromedioPorRegistroMs { get; set; }
        public double MemoriaUsadaMB { get; set; }
        public int TareasActualesEnBD { get; set; }
        public int Progreso { get; set; }
        public string ErrorMensaje { get; set; } = "";

        public override string ToString()
        {
            if (!Exitoso)
                return $"❌ Error: {ErrorMensaje}";

            return $@"
╔════════════════════════════════════════╗
║      RESULTADO DE LA PRUEBA            ║
╠════════════════════════════════════════╣
║ Cantidad procesada: {Cantidad,20} │
║ Tiempo total: {TiempoMs,27} ms │
║ Promedio/registro: {TiempoPromedioPorRegistroMs,18} ms │
║ Memoria utilizada: {MemoriaUsadaMB,19} MB │
║ Tareas en BD: {TareasActualesEnBD,24} │
╚════════════════════════════════════════╝";
        }
    }
}
