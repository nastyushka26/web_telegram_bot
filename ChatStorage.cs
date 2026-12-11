using System.Collections.Concurrent;

namespace web_telegram_bot
{
    public class ChatStorage
    {
        private ConcurrentDictionary<long, byte> chatIds = new ConcurrentDictionary<long, byte>();

        public ChatStorage() { }
        public void AddChatId(long chatId) {
            chatIds.TryAdd(chatId, 0);
        }

        public IEnumerable<long> GetAllChats()
        {
            return chatIds.Keys;
        }
    }
}
