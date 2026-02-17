using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Ian_Kellenberger_MAUI_Contacts.Models;

public class ContactGroup : ObservableCollection<Contact>
{
    public string Key { get; }

    public ContactGroup(string key, IEnumerable<Contact> contacts) : base(contacts)
    {
        Key = key;
    }
}
