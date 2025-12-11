using System.Collections.Generic;
using System.Linq;
using UniversitySchedulerApp.Models;

namespace UniversitySchedulerApp.Data
{
    /// <summary>
    /// An in‑memory data service used to store and retrieve university
    /// entities.  In a production application you would replace this
    /// implementation with calls to a database or remote API such as
    /// Supabase.  For demonstration purposes this service persists data
    /// only for the duration of the application's lifetime.
    /// </summary>
    public class DataService
    {
        private readonly List<Profesor> _profesores = new();
        private readonly List<Estudiante> _estudiantes = new();
        private readonly List<Materia> _materias = new();
        private readonly List<Salon> _salones = new();

        // Counters used to assign unique identifiers to new records.
        private int _profesorCounter = 1;
        private int _estudianteCounter = 1;
        private int _materiaCounter = 1;
        private int _salonCounter = 1;

        public DataService()
        {
            // Seed the service with a few example records.  These can be
            // removed or replaced with your own data when deploying the
            // application.
            AddProfesor(new Profesor { Documento = "12345678", Nombre = "Juan", Apellido = "Pérez", Asignatura = "Matemáticas" });
            AddProfesor(new Profesor { Documento = "87654321", Nombre = "María", Apellido = "Gómez", Asignatura = "Lengua y Literatura" });
            AddProfesor(new Profesor { Documento = "11223344", Nombre = "Carlos", Apellido = "Santos", Asignatura = "Historia" });

            AddMateria(new Materia { Nombre = "Matemáticas", Creditos = 4 });
            AddMateria(new Materia { Nombre = "Lengua y Literatura", Creditos = 3 });
            AddMateria(new Materia { Nombre = "Historia", Creditos = 2 });

            AddSalon(new Salon { Nombre = "Salón 1", Capacidad = 30 });
            AddSalon(new Salon { Nombre = "Salón 2", Capacidad = 25 });
            AddSalon(new Salon { Nombre = "Salón 3", Capacidad = 20 });

            AddEstudiante(new Estudiante { Nombre = "Ana", Apellido = "Martínez", Carrera = "Sistemas" });
            AddEstudiante(new Estudiante { Nombre = "Luis", Apellido = "Fernández", Carrera = "Matemáticas" });
            AddEstudiante(new Estudiante { Nombre = "Sofía", Apellido = "García", Carrera = "Literatura" });
        }

        #region Profesores
        public IEnumerable<Profesor> GetProfesores() => _profesores;

        public Profesor? GetProfesor(int id) => _profesores.FirstOrDefault(p => p.Id == id);

        public void AddProfesor(Profesor profesor)
        {
            profesor.Id = _profesorCounter++;
            _profesores.Add(profesor);
        }

        #endregion

        #region Estudiantes
        public IEnumerable<Estudiante> GetEstudiantes() => _estudiantes;

        public void AddEstudiante(Estudiante estudiante)
        {
            estudiante.Id = _estudianteCounter++;
            _estudiantes.Add(estudiante);
        }
        #endregion

        #region Materias
        public IEnumerable<Materia> GetMaterias() => _materias;

        public void AddMateria(Materia materia)
        {
            materia.Id = _materiaCounter++;
            _materias.Add(materia);
        }
        #endregion

        #region Salones
        public IEnumerable<Salon> GetSalones() => _salones;

        public void AddSalon(Salon salon)
        {
            salon.Id = _salonCounter++;
            _salones.Add(salon);
        }
        #endregion
    }
}