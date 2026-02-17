using Ian_Kellenberger_MAUI_Contacts.Models;

namespace Ian_Kellenberger_MAUI_Contacts;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsPage(Ian_Kellenberger_MAUI_Contacts.Models.Contact contact)
    {
        InitializeComponent();
        BindingContext = contact;
    }

    private async void BackButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
