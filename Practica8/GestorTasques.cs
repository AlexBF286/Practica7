using System.Data.SQLite;
using System.IO;

namespace Practica8
{
    public class GestorTasques
    {
        private string _connectionString;
        private string _dbPath;

        public GestorTasques()
        {
            _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tareas.db");
            _connectionString = $"Data Source={_dbPath};Version=3;";
            InicializarBD();
        }

        private void InicializarBD()
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string query = @"CREATE TABLE IF NOT EXISTS Tasques (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    descripcion TEXT NOT NULL,
                    fecha TEXT NOT NULL,
                    completada INTEGER DEFAULT 0
                )";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void AfegirTasca(string descripcion, DateTime fecha)
        {
            // Validación: descripción no vacía
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                throw new ArgumentException("La descripción de la tarea no puede estar vacía.");
            }

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                // Consulta parametrizada - SEGURA contra inyección SQL
                string query = "INSERT INTO Tasques (descripcion, fecha, completada) VALUES (@descripcion, @fecha, 0)";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    // Añadir parámetros de forma segura
                    cmd.Parameters.AddWithValue("@descripcion", descripcion);
                    cmd.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"));

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<(int id, string descripcion, string fecha)> ObtenerTasques()
        {
            var tasques = new List<(int, string, string)>();

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT id, descripcion, fecha FROM Tasques ORDER BY id DESC";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32(0);
                            string descripcion = reader.GetString(1);
                            string fecha = reader.GetString(2);
                            tasques.Add((id, descripcion, fecha));
                        }
                    }
                }
            }

            return tasques;
        }

        public void EliminarTasca(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("El ID de la tarea debe ser mayor a 0.");
            }

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                // Consulta parametrizada - SEGURA
                string query = "DELETE FROM Tasques WHERE id = @id";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int ContarTasques()
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Tasques";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    return (int)(long)cmd.ExecuteScalar();
                }
            }
        }

        public void LimpiarTodasLasTasques()
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Tasques";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
