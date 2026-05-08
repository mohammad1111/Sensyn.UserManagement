using MongoDB.Driver;
using Sensy.UserManagement.Models;
using Sensy.UserManagement.Options;

namespace Sensy.UserManagement.Repositories
{
 
    public class UserRepository
    {
        private readonly IMongoCollection<AppUser> _users;

        public UserRepository(IConfiguration configuration)
        {
            var mongoOptions = configuration.GetSection("Mongo").Get<MongoOptions>()
                               ?? throw new InvalidOperationException("Mongo options missing.");

            var client = new MongoClient(mongoOptions.ConnectionString);
            var db = client.GetDatabase(mongoOptions.Database);
            _users = db.GetCollection<AppUser>(mongoOptions.UsersCollection);
        }

        public async Task<AppUser?> GetByUsernameAsync(string username)
        {
            return await _users.Find(x => x.Username == username).FirstOrDefaultAsync();
        }

        public async Task<AppUser?> GetByIdAsync(string id)
        {
            return await _users.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(AppUser user)
        {
            await _users.InsertOneAsync(user);
        }

        public async Task<List<AppUser>> GetAllAsync()
        {
            return await _users.Find(_ => true).ToListAsync();
        }

        public async Task UpdateAsync(AppUser user)
        {
            await _users.ReplaceOneAsync(x => x.Id == user.Id, user);
        }
    }
}