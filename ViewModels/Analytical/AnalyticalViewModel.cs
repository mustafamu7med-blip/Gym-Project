namespace Gym_Project.ViewModels.Analytical
{
    public class AnalyticalViewModel
    {
        public int TotalMember { get; set; }
        public int TotalTrainer { get; set; }
        public int Activemembers { get; set; }
        public int UpcomingSessions { get; set; }
        public int OngoingSessions { get; set; }
        public int CompletedSessions { get; set; }
        public int ActivePlans { get; set; }
        public int TotalSessions => UpcomingSessions + OngoingSessions + CompletedSessions;
        public int ActiveMembershipPercentage
            =>TotalMember == 0 ? 0 : (int) Math.Round((Activemembers * 100.0) /TotalMember);
    }
}
