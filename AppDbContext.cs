using Microsoft.EntityFrameworkCore;

namespace web_telegram_bot
{
    public class ChatInfo
    {
        public long chatId { get; set; }
        public string userName { get; set; }
        public long userId { get; set; }
    }

    public class AppDbContext : DbContext
    {
        public DbSet<ChatInfo> chats { get; set; } = null!;
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
            Database.EnsureCreated();   // создаем базу данных при первом обращении
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChatInfo>().HasKey(c => c.chatId);
        }
    }
}
