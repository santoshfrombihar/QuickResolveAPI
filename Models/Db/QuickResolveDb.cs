using Microsoft.EntityFrameworkCore;

namespace QuickResolveAPI.Models.Db
{
    public class QuickResolveDb : DbContext
    {
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Message> Messages { get; set; }
        public QuickResolveDb(DbContextOptions<QuickResolveDb> options) : base(options)
        {

        }
    }
}
