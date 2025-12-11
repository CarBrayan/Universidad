namespace UniversitySchedulerApp.Models
{
    /// <summary>
    /// Represents a student in the system.  Students are identified by
    /// an automatically assigned Id and have names and a field of study
    /// (carrera).
    /// </summary>
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Carrera { get; set; } = string.Empty;
    }
}