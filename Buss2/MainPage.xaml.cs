using Buss2.Components;
using CommunityToolkit.Maui.Extensions;

namespace Buss2;

public partial class MainPage : ContentPage
{
    int count = 0;
    string info = "";

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        count++;

        if (count == 1)
            CounterBtn.Text = $"Clicked {count} time";
        else
            CounterBtn.Text = $"Clicked {count} times";

        SemanticScreenReader.Announce(CounterBtn.Text);
    }
    
    async void OnPopupButtonClicked(object? sender, EventArgs e)
    {
        var popup = new PassangerPopup();
        var result = await Navigation.ShowPopupAsync<Passanger>(popup);
        Passanger temp = result.Result;
        info += temp._gender + " " + temp._age + "\n";
        InfoText.Text = info;
    }

    async void SeatBtn_Clicked(object? sender, EventArgs e)
    {
        switch (sender)
        {
            case Button btn when btn == SeatOneBtn && SeatOneOccu.Text!="Empty":
                await DisplayAlert("Seat Cleared","Passanger left the buss", "OK");
                SeatOneOccu.Text = "Empty";
                break;
            case Button btn when btn == SeatOneBtn && SeatOneOccu.Text=="Empty": 
                var popup = new PassangerPopup();
                var result = await Navigation.ShowPopupAsync<Passanger>(popup);
                Passanger temp = result.Result;
                SeatOneOccu.Text = temp._gender + "|" + temp._age;
                break;
            default:
                Console.WriteLine("Unknown button clicked");
                break;
        }
    }
}