using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Practica09_GenesisMatos.Helpers;
using Practica09_GenesisMatos.Models;
using Practica09_GenesisMatos.Services;

namespace Practica09_GenesisMatos.ViewModels
{
    public class ContactsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private readonly DatabaseService databaseService;
        // Colección de contactos
        public ObservableCollection<Contact> Contacts { get; set; }
        // Contacto actual (para agregar/editar)
        private string name;
        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged();
            }
        }
        private string phone;
        public string Phone
        {
            get => phone;
            set
            {
                phone = value;
                OnPropertyChanged();
            }
        }

        private string email;
        public string Email
        {
            get => email;
            set
            {
                email = value;
                OnPropertyChanged();
            }
        }

        private string address;
        public string Address
        {
            get => address;
            set
            {
                address = value;
                OnPropertyChanged();
            }
        }
        // Contacto seleccionado
        private Contact selectedContact;
        public Contact SelectedContact
        {
            get => selectedContact;
            set
            {
                selectedContact = value;
                OnPropertyChanged();
                if (value != null)
                {
                    LoadContactForEdit(value);
                }
            }
        }
        // Commands
        public ICommand SaveCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand ClearCommand { get; set; }
        private int editingContactId = 0;
        public ContactsViewModel()
        {
        databaseService = new DatabaseService();
            Contacts = new ObservableCollection<Contact>();
        SaveCommand = new RelayCommand(async () => await SaveContact());
        DeleteCommand = new RelayCommand(async () => await DeleteContact());
        ClearCommand = new RelayCommand(ClearForm);
        _ = LoadContacts();
        }

        // Metodos
        private async Task LoadContacts()
        {
            var contacts = await databaseService.GetContactsAsync();
            Contacts.Clear();
            foreach (var contact in contacts)
            {
                Contacts.Add(contact);
            }
        }
        private async Task SaveContact()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone))
            {
                await Application.Current.MainPage.DisplayAlert(
                "Error",
                "Nombre y teléfono son obligatorios",
                "OK");
                return;
            }
            var contact = new Contact
            {
                Id = editingContactId,
                Name = Name,
                Phone = Phone,
                Email = Email,
                Address = Address
            };
            await databaseService.SaveContactAsync(contact);
            await LoadContacts();
            ClearForm();
            await Application.Current.MainPage.DisplayAlert(
            "Éxito",
            editingContactId == 0 ? "Contacto agregado" : "Contacto actualizado",
            "OK");
        }

        private async Task DeleteContact()
        {
            if (SelectedContact == null)
            {
                await Application.Current.MainPage.DisplayAlert(
                "Error",
                "Selecciona un contacto para eliminar",
                "OK");
                return;
            }

            bool confirm = await Application.Current.MainPage.DisplayAlert(
            "Confirmar",
            $"¿Eliminar a {SelectedContact.Name}?",
            "Sí", "No");
            if (confirm)
            {
                await databaseService.DeleteContactAsync(SelectedContact);
                await LoadContacts();
                ClearForm();
            }
        }
        private void LoadContactForEdit(Contact contact)
        {
            editingContactId = contact.Id;
            Name = contact.Name;
            Phone = contact.Phone;
            Email = contact.Email;
            Address = contact.Address;
        }
        private void ClearForm()
        {
            editingContactId = 0;
            Name = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
            Address = string.Empty;
            SelectedContact = null;
        }
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}