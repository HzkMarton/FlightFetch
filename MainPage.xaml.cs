using FlightFetch.Models;
using System.Net.Http.Json;

namespace FlightFetch
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnSearchClicked(object? sender, EventArgs e)
        {
            HttpClient getData = new HttpClient();
            getData.DefaultRequestHeaders.Add("User-Agent", "FlightFetch");
            if (CityTxt.Text == "") return;
            var citydata = await getData.GetFromJsonAsync<List<City>>($"https://nominatim.openstreetmap.org/search?q={CityTxt.Text}&format=json&limit=1");
            if (citydata.Count == 0 || citydata[0] == null) return;
            City chosen = citydata[0];
            var flightdata = await getData.GetFromJsonAsync<FlightApi>($"https://opendata.adsb.fi/api/v3/lat/{chosen.Latitude}/lon/{chosen.Longitude}/dist/50");
            await Shell.Current.GoToAsync("//PlanesPage");
            await Shell.Current.Navigation.PushAsync(new PlanesPage(flightdata.ac), false);
        }

        private void CityTxt_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchBtn.IsEnabled = CityTxt.Text.Length >= 2;
        }
    }
}
