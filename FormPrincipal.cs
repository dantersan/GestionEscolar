using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionEscolar
{
    public class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
            SeedDatosDemo();
        }

        private void InitializeComponent()
        {
            this.Text = "Sistema de Gestión Escolar";
            this.Size = new Size(520, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10f);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // ── Encabezado ──
            var panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(25, 70, 150)
            };

            var lblTitulo = new Label
            {
                Text = "🏫  Sistema de Gestión Escolar",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 14)
            };
            var lblSub = new Label
            {
                Text = "Administración de Alumnos y Materias",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(180, 210, 255),
                AutoSize = true,
                Location = new Point(22, 48)
            };
            panelHeader.Controls.Add(lblTitulo);
            panelHeader.Controls.Add(lblSub);

            // ── Botones de navegación ──
            var btnMaterias = CrearBotonNav(
                "📚  Gestión de Materias",
                "Agregar, editar y eliminar materias del catálogo",
                Color.FromArgb(30, 90, 180),
                new Point(60, 110));

            var btnAlumnos = CrearBotonNav(
                "🎓  Gestión de Alumnos",
                "Registrar, modificar y buscar alumnos",
                Color.FromArgb(20, 130, 76),
                new Point(60, 200));

            var btnReporte = CrearBotonNav(
                "📊  Reporte General",
                "Ver estadísticas y exportar informe",
                Color.FromArgb(140, 80, 20),
                new Point(60, 290));

            btnMaterias.Click += (s, e) =>
            {
                var f = new FormMaterias();
                f.ShowDialog();
            };

            btnAlumnos.Click += (s, e) =>
            {
                var f = new FormAlumnos();
                f.ShowDialog();
            };

            btnReporte.Click += (s, e) =>
            {
                var f = new FormReporte();
                f.ShowDialog();
            };

            // ── Pie de página ──
            var lblPie = new Label
            {
                Text = $"Archivos: Alumnos.txt  |  Materias.txt  —  {DateTime.Now:dd/MM/yyyy}",
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(60, 360)
            };

            this.Controls.Add(panelHeader);
            this.Controls.Add(btnMaterias);
            this.Controls.Add(btnAlumnos);
            this.Controls.Add(btnReporte);
            this.Controls.Add(lblPie);
        }

        private Button CrearBotonNav(string titulo, string descripcion, Color color, Point ubicacion)
        {
            var btn = new Button
            {
                Text = $"{titulo}\n{descripcion}",
                Location = ubicacion,
                Size = new Size(390, 70),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;

            // Hover effect
            Color hoverColor = ControlPaint.Light(color, 0.2f);
            btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
            btn.MouseLeave += (s, e) => btn.BackColor = color;

            return btn;
        }

        // ── Datos de demostración (solo si los archivos no existen) ──
        private void SeedDatosDemo()
        {
            if (!System.IO.File.Exists("Materias.txt"))
            {
                var materias = new System.Collections.Generic.List<Materia>
                {
                    new Materia("Matemáticas",         8, true),
                    new Materia("Programación",         6, true),
                    new Materia("Física",               8, true),
                    new Materia("Historia Universal",   4, true),
                    new Materia("Inglés",               4, false),
                };
                GestorArchivos.GuardarMaterias(materias);
            }

            if (!System.IO.File.Exists("Alumnos.txt"))
            {
                var alumnos = new System.Collections.Generic.List<Alumno>
                {
                    new Alumno(1, "Ana",    "García",   9.5, "Matemáticas"),
                    new Alumno(2, "Luis",   "Martínez", 7.8, "Programación"),
                    new Alumno(3, "Sofía",  "Rodríguez",8.3, "Física"),
                    new Alumno(4, "Carlos", "López",    5.4, "Historia Universal"),
                    new Alumno(5, "Valeria","Hernández",10.0,"Matemáticas"),
                    new Alumno(6, "Miguel", "Torres",   6.0, "Programación"),
                };
                GestorArchivos.GuardarAlumnos(alumnos);
            }
        }
    }
}
