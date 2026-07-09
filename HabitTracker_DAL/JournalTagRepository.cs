using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class JournalTagRepository : BaseRepository
    {
        // ── Add a tag to an entry ──
        public bool Add(int journalEntryId, int tagId)
        {
            int rows = ExecuteStoredProcedure("sp_JournalTags_Create",
                new SqlParameter("@JournalEntryID", journalEntryId),
                new SqlParameter("@TagID", tagId));
            return rows > 0;
        }

        // ── Remove a tag from an entry ──
        public bool Remove(int journalEntryId, int tagId)
        {
            int rows = ExecuteStoredProcedure("sp_JournalTags_Delete",
                new SqlParameter("@JournalEntryID", journalEntryId),
                new SqlParameter("@TagID", tagId));
            return rows > 0;
        }

        // ── Get all tags for a specific journal entry ──
        public List<Tag> GetTagsForEntry(int journalEntryId)
        {
            return ExecuteStoredProcedure("sp_JournalTags_GetByJournalEntryID",
                MapTag,
                new SqlParameter("@JournalEntryID", journalEntryId));
        }

        // ── Get all journal entries that have a specific tag ──
        public List<JournalEntry> GetEntriesForTag(int tagId)
        {
            return ExecuteStoredProcedure("sp_JournalTags_GetByTagID",
                MapJournalEntry,
                new SqlParameter("@TagID", tagId));
        }

        // ── Check if a link exists ──
        public bool Exists(int journalEntryId, int tagId)
        {
            var result = ExecuteStoredProcedure<dynamic>("sp_JournalTags_IsLinkExist",
                r => new { IsExist = Convert.ToBoolean(r["IsExist"]) },
                new SqlParameter("@JournalEntryID", journalEntryId),
                new SqlParameter("@TagID", tagId));
            return result.Count > 0 && result[0].IsExist;
        }

        // ── Private mappers (reused from other repos) ──
        private static Tag MapTag(SqlDataReader reader) => new Tag
        {
            TagID     = Convert.ToInt32(reader["TagID"]),
            Name      = reader["Name"].ToString(),
            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
        };

        private static JournalEntry MapJournalEntry(SqlDataReader reader) => new JournalEntry
        {
            JournalEntryID = Convert.ToInt32(reader["JournalEntryID"]),
            UserID         = Convert.ToInt32(reader["UserID"]),
            MoodID         = reader["MoodID"] == DBNull.Value ? null : Convert.ToInt32(reader["MoodID"]),
            EntryDate      = Convert.ToDateTime(reader["EntryDate"]),
            Title          = reader["Title"].ToString(),
            Content        = reader["Content"] == DBNull.Value ? null : reader["Content"].ToString(),
            CreatedAt      = Convert.ToDateTime(reader["CreatedAt"]),
            UpdatedAt      = reader["UpdatedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["UpdatedAt"])
        };
    }
}