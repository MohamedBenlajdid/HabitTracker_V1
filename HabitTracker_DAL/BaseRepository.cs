using Microsoft.Data.SqlClient;
using System.Data;

namespace HabitTracker.DAL
{
    public abstract class BaseRepository
    {
        // ── Connection helper ──
        protected SqlConnection GetConnection()
        {
            var conn = AppConfig.GetConnection();
            if (conn.State != ConnectionState.Open)
                conn.Open();
            return conn;
        }

        // ── Execute a non‑query (INSERT, UPDATE, DELETE) ──
        protected int ExecuteNonQuery(string commandText,
                                       CommandType commandType,
                                       params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(commandText, conn);
            cmd.CommandType = commandType;
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteNonQuery();
        }

        // ── Execute a scalar (e.g., COUNT, SCOPE_IDENTITY) ──
        protected object ExecuteScalar(string commandText,
                                       CommandType commandType,
                                       params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(commandText, conn);
            cmd.CommandType = commandType;
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            return cmd.ExecuteScalar();
        }

        // ── Execute a reader and map to a list of objects ──
        protected List<T> ExecuteReader<T>(string commandText,
                                           CommandType commandType,
                                           Func<SqlDataReader, T> mapper,
                                           params SqlParameter[] parameters)
        {
            var list = new List<T>();
            using var conn = GetConnection();
            using var cmd = new SqlCommand(commandText, conn);
            cmd.CommandType = commandType;
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(mapper(reader));
            }
            return list;
        }

        // ── Convenience: stored procedure non‑query ──
        protected int ExecuteStoredProcedure(string procedureName,
                                             params SqlParameter[] parameters)
        {
            return ExecuteNonQuery(procedureName, CommandType.StoredProcedure, parameters);
        }

        // ── Convenience: stored procedure reader ──
        protected List<T> ExecuteStoredProcedure<T>(string procedureName,
                                                    Func<SqlDataReader, T> mapper,
                                                    params SqlParameter[] parameters)
        {
            return ExecuteReader(procedureName, CommandType.StoredProcedure, mapper, parameters);
        }
    }
}