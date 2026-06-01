# Sistema de Gestión Escolar
### Archivos: Alumnos.txt y Materias.txt

---

## Cómo abrir en Visual Studio

1. Abre **Visual Studio 2022** (o posterior).
2. Selecciona **"Abrir una carpeta"** y elige la carpeta `GestionEscolar`.
3. O bien haz doble clic en `GestionEscolar.csproj` para abrirlo directamente.
4. Presiona **F5** para compilar y ejecutar.

> **Requisito:** .NET 8 SDK instalado (viene con Visual Studio 2022).

---

## Estructura del proyecto

```
GestionEscolar/
├── Program.cs           — Punto de entrada
├── GestionEscolar.csproj
│
├── Alumno.cs            — Modelo de alumno
├── Materia.cs           — Modelo de materia
├── GestorArchivos.cs    — Lectura/escritura de archivos .txt
│
├── FormPrincipal.cs     — Pantalla de inicio / menú principal
├── FormMaterias.cs      — CRUD de materias
├── FormAlumnos.cs       — CRUD de alumnos
└── FormReporte.cs       — Reporte y exportación
```

---

## Formato de los archivos .txt

Los archivos se crean automáticamente junto al ejecutable.

### Materias.txt
```
Matemáticas|8|Activado
Programación|6|Activado
Inglés|4|Desactivado
```
Columnas: `Nombre | Créditos | Estatus`

### Alumnos.txt
```
1|Ana|García|9.50|Matemáticas
2|Luis|Martínez|7.80|Programación
```
Columnas: `ID | Nombre | Apellido | Calificación | Materia`

---

## Funcionalidades

### 📚 Gestión de Materias
- Agregar, editar y eliminar materias.
- Cambiar estatus (Activado / Desactivado).
- Al editar el nombre de una materia, los alumnos se actualizan automáticamente.
- No permite eliminar una materia si tiene alumnos inscritos.

### 🎓 Gestión de Alumnos
- Registrar alumnos con ID automático.
- Editar y eliminar registros.
- Buscar por nombre, apellido, ID o materia.
- Solo muestra materias **activas** en el combo.
- Colores: verde = calificación ≥ 9 | rojo = calificación < 6.

### 📊 Reporte General
- Tabla de materias con: inscritos, promedio, mínima y máxima.
- Exportar reporte completo a archivo `.txt`.

---

## Datos de demostración
Al ejecutar por primera vez, el programa crea datos de ejemplo automáticamente.
