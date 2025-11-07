using SQLite;
using System;

namespace oxandoGeraetePool.Models
{
    public class HistoryEntry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public DateTime Timestamp { get; set; }
        public string Aktion { get; set; }
        public string Beschreibung { get; set; }
    }
}
