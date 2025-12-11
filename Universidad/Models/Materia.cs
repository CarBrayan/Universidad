namespace UniversitySchedulerApp.Models
{
    /// <summary>
    /// Represents an academic subject.  Each subject has a name and
    /// optionally a number of credit hours.
    /// </summary>
    public class Materia
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Creditos { get; set; }
    }
}