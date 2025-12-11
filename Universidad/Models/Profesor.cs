namespace UniversitySchedulerApp.Models
{
    /// <summary>
    /// Represents a professor in the university system.  Each professor
    /// possesses a unique document number as well as first and last names.
    /// They may be assigned to teach one or more subjects (materias).
    /// </summary>
    public class Profesor
    {
        public int Id { get; set; }
        public string Documento { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Asignatura { get; set; } = string.Empty;
    }
}