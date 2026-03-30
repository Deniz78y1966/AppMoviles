using SQLite;
using Practica09_GenesisMatos.Models;

namespace Practica09_GenesisMatos.Services
{
    public class DatabaseService {
    private readonly SQLiteAsyncConnection database;
    public DatabaseService()
        {
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "contacts.db3");
            database = new SQLiteAsyncConnection(dbPath);
            database.CreateTableAsync<Contact>().Wait();
        }
        // CREATE
        public async Task<int> SaveContactAsync(Contact contact)
        {
            if (contact.Id != 0)
            {
                // Update
                return await database.UpdateAsync(contact);
            }
            else
            {
                // Insert
                return await database.InsertAsync(contact);
            }
        }

        // READ
        public async Task<List<Contact>> GetContactsAsync()
        {
            return await database.Table<Contact>().ToListAsync();
        }

        public async Task<Contact> GetContactByIdAsync(int id)
        {
            return await database.Table<Contact>()
            .Where(c => c.Id == id)
            .FirstOrDefaultAsync();
        }

        // DELETE
        public async Task<int> DeleteContactAsync(Contact contact)
        {
            return await database.DeleteAsync(contact);
        }
        // SEARCH
        public async Task<List<Contact>> SearchContactsAsync(string searchText)
        {
            return await database.Table<Contact>()
            .Where(c => c.Name.Contains(searchText) ||
            c.Phone.Contains(searchText) ||
            c.Email.Contains(searchText))
            .ToListAsync();
        }
    }
}