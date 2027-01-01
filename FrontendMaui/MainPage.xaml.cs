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
            LoadingSpinner.IsVisible = true;
            LoadingSpinner.IsRunning = true;
            SearchBtn.IsEnabled = false;
            SearchBtn.Text = " ";
            await CityTxt.HideSoftInputAsync(CancellationToken.None);
            var citydata = await getData.GetFromJsonAsync<List<City>>($"https://nominatim.openstreetmap.org/search?q={CityTxt.Text}&format=json&limit=1");
            if (citydata.Count == 0 || citydata[0] == null)
            {
                LoadingSpinner.IsVisible = false;
                LoadingSpinner.IsRunning = false;
                SearchBtn.IsEnabled = true;
                SearchBtn.Text = "Keresés";
                return;
            }
            City chosen = citydata[0];
            var flightdata = await getData.GetFromJsonAsync<FlightApi>($"https://opendata.adsb.fi/api/v3/lat/{chosen.Latitude}/lon/{chosen.Longitude}/dist/25");
            LoadingSpinner.IsVisible = false;
            LoadingSpinner.IsRunning = false;
            SearchBtn.IsEnabled = true;
            SearchBtn.Text = "Keresés";
            await Shell.Current.Navigation.PushAsync(new PlanesPage(flightdata.ac, chosen), false);
        }

        private void CityTxt_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchBtn.IsEnabled = CityTxt.Text.Length >= 2;
        }
    }
}
