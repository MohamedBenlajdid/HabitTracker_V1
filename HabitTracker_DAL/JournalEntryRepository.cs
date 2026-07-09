using HabitTracker.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HabitTracker.DAL
{
    public class JournalEntryRepository : BaseRepository
    {
        private static JournalEntry Map(SqlDataReader reader) => new JournalEntry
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

        public int Create(JournalEntry entry)
        {
            var outParam = new SqlParameter("@NewID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            ExecuteStoredProcedure("sp_JournalEntries_Create",
                new SqlParameter("@UserID", entry.UserID),
                new SqlParameter("@MoodID", (object)entry.MoodID ?? DBNull.Value),
                new SqlParameter("@EntryDate", entry.EntryDate),
                new SqlParameter("@Title", entry.Title),
                new SqlParameter("@Content", (object)entry.Content ?? DBNull.Value),
                outParam);

            return (int)outParam.Value;
        }

        public bool Update(JournalEntry entry)
        {
            int rows = ExecuteStoredProcedure("sp_JournalEntries_Update",
                new SqlParameter("@JournalEntryID", entry.JournalEntryID),
                new SqlParameter("@MoodID", (object)entry.MoodID ?? DBNull.Value),
                new SqlParameter("@EntryDate", entry.EntryDate),
                new SqlParameter("@Title", entry.Title),
                new SqlParameter("@Content", (object)entry.Content ?? DBNull.Value));
            return rows > 0;
        }

        public bool Delete(int journalEntryId)
        {
            int rows = ExecuteStoredProcedure("sp_JournalEntries_Delete",
                new SqlParameter("@JournalEntryID", journalEntryId));
            return rows > 0;
        }

        public JournalEntry GetByID(int journalEntryId)
        {
            var list = ExecuteStoredProcedure("sp_JournalEntries_GetByID",
                Map,
                new SqlParameter("@JournalEntryID", journalEntryId));
            return list.Count > 0 ? list[0] : null;
        }

        public JournalEntry GetByUserIDAndTitle(int userId, string title)
        {
            var list = ExecuteStoredProcedure("sp_JournalEntries_GetByUserIDAndTitle",
                Map,
                new SqlParameter("@UserID", userId),
                new SqlParameter("@Title", title));
            return list.Count > 0 ? list[0] : null;
        }

        public List<JournalEntry> GetByUserID(int userId)
        {
            return ExecuteStoredProcedure("sp_JournalEntries_GetByUserID",
                Map,
                new SqlParameter("@UserID", userId));
        }

        public bool IsTitleExist(int userId, string title, int? exceptEntryID = null)
        {
            var result = ExecuteStoredProcedure<dynamic>("sp_JournalEntries_IsTitleExist",
                r => new { IsExist = Convert.ToBoolean(r["IsExist"]) },
                new SqlParameter("@UserID", userId),
                new SqlParameter("@Title", title),
                new SqlParameter("@ExceptedEntryID", (object)exceptEntryID ?? DBNull.Value));
            return result.Count > 0 && result[0].IsExist;
        }

        public List<JournalEntry> GetAll()
        {
            return ExecuteStoredProcedure("sp_JournalEntries_GetAll", Map);
        }

        public List<JournalEntry> GetAllPagination(int pageNumber = 1)
        {
            return ExecuteStoredProcedure("sp_JournalEntries_GetAllPagination",
                Map,
                new SqlParameter("@PageNumber", pageNumber));
        }

        // ── Tag management for entries ──
        public bool AddTag(int journalEntryId, int tagId)
        {
            int rows = ExecuteStoredProcedure("sp_JournalTags_Create",
                new SqlParameter("@JournalEntryID", journalEntryId),
                new SqlParameter("@TagID", tagId));
            return rows > 0;
        }

        public bool RemoveTag(int journalEntryId, int tagId)
        {
            int rows = ExecuteStoredProcedure("sp_JournalTags_Delete",
                new SqlParameter("@JournalEntryID", journalEntryId),
                new SqlParameter("@TagID", tagId));
            return rows > 0;
        }

        public List<Tag> GetTagsForEntry(int journalEntryId)
        {
            return ExecuteStoredProcedure("sp_JournalTags_GetByJournalEntryID",
                reader => new Tag
                {
                    TagID     = Convert.ToInt32(reader["TagID"]),
                    Name      = reader["Name"].ToString(),
                    CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                },
                new SqlParameter("@JournalEntryID", journalEntryId));
        }

        public List<JournalEntry> GetEntriesByTag(int tagId)
        {
            return ExecuteStoredProcedure("sp_JournalTags_GetByTagID",
                Map,
                new SqlParameter("@TagID", tagId));
        }

        public bool IsTagLinkExist(int journalEntryId, int tagId)
        {
            var result = ExecuteStoredProcedure<dynamic>("sp_JournalTags_IsLinkExist",
                r => new { IsExist = Convert.ToBoolean(r["IsExist"]) },
                new SqlParameter("@JournalEntryID", journalEntryId),
                new SqlParameter("@TagID", tagId));
            return result.Count > 0 && result[0].IsExist;
        }
    }
}