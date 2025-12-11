using System;
using System.Collections.Generic;
using System.Linq;
using UniversitySchedulerApp.Models;

namespace UniversitySchedulerApp.Data
{
    /// <summary>
    /// Provides logic for generating class schedules based on the current
    /// collection of professors, subjects and rooms.  This implementation
    /// iterates through all available subjects and assigns them to the
    /// corresponding professor (based on matching subject name) and to a
    /// classroom and time slot.  It cycles through days of the week and
    /// a set of predefined time intervals.  In a real application you
    /// could replace this logic with a call to an AI service such as
    /// Gemini to optimize the schedule according to constraints.
    /// </summary>
    public class SchedulerService
    {
        private readonly DataService _dataService;

        public SchedulerService(DataService dataService)
        {
            _dataService = dataService;
        }

        /// <summary>
        /// Generates a schedule for all subjects.  Each subject is
        /// associated with the professor that teaches it (matching on
        /// Asignatura), a classroom and a time slot.  The method returns
        /// a new list of Horario objects; it does not persist data in
        /// DataService.
        /// </summary>
        public List<Horario> GenerateSchedule()
        {
            var horarios = new List<Horario>();

            var profesores = _dataService.GetProfesores().ToList();
            var materias = _dataService.GetMaterias().ToList();
            var salones = _dataService.GetSalones().ToList();

            if (profesores.Count == 0 || materias.Count == 0 || salones.Count == 0)
            {
                return horarios;
            }

            string[] dias = new[] { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };
            TimeSpan[] intervalos = new[]
            {
                new TimeSpan(8, 0, 0),
                new TimeSpan(10, 0, 0),
                new TimeSpan(14, 0, 0),
                new TimeSpan(16, 0, 0)
            };

            int slotIndex = 0;
            foreach (var materia in materias)
            {
                // Find the first professor whose Asignatura matches the subject name.
                var profesor = profesores.FirstOrDefault(p => string.Equals(p.Asignatura, materia.Nombre, StringComparison.OrdinalIgnoreCase));
                if (profesor == null)
                {
                    // If no professor teaches this subject, assign the next available professor.
                    profesor = profesores[slotIndex % profesores.Count];
                }

                var salon = salones[slotIndex % salones.Count];
                string dia = dias[slotIndex % dias.Length];
                TimeSpan horaInicio = intervalos[slotIndex % intervalos.Length];
                TimeSpan horaFin = horaInicio.Add(TimeSpan.FromHours(2));

                horarios.Add(new Horario
                {
                    Id = slotIndex + 1,
                    ProfesorId = profesor.Id,
                    MateriaId = materia.Id,
                    SalonId = salon.Id,
                    Dia = dia,
                    HoraInicio = horaInicio,
                    HoraFin = horaFin
                });
                slotIndex++;
            }

            return horarios;
        }
    }
}