namespace Practica8
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            textBoxDescripcion = new TextBox();
            label2 = new Label();
            dateTimePickerFecha = new DateTimePicker();
            btnAnadir = new Button();
            label3 = new Label();
            dataGridViewTasques = new DataGridView();
            btnEliminar = new Button();
            btnActualizar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTasques).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(133, 15);
            label1.TabIndex = 0;
            label1.Text = "Descripción de la tarea:";
            // 
            // textBoxDescripcion
            // 
            textBoxDescripcion.Location = new Point(12, 33);
            textBoxDescripcion.Multiline = true;
            textBoxDescripcion.Name = "textBoxDescripcion";
            textBoxDescripcion.Size = new Size(350, 60);
            textBoxDescripcion.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 100);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 2;
            label2.Text = "Fecha:";
            // 
            // dateTimePickerFecha
            // 
            dateTimePickerFecha.Location = new Point(12, 118);
            dateTimePickerFecha.Name = "dateTimePickerFecha";
            dateTimePickerFecha.Size = new Size(200, 23);
            dateTimePickerFecha.TabIndex = 3;
            // 
            // btnAnadir
            // 
            btnAnadir.BackColor = Color.LimeGreen;
            btnAnadir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAnadir.ForeColor = Color.White;
            btnAnadir.Location = new Point(12, 160);
            btnAnadir.Name = "btnAnadir";
            btnAnadir.Size = new Size(100, 35);
            btnAnadir.TabIndex = 4;
            btnAnadir.Text = "Añadir Tarea";
            btnAnadir.UseVisualStyleBackColor = false;
            btnAnadir.Click += BtnAnadir_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(400, 15);
            label3.Name = "label3";
            label3.Size = new Size(108, 21);
            label3.TabIndex = 5;
            label3.Text = "Lista Tareas:";
            // 
            // dataGridViewTasques
            // 
            dataGridViewTasques.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTasques.Location = new Point(400, 40);
            dataGridViewTasques.Name = "dataGridViewTasques";
            dataGridViewTasques.ReadOnly = true;
            dataGridViewTasques.Size = new Size(380, 300);
            dataGridViewTasques.TabIndex = 6;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(400, 350);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 35);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar Tarea";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.DeepSkyBlue;
            btnActualizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(680, 350);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(100, 35);
            btnActualizar.TabIndex = 8;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += BtnActualizar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(dataGridViewTasques);
            Controls.Add(label3);
            Controls.Add(btnAnadir);
            Controls.Add(dateTimePickerFecha);
            Controls.Add(label2);
            Controls.Add(textBoxDescripcion);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Gestor de Tareas";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewTasques).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxDescripcion;
        private Label label2;
        private DateTimePicker dateTimePickerFecha;
        private Button btnAnadir;
        private Label label3;
        private DataGridView dataGridViewTasques;
        private Button btnEliminar;
        private Button btnActualizar;
    }
}
