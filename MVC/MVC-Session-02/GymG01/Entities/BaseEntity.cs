namespace GymG01.Entities
{
    public class BaseEntity 
    {
        public int Id { get; set; }
        public DateOnly CreatedAt { get; set; }
        public DateOnly UpdatedAt { get; set; }
    }
}
