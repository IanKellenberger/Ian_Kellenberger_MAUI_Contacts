using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Ian_Kellenberger_MAUI_Contacts.Models;
using Contact = Ian_Kellenberger_MAUI_Contacts.Models.Contact;

namespace Ian_Kellenberger_MAUI_Contacts.ViewModels;

public class ContactsViewModel
{
    public ObservableCollection<ContactGroup> ContactGroups { get; }

    public ContactsViewModel()
    {
        var contacts = new List<Contact>
        {
            new Contact { Name = "Andrew Lewis", Photo = "pic3.png", Email = "andrew@example.com", Phone = "111-111-1111", Description = "Friend" },
            new Contact { Name = "Aaron Smith", Photo = "pic3.png", Email = "aaron@example.com", Phone = "222-222-2222", Description = "Coworker" },
            new Contact { Name = "Ava Johnson", Photo = "pic2.png", Email = "ava@example.com", Phone = "333-333-3333", Description = "Neighbor" },

            new Contact { Name = "Ben Carter", Photo = "pic3.png", Email = "ben@example.com", Phone = "444-444-4444", Description = "Brother" },
            new Contact { Name = "Brittany Stone", Photo = "pic2.png", Email = "brittany@example.com", Phone = "555-555-5555", Description = "Employee" },
            new Contact { Name = "Bruce Lee", Photo = "pic3.png", Email = "bruceLee@example.com", Phone = "666-666-6666", Description = "Him" },

            new Contact { Name = "Chris Evans", Photo = "pic3.png", Email = "chris@example.com", Phone = "777-777-7777", Description = "Captain America" },
            new Contact { Name = "Chloe Kim", Photo = "pic2.png", Email = "chloe@example.com", Phone = "888-888-8888", Description = "Snowboarder" },
            new Contact { Name = "Caleb Wright", Photo = "pic3.png", Email = "caleb@example.com", Phone = "999-999-9999", Description = "Musician" },

            new Contact { Name = "Daniel Ross", Photo = "pic3.png", Email = "daniel@example.com", Phone = "111-111-1112", Description = "Cousin" },
            new Contact { Name = "Diana Prince", Photo = "pic.png", Email = "diana@example.com", Phone = "222-222-2223", Description = "Friend" },
            new Contact { Name = "Derek Hall", Photo = "pic3.png", Email = "derek@example.com", Phone = "333-333-3334", Description = "Boss" },

            new Contact { Name = "Emma Davis", Photo = "pic2.png", Email = "emma@example.com", Phone = "444-444-4445", Description = "Girlfriend" },
            new Contact { Name = "Ethan Clark", Photo = "pic3.png", Email = "ethan@example.com", Phone = "555-555-5556", Description = "Hockey Player" },
            new Contact { Name = "Elena Moore", Photo = "pic2.png", Email = "elena@example.com", Phone = "666-666-6667", Description = "Writer." },
        };

        var grouped = contacts
            .GroupBy(c => c.Name[0].ToString())
            .OrderBy(g => g.Key)
            .Select(g => new ContactGroup(g.Key, g.OrderBy(c => c.Name)));

        ContactGroups = new ObservableCollection<ContactGroup>(grouped);
    }
}
