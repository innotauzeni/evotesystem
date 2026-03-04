using EVote.Core.Entities;

namespace EVote.Web.Models
{
    public class OnboardingViewModel
    {
        public Company Company { get; set; } = null!;
        public int CurrentStep { get; set; }
        public int TotalSteps { get; set; }
    }
}