using System;

namespace UniversitySchedulerApp.Models
{
    /// <summary>
    /// Represents a scheduled class session.  A schedule associates a
    /// professor, subject, classroom and time slot on a particular day.
    /// </summary>
    public class Horario
    {
        public int Id { get; set; }
        public int ProfesorId { get; set; }
        public int MateriaId { get; set; }
        public int SalonId { get; set; }
        public string Dia { get; set; } = string.Empty;
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
    }
}