namespace TammMobile.Events
{
    public class TMContentEventPayload
    {
        public string TargetContent { get; set; }

        public bool RefreshRequested { get; set; }

        public bool NavigationRequested { get; set; }
    }
}
