namespace UniversitySchedulerApp.Models
{
    /// <summary>
    /// Represents a classroom or lecture hall.  Salons have a name/identifier
    /// and an associated capacity indicating how many students can attend.
    /// </summary>
    public class Salon
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Capacidad { get; set; }
    }
}