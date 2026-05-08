namespace Practica8
{
    public partial class Form1 : Form
    {
        private GestorTasques _gestorTasques;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _gestorTasques = new GestorTasques();
            CargarTasques();
        }

        private void CargarTasques()
        {
            try
            {
                var tasques = _gestorTasques.ObtenerTasques();
                dataGridViewTasques.DataSource = tasques
                    .Select(t => new { ID = t.id, Descripcion = t.descripcion, Fecha = t.fecha })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar tareas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAnadir_Click(object sender, EventArgs e)
        {
            try
            {
                string descripcion = textBoxDescripcion.Text;
                DateTime fecha = dateTimePickerFecha.Value;

                _gestorTasques.AfegirTasca(descripcion, fecha);

                MessageBox.Show("Tarea añadida exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBoxDescripcion.Clear();
                dateTimePickerFecha.Value = DateTime.Now;

                CargarTasques();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Validación: {ex.Message}", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al añadir tarea: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewTasques.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecciona una tarea para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int id = (int)dataGridViewTasques.SelectedRows[0].Cells[0].Value;

                DialogResult resultado = MessageBox.Show(
                    "¿Estás seguro de que deseas eliminar esta tarea?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    _gestorTasques.EliminarTasca(id);
                    MessageBox.Show("Tarea eliminada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarTasques();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar tarea: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            CargarTasques();
        }
    }
}
