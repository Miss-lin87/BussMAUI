using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Buss2.Components;
using CommunityToolkit.Maui.Views;

namespace Buss2;

public partial class PassangerPopup : Popup<Passanger>
{
    public PassangerPopup()
    {
        InitializeComponent();
    }

    async void SumbitClicked(object? sender, EventArgs e)
    {
        var temppass = new Passanger(GenderEntry.Text, Int32.Parse(AgeEntry.Text));
        await CloseAsync(temppass);
    }
}