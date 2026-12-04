using FlightFetch.Models;

namespace FlightFetch;

public partial class PlanesPage : ContentPage
{
	public PlanesPage()
	{
        InitializeComponent();
    }
	public PlanesPage(List<Aircraft> aircrafts)
	{
		InitializeComponent();
		this.AircraftGrid.ItemsSource = aircrafts;
	}
}