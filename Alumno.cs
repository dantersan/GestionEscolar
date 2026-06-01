namespace GestionEscolar
{
    public class Alumno
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public double Calificacion { get; set; }
        public string Materia { get; set; }

        public Alumno() { }

        public Alumno(int id, string nombre, string apellido, double calificacion, string materia)
        {
            ID = id;
            Nombre = nombre;
            Apellido = apellido;
            Calificacion = calificacion;
            Materia = materia;
        }

        public string NombreCompleto => $"{Nombre} {Apellido}";

        // Convierte a línea de texto para guardar en archivo
        public string ToLinea()
        {
            return $"{ID}|{Nombre}|{Apellido}|{Calificacion:F2}|{Materia}";
        }

        // Crea un objeto Alumno desde una línea de texto
        public static Alumno FromLinea(string linea)
        {
            var partes = linea.Split('|');
            if (partes.Length < 5)
                throw new System.Exception("Formato de línea inválido: " + linea);

            return new Alumno(
                int.Parse(partes[0].Trim()),
                partes[1].Trim(),
                partes[2].Trim(),
                double.Parse(partes[3].Trim()),
                partes[4].Trim()
            );
        }

        public override string ToString() => $"{ID} - {NombreCompleto}";
    }
}
