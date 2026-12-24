namespace GymG01.Entities
{
    public class Member : GymUser
    {
        public String? Photo { get; set; } // photo of the member 
        public DateOnly JoinDate { get; set; } // member join date (date only, no time)

        public ICollection<Membership> PlanSubscription { get; set; } = default!; 
    
    }   

}
