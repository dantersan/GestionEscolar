using System;
using System.Collections.Generic;
using System.IO;

namespace GestionEscolar
{
    public static class GestorArchivos
    {
        private static readonly string RutaAlumnos = "Alumnos.txt";
        private static readonly string RutaMaterias = "Materias.txt";

        // ──────────────── MATERIAS ────────────────

        public static List<Materia> LeerMaterias()
        {
            var lista = new List<Materia>();
            if (!File.Exists(RutaMaterias)) return lista;

            foreach (var linea in File.ReadAllLines(RutaMaterias))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;
                try { lista.Add(Materia.FromLinea(linea)); }
                catch { /* ignorar líneas corruptas */ }
            }
            return lista;
        }

        public static void GuardarMaterias(List<Materia> materias)
        {
            var lineas = new List<string>();
            foreach (var m in materias)
                lineas.Add(m.ToLinea());
            File.WriteAllLines(RutaMaterias, lineas);
        }

        public static bool ExisteMateria(string nombre)
        {
            var lista = LeerMaterias();
            return lista.Exists(m => m.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }

        // ──────────────── ALUMNOS ────────────────

        public static List<Alumno> LeerAlumnos()
        {
            var lista = new List<Alumno>();
            if (!File.Exists(RutaAlumnos)) return lista;

            foreach (var linea in File.ReadAllLines(RutaAlumnos))
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;
                try { lista.Add(Alumno.FromLinea(linea)); }
                catch { /* ignorar líneas corruptas */ }
            }
            return lista;
        }

        public static void GuardarAlumnos(List<Alumno> alumnos)
        {
            var lineas = new List<string>();
            foreach (var a in alumnos)
                lineas.Add(a.ToLinea());
            File.WriteAllLines(RutaAlumnos, lineas);
        }

        public static int SiguienteIDAlumno()
        {
            var lista = LeerAlumnos();
            int max = 0;
            foreach (var a in lista)
                if (a.ID > max) max = a.ID;
            return max + 1;
        }

        // ──────────────── UTILIDADES ────────────────

        public static List<Alumno> BuscarAlumnos(string criterio)
        {
            var todos = LeerAlumnos();
            criterio = criterio.ToLower();
            return todos.FindAll(a =>
                a.Nombre.ToLower().Contains(criterio) ||
                a.Apellido.ToLower().Contains(criterio) ||
                a.Materia.ToLower().Contains(criterio) ||
                a.ID.ToString().Contains(criterio));
        }

        public static List<Alumno> AlumnosPorMateria(string materia)
        {
            var todos = LeerAlumnos();
            return todos.FindAll(a => a.Materia.Equals(materia, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Actualiza el campo Materia en todos los alumnos que tenían el nombre anterior
        /// </summary>
        public static void ActualizarMateriaEnAlumnos(string nombreAnterior, string nombreNuevo)
        {
            var alumnos = LeerAlumnos();
            foreach (var a in alumnos)
                if (a.Materia.Equals(nombreAnterior, StringComparison.OrdinalIgnoreCase))
                    a.Materia = nombreNuevo;
            GuardarAlumnos(alumnos);
        }
    }
}
