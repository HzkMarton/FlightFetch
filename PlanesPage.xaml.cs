using FlightFetch.Models;

namespace FlightFetch;

public partial class PlanesPage : ContentPage
{
	public PlanesPage()
	{
        InitializeComponent();
    }
	public PlanesPage(List<Aircraft> aircrafts, City city)
	{
		InitializeComponent();
		this.AircraftGrid.ItemsSource = aircrafts;
		this.CityLB.Text = city.DisplayName;
		this.HeaderLB.Text = $"{city.CityName} fölötti repülõk";
    }

    private async void AircraftGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is CollectionView view)
        {
            //await Shell.Current.GoToAsync("//PlanePage");
            PlanePage plane = new PlanePage();
            plane.BindingContext = view.SelectedItem;
            await Shell.Current.Navigation.PushAsync(plane, false);
        }
    }
}