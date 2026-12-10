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
}