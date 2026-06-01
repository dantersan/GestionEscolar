using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionEscolar
{
    public class FormReporte : Form
    {
        private DataGridView dgvReporte;
        private Label lblTitulo, lblResumen;
        private Button btnRefrescar, btnExportar;

        public FormReporte()
        {
            InitializeComponent();
            GenerarReporte();
        }

        private void InitializeComponent()
        {
            this.Text = "Reporte General";
            this.Size = new Size(820, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            lblTitulo = new Label
            {
                Text = "📊  Reporte: Alumnos por Materia",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 160),
                AutoSize = true,
                Location = new Point(16, 14)
            };

            lblResumen = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(60, 60, 60),
                AutoSize = true,
                Location = new Point(16, 48)
            };

            btnRefrescar = new Button
            {
                Text = "🔄 Actualizar",
                Location = new Point(16, 480),
                Size = new Size(130, 34),
                BackColor = Color.FromArgb(40, 100, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnRefrescar.Click += (s, e) => GenerarReporte();

            btnExportar = new Button
            {
                Text = "💾 Exportar TXT",
                Location = new Point(160, 480),
                Size = new Size(140, 34),
                BackColor = Color.FromArgb(30, 130, 76),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnExportar.Click += BtnExportar_Click;

            dgvReporte = new DataGridView
            {
                Location = new Point(16, 80),
                Size = new Size(780, 388),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None
            };
            dgvReporte.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 80, 160);
            dgvReporte.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReporte.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvReporte.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 220, 255);
            dgvReporte.DefaultCellStyle.SelectionForeColor = Color.Black;

            this.Controls.AddRange(new Control[] { lblTitulo, lblResumen, dgvReporte, btnRefrescar, btnExportar });
        }

        private void GenerarReporte()
        {
            var materias = GestorArchivos.LeerMaterias();
            var alumnos  = GestorArchivos.LeerAlumnos();

            dgvReporte.DataSource = null;
            dgvReporte.Columns.Clear();

            // Construir tabla de resumen
            var tabla = new System.Data.DataTable();
            tabla.Columns.Add("Materia",   typeof(string));
            tabla.Columns.Add("Créditos",  typeof(int));
            tabla.Columns.Add("Estatus",   typeof(string));
            tabla.Columns.Add("Inscritos", typeof(int));
            tabla.Columns.Add("Prom. Calificación", typeof(string));
            tabla.Columns.Add("Cal. Mínima",  typeof(string));
            tabla.Columns.Add("Cal. Máxima",  typeof(string));

            int totalAlumnos = 0;

            foreach (var m in materias)
            {
                var grupo = GestorArchivos.AlumnosPorMateria(m.Nombre);
                int inscritos = grupo.Count;
                totalAlumnos += inscritos;

                string prom = "-", min = "-", max = "-";
                if (inscritos > 0)
                {
                    double suma = 0, calMin = 10, calMax = 0;
                    foreach (var a in grupo)
                    {
                        suma += a.Calificacion;
                        if (a.Calificacion < calMin) calMin = a.Calificacion;
                        if (a.Calificacion > calMax) calMax = a.Calificacion;
                    }
                    prom = (suma / inscritos).ToString("F2");
                    min  = calMin.ToString("F2");
                    max  = calMax.ToString("F2");
                }

                tabla.Rows.Add(m.Nombre, m.Creditos, m.Estatus, inscritos, prom, min, max);
            }

            dgvReporte.DataSource = tabla;

            // Color de fila según estatus
            foreach (DataGridViewRow row in dgvReporte.Rows)
            {
                var estatus = row.Cells["Estatus"].Value?.ToString();
                row.DefaultCellStyle.ForeColor = estatus == "Activado"
                    ? Color.FromArgb(20, 120, 60)
                    : Color.FromArgb(160, 50, 50);
            }

            lblResumen.Text = $"Total de materias: {materias.Count}   |   Total de alumnos: {totalAlumnos}";
        }

        private void BtnExportar_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog { Filter = "Archivo de texto|*.txt", FileName = "Reporte_Escolar.txt" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;

                var sb = new System.Text.StringBuilder();
                sb.AppendLine("=== REPORTE ESCOLAR ===");
                sb.AppendLine($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}");
                sb.AppendLine(new string('-', 70));
                sb.AppendLine($"{"Materia",-22} {"Créditos",8} {"Estatus",12} {"Inscritos",10} {"Promedio",10}");
                sb.AppendLine(new string('-', 70));

                var materias = GestorArchivos.LeerMaterias();
                foreach (var m in materias)
                {
                    var grupo = GestorArchivos.AlumnosPorMateria(m.Nombre);
                    double prom = 0;
                    if (grupo.Count > 0)
                    {
                        double suma = 0;
                        foreach (var a in grupo) suma += a.Calificacion;
                        prom = suma / grupo.Count;
                    }
                    sb.AppendLine($"{m.Nombre,-22} {m.Creditos,8} {m.Estatus,12} {grupo.Count,10} {(grupo.Count > 0 ? prom.ToString("F2") : "-"),10}");
                }

                sb.AppendLine(new string('-', 70));
                sb.AppendLine();
                sb.AppendLine("=== DETALLE POR ALUMNO ===");
                sb.AppendLine($"{"ID",5} {"Nombre",-20} {"Apellido",-20} {"Calificación",13} {"Materia",-22}");
                sb.AppendLine(new string('-', 85));

                foreach (var a in GestorArchivos.LeerAlumnos())
                    sb.AppendLine($"{a.ID,5} {a.Nombre,-20} {a.Apellido,-20} {a.Calificacion,13:F2} {a.Materia,-22}");

                System.IO.File.WriteAllText(dlg.FileName, sb.ToString(), System.Text.Encoding.UTF8);
                MessageBox.Show("Reporte exportado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
