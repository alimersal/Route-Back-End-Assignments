namespace GymG01.Entities
{
    public class Plan : BaseEntity
    {
        internal DateTime UpdateAt;

        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; } 
        public bool IsActive { get; set; }

        public ICollection<Membership> plansubscriptions { get; set; } = default!;
            
    }
}
