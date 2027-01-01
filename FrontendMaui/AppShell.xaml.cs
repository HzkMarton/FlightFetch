namespace FlightFetch
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(PlanesPage), typeof(PlanesPage));
            Routing.RegisterRoute(nameof(PlanePage), typeof(PlanePage));
        }
    }
}
