using Ian_Kellenberger_MAUI_Contacts.ViewModels;
using Ian_Kellenberger_MAUI_Contacts.Models;

namespace Ian_Kellenberger_MAUI_Contacts;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new ContactsViewModel();
    }

    private async void ContactsCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedContact = e.CurrentSelection.FirstOrDefault() as Ian_Kellenberger_MAUI_Contacts.Models.Contact;
        if (selectedContact == null)
            return;

        await Navigation.PushAsync(new ContactDetailsPage(selectedContact));

        ((CollectionView)sender).SelectedItem = null;
    }
}
