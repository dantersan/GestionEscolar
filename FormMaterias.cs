using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionEscolar
{
    public class FormMaterias : Form
    {
        // ── Controles ──
        private DataGridView dgvMaterias;
        private TextBox txtNombre, txtCreditos;
        private CheckBox chkActiva;
        private Button btnAgregar, btnEditar, btnEliminar, btnLimpiar;
        private Label lblTitulo;

        public FormMaterias()
        {
            InitializeComponent();
            CargarMaterias();
        }

        private void InitializeComponent()
        {
            this.Text = "Gestión de Materias";
            this.Size = new Size(760, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            // ── Título ──
            lblTitulo = new Label
            {
                Text = "📚  Gestión de Materias",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 160),
                AutoSize = true,
                Location = new Point(16, 14)
            };

            // ── Panel formulario ──
            var panelForm = new Panel
            {
                Location = new Point(16, 50),
                Size = new Size(710, 120),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Nombre
            var lblNombre = new Label { Text = "Nombre de la Materia:", Location = new Point(10, 12), AutoSize = true };
            txtNombre = new TextBox { Location = new Point(10, 32), Width = 200, Height = 24 };

            // Créditos
            var lblCreditos = new Label { Text = "Créditos:", Location = new Point(230, 12), AutoSize = true };
            txtCreditos = new TextBox { Location = new Point(230, 32), Width = 80 };

            // Estatus
            chkActiva = new CheckBox
            {
                Text = "Materia Activada",
                Location = new Point(330, 34),
                AutoSize = true,
                Checked = true,
                ForeColor = Color.FromArgb(20, 140, 80)
            };

            // Botones
            btnAgregar = CrearBoton("➕ Agregar", Color.FromArgb(30, 130, 76), new Point(10, 72));
            btnEditar  = CrearBoton("✏️ Editar",  Color.FromArgb(40, 100, 180), new Point(125, 72));
            btnEliminar = CrearBoton("🗑 Eliminar", Color.FromArgb(190, 50, 50), new Point(240, 72));
            btnLimpiar  = CrearBoton("🔄 Limpiar",  Color.FromArgb(120, 120, 120), new Point(355, 72));

            btnAgregar.Click  += BtnAgregar_Click;
            btnEditar.Click   += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnLimpiar.Click  += (s, e) => LimpiarFormulario();

            panelForm.Controls.AddRange(new Control[]
            { lblNombre, txtNombre, lblCreditos, txtCreditos, chkActiva,
              btnAgregar, btnEditar, btnEliminar, btnLimpiar });

            // ── DataGridView ──
            dgvMaterias = new DataGridView
            {
                Location = new Point(16, 185),
                Size = new Size(710, 270),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None
            };
            dgvMaterias.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 80, 160);
            dgvMaterias.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMaterias.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvMaterias.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 220, 255);
            dgvMaterias.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvMaterias.CellClick += DgvMaterias_CellClick;

            this.Controls.AddRange(new Control[] { lblTitulo, panelForm, dgvMaterias });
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

        // ── Cargar datos ──
        private void CargarMaterias()
        {
            var materias = GestorArchivos.LeerMaterias();
            dgvMaterias.DataSource = null;
            dgvMaterias.Columns.Clear();

            dgvMaterias.DataSource = materias;

            if (dgvMaterias.Columns.Count > 0)
            {
                dgvMaterias.Columns["Nombre"].HeaderText    = "Nombre";
                dgvMaterias.Columns["Creditos"].HeaderText  = "Créditos";
                dgvMaterias.Columns["Activa"].Visible       = false;
                dgvMaterias.Columns["Estatus"].HeaderText   = "Estatus";

                // Color de fila según estatus
                foreach (DataGridViewRow row in dgvMaterias.Rows)
                {
                    var m = (Materia)row.DataBoundItem;
                    row.DefaultCellStyle.ForeColor = m.Activa ? Color.FromArgb(20, 120, 60) : Color.FromArgb(160, 50, 50);
                }
            }
        }

        // ── Clic en fila ──
        private void DgvMaterias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var m = (Materia)dgvMaterias.Rows[e.RowIndex].DataBoundItem;
            txtNombre.Text    = m.Nombre;
            txtCreditos.Text  = m.Creditos.ToString();
            chkActiva.Checked = m.Activa;
        }

        // ── Agregar ──
        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            if (GestorArchivos.ExisteMateria(txtNombre.Text.Trim()))
            {
                MessageBox.Show("Ya existe una materia con ese nombre.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var materias = GestorArchivos.LeerMaterias();
            materias.Add(new Materia(txtNombre.Text.Trim(), int.Parse(txtCreditos.Text.Trim()), chkActiva.Checked));
            GestorArchivos.GuardarMaterias(materias);
            LimpiarFormulario();
            CargarMaterias();
            MessageBox.Show("Materia agregada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── Editar ──
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvMaterias.CurrentRow == null) { MessageBox.Show("Selecciona una materia.", "Aviso"); return; }
            if (!Validar()) return;

            var original = (Materia)dgvMaterias.CurrentRow.DataBoundItem;
            var materias = GestorArchivos.LeerMaterias();
            var idx = materias.FindIndex(m => m.Nombre.Equals(original.Nombre, StringComparison.OrdinalIgnoreCase));

            if (idx < 0) { MessageBox.Show("No se encontró la materia.", "Error"); return; }

            string nombreNuevo = txtNombre.Text.Trim();
            // Si cambia nombre, actualizar alumnos
            if (!original.Nombre.Equals(nombreNuevo, StringComparison.OrdinalIgnoreCase))
                GestorArchivos.ActualizarMateriaEnAlumnos(original.Nombre, nombreNuevo);

            materias[idx] = new Materia(nombreNuevo, int.Parse(txtCreditos.Text.Trim()), chkActiva.Checked);
            GestorArchivos.GuardarMaterias(materias);
            LimpiarFormulario();
            CargarMaterias();
            MessageBox.Show("Materia actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── Eliminar ──
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvMaterias.CurrentRow == null) { MessageBox.Show("Selecciona una materia.", "Aviso"); return; }
            var m = (Materia)dgvMaterias.CurrentRow.DataBoundItem;

            var alumnos = GestorArchivos.AlumnosPorMateria(m.Nombre);
            if (alumnos.Count > 0)
            {
                MessageBox.Show($"No se puede eliminar: hay {alumnos.Count} alumno(s) inscritos en esta materia.",
                    "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = MessageBox.Show($"¿Eliminar la materia '{m.Nombre}'?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;

            var materias = GestorArchivos.LeerMaterias();
            materias.RemoveAll(x => x.Nombre.Equals(m.Nombre, StringComparison.OrdinalIgnoreCase));
            GestorArchivos.GuardarMaterias(materias);
            LimpiarFormulario();
            CargarMaterias();
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            { MessageBox.Show("El nombre de la materia es obligatorio.", "Validación"); return false; }
            if (!int.TryParse(txtCreditos.Text.Trim(), out int cr) || cr < 1)
            { MessageBox.Show("Los créditos deben ser un número entero positivo.", "Validación"); return false; }
            return true;
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtCreditos.Clear();
            chkActiva.Checked = true;
            dgvMaterias.ClearSelection();
        }
    }
}
