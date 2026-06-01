namespace GestionEscolar
{
    public class Materia
    {
        public string Nombre { get; set; }
        public int Creditos { get; set; }
        public bool Activa { get; set; }

        public Materia() { }

        public Materia(string nombre, int creditos, bool activa)
        {
            Nombre = nombre;
            Creditos = creditos;
            Activa = activa;
        }

        public string Estatus => Activa ? "Activado" : "Desactivado";

        // Convierte a línea de texto para guardar en archivo
        public string ToLinea()
        {
            return $"{Nombre}|{Creditos}|{Estatus}";
        }

        // Crea un objeto Materia desde una línea de texto
        public static Materia FromLinea(string linea)
        {
            var partes = linea.Split('|');
            if (partes.Length < 3)
                throw new System.Exception("Formato de línea inválido: " + linea);

            return new Materia(
                partes[0].Trim(),
                int.Parse(partes[1].Trim()),
                partes[2].Trim().Equals("Activado", System.StringComparison.OrdinalIgnoreCase)
            );
        }

        public override string ToString() => Nombre;
    }
}
