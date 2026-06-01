using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionEscolar
{
    public class FormAlumnos : Form
    {
        // ── Controles ──
        private DataGridView dgvAlumnos;
        private TextBox txtNombre, txtApellido, txtCalificacion, txtBuscar;
        private ComboBox cmbMateria;
        private Button btnAgregar, btnEditar, btnEliminar, btnLimpiar, btnBuscar, btnMostrarTodos;
        private Label lblTitulo, lblID;

        public FormAlumnos()
        {
            InitializeComponent();
            CargarComboMaterias();
            CargarAlumnos();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Alumnos";
            this.Size = new Size(860, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            // ── Título ──
            lblTitulo = new Label
            {
                Text = "🎓  Gestión de Alumnos",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 160),
                AutoSize = true,
                Location = new Point(16, 14)
            };

            // ── Panel formulario ──
            var panelForm = new Panel
            {
                Location = new Point(16, 50),
                Size = new Size(810, 150),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // ID (solo lectura)
            var lblIDLabel = new Label { Text = "ID:", Location = new Point(10, 12), AutoSize = true };
            lblID = new Label
            {
                Text = "(auto)",
                Location = new Point(10, 30),
                AutoSize = true,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 9, FontStyle.Italic)
            };

            // Nombre
            var lblNombre = new Label { Text = "Nombre:", Location = new Point(70, 12), AutoSize = true };
            txtNombre = new TextBox { Location = new Point(70, 30), Width = 150 };

            // Apellido
            var lblApellido = new Label { Text = "Apellido:", Location = new Point(235, 12), AutoSize = true };
            txtApellido = new TextBox { Location = new Point(235, 30), Width = 150 };

            // Calificación
            var lblCal = new Label { Text = "Calificación (0-10):", Location = new Point(400, 12), AutoSize = true };
            txtCalificacion = new TextBox { Location = new Point(400, 30), Width = 90 };

            // Materia
            var lblMateria = new Label { Text = "Materia:", Location = new Point(510, 12), AutoSize = true };
            cmbMateria = new ComboBox
            {
                Location = new Point(510, 30),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Botones de acción
            btnAgregar  = CrearBoton("➕ Agregar",  Color.FromArgb(30, 130, 76),   new Point(10, 80));
            btnEditar   = CrearBoton("✏️ Editar",   Color.FromArgb(40, 100, 180),  new Point(125, 80));
            btnEliminar = CrearBoton("🗑 Eliminar", Color.FromArgb(190, 50, 50),   new Point(240, 80));
            btnLimpiar  = CrearBoton("🔄 Limpiar",  Color.FromArgb(120, 120, 120), new Point(355, 80));

            btnAgregar.Click  += BtnAgregar_Click;
            btnEditar.Click   += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnLimpiar.Click  += (s, ev) => LimpiarFormulario();

            panelForm.Controls.AddRange(new Control[]
            {
                lblIDLabel, lblID, lblNombre, txtNombre, lblApellido, txtApellido,
                lblCal, txtCalificacion, lblMateria, cmbMateria,
                btnAgregar, btnEditar, btnEliminar, btnLimpiar
            });

            // ── Panel búsqueda ──
            var panelBusqueda = new Panel
            {
                Location = new Point(16, 210),
                Size = new Size(810, 44),
                BackColor = Color.FromArgb(230, 235, 245),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblBuscar = new Label { Text = "🔍 Buscar:", Location = new Point(8, 12), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            txtBuscar = new TextBox { Location = new Point(78, 9), Width = 280, Height = 24 };
            txtBuscar.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Enter) BtnBuscar_Click(s, ev); };

            btnBuscar      = CrearBoton("Buscar",      Color.FromArgb(60, 110, 200), new Point(368, 7));
            btnMostrarTodos = CrearBoton("Mostrar todos", Color.FromArgb(80, 80, 80), new Point(480, 7));
            btnBuscar.Size      = new Size(100, 28);
            btnMostrarTodos.Size = new Size(120, 28);
            btnBuscar.Click      += BtnBuscar_Click;
            btnMostrarTodos.Click += (s, ev) => { txtBuscar.Clear(); CargarAlumnos(); };

            panelBusqueda.Controls.AddRange(new Control[] { lblBuscar, txtBuscar, btnBuscar, btnMostrarTodos });

            // ── DataGridView ──
            dgvAlumnos = new DataGridView
            {
                Location = new Point(16, 265),
                Size = new Size(810, 260),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None
            };
            dgvAlumnos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 80, 160);
            dgvAlumnos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAlumnos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvAlumnos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 220, 255);
            dgvAlumnos.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvAlumnos.CellClick += DgvAlumnos_CellClick;

            this.Controls.AddRange(new Control[] { lblTitulo, panelForm, panelBusqueda, dgvAlumnos });
        }

        private Button CrearBoton(string texto, Color color, Point ubicacion)
        {
            return new Button
            {
                Text = texto,
                Location = ubicacion,
                Size = new Size(108, 32),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
        }

        // ── Cargar combo de materias activas ──
        public void CargarComboMaterias()
        {
            cmbMateria.Items.Clear();
            var materias = GestorArchivos.LeerMaterias();
            foreach (var m in materias)
                if (m.Activa)
                    cmbMateria.Items.Add(m.Nombre);
        }

        // ── Cargar todos los alumnos ──
        private void CargarAlumnos()
        {
            var alumnos = GestorArchivos.LeerAlumnos();
            MostrarAlumnos(alumnos);
        }

        private void MostrarAlumnos(System.Collections.Generic.List<Alumno> alumnos)
        {
            dgvAlumnos.DataSource = null;
            dgvAlumnos.Columns.Clear();
            dgvAlumnos.DataSource = alumnos;

            if (dgvAlumnos.Columns.Count > 0)
            {
                dgvAlumnos.Columns["ID"].HeaderText            = "ID";
                dgvAlumnos.Columns["Nombre"].HeaderText        = "Nombre";
                dgvAlumnos.Columns["Apellido"].HeaderText      = "Apellido";
                dgvAlumnos.Columns["Calificacion"].HeaderText  = "Calificación";
                dgvAlumnos.Columns["Materia"].HeaderText       = "Materia";
                dgvAlumnos.Columns["NombreCompleto"].Visible   = false;

                dgvAlumnos.Columns["ID"].FillWeight           = 40;
                dgvAlumnos.Columns["Nombre"].FillWeight        = 150;
                dgvAlumnos.Columns["Apellido"].FillWeight      = 150;
                dgvAlumnos.Columns["Calificacion"].FillWeight  = 80;
                dgvAlumnos.Columns["Materia"].FillWeight       = 180;

                // Colorear por calificación
                foreach (DataGridViewRow row in dgvAlumnos.Rows)
                {
                    var a = (Alumno)row.DataBoundItem;
                    if (a.Calificacion >= 9)
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(20, 130, 60);
                    else if (a.Calificacion < 6)
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(180, 40, 40);
                }
            }
        }

        // ── Clic en fila ──
        private void DgvAlumnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var a = (Alumno)dgvAlumnos.Rows[e.RowIndex].DataBoundItem;
            lblID.Text          = a.ID.ToString();
            txtNombre.Text      = a.Nombre;
            txtApellido.Text    = a.Apellido;
            txtCalificacion.Text = a.Calificacion.ToString("F2");
            cmbMateria.SelectedItem = a.Materia;
        }

        // ── Agregar ──
        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            var alumnos = GestorArchivos.LeerAlumnos();
            var nuevo = new Alumno(
                GestorArchivos.SiguienteIDAlumno(),
                txtNombre.Text.Trim(),
                txtApellido.Text.Trim(),
                double.Parse(txtCalificacion.Text.Trim()),
                cmbMateria.SelectedItem.ToString());

            alumnos.Add(nuevo);
            GestorArchivos.GuardarAlumnos(alumnos);
            LimpiarFormulario();
            CargarAlumnos();
            MessageBox.Show("Alumno registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── Editar ──
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(lblID.Text, out int id))
            { MessageBox.Show("Selecciona un alumno de la tabla.", "Aviso"); return; }
            if (!Validar()) return;

            var alumnos = GestorArchivos.LeerAlumnos();
            var idx = alumnos.FindIndex(a => a.ID == id);
            if (idx < 0) { MessageBox.Show("Alumno no encontrado.", "Error"); return; }

            alumnos[idx] = new Alumno(
                id,
                txtNombre.Text.Trim(),
                txtApellido.Text.Trim(),
                double.Parse(txtCalificacion.Text.Trim()),
                cmbMateria.SelectedItem.ToString());

            GestorArchivos.GuardarAlumnos(alumnos);
            LimpiarFormulario();
            CargarAlumnos();
            MessageBox.Show("Alumno actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── Eliminar ──
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(lblID.Text, out int id))
            { MessageBox.Show("Selecciona un alumno de la tabla.", "Aviso"); return; }

            var alumnos = GestorArchivos.LeerAlumnos();
            var alumno = alumnos.Find(a => a.ID == id);
            if (alumno == null) { MessageBox.Show("Alumno no encontrado.", "Error"); return; }

            var res = MessageBox.Show($"¿Eliminar a {alumno.NombreCompleto}?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;

            alumnos.Remove(alumno);
            GestorArchivos.GuardarAlumnos(alumnos);
            LimpiarFormulario();
            CargarAlumnos();
        }

        // ── Buscar ──
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            var criterio = txtBuscar.Text.Trim();
            if (string.IsNullOrWhiteSpace(criterio)) { CargarAlumnos(); return; }
            var resultado = GestorArchivos.BuscarAlumnos(criterio);
            MostrarAlumnos(resultado);
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            { MessageBox.Show("El nombre es obligatorio.", "Validación"); return false; }
            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            { MessageBox.Show("El apellido es obligatorio.", "Validación"); return false; }
            if (!double.TryParse(txtCalificacion.Text.Trim(), out double cal) || cal < 0 || cal > 10)
            { MessageBox.Show("La calificación debe ser un número entre 0 y 10.", "Validación"); return false; }
            if (cmbMateria.SelectedIndex < 0)
            { MessageBox.Show("Selecciona una materia.", "Validación"); return false; }
            return true;
        }

        private void LimpiarFormulario()
        {
            lblID.Text = "(auto)";
            txtNombre.Clear();
            txtApellido.Clear();
            txtCalificacion.Clear();
            cmbMateria.SelectedIndex = -1;
            dgvAlumnos.ClearSelection();
        }
    }
}
