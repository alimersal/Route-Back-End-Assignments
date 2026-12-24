namespace GymG01.ViewModels.Member
{
    public class MemberDetalisViewModel
    {
        internal object MembershipStatus;
        internal object PlanName;
        internal object? MembershipStartDate;
        internal object? MembershipEndDate;

        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public DateOnly JoinDate { get; set; }
        public string? Photo { get; set; }
        public string Address { get; set; }
    }
}
