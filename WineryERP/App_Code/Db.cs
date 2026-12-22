using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

/// <summary>
/// Thin ADO.NET helper. Every query is parameterised; parameters are detached
/// after use so the same SqlParameter list can be reused for COUNT + SELECT.
/// </summary>
public static class Db
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string ConnectionString
    {
        get { return ConfigurationManager.ConnectionStrings["WineryDb"].ConnectionString; }
    }

    public static SqlParameter P(string name, object value)
    {
        return new SqlParameter(name, value ?? DBNull.Value);
    }

    public static DataTable Query(string sql, params SqlParameter[] ps)
    {
        using (var cn = new SqlConnection(ConnectionString))
        using (var cmd = new SqlCommand(sql, cn))
        {
            cmd.CommandTimeout = 60;
            if (ps != null) cmd.Parameters.AddRange(ps);
            var dt = new DataTable();
            using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            cmd.Parameters.Clear();
            return dt;
        }
    }

    public static object Scalar(string sql, params SqlParameter[] ps)
    {
        using (var cn = new SqlConnection(ConnectionString))
        using (var cmd = new SqlCommand(sql, cn))
        {
            if (ps != null) cmd.Parameters.AddRange(ps);
            cn.Open();
            object o = cmd.ExecuteScalar();
            cmd.Parameters.Clear();
            return o == DBNull.Value ? null : o;
        }
    }

    public static int Exec(string sql, params SqlParameter[] ps)
    {
        using (var cn = new SqlConnection(ConnectionString))
        using (var cmd = new SqlCommand(sql, cn))
        {
            if (ps != null) cmd.Parameters.AddRange(ps);
            cn.Open();
            int n = cmd.ExecuteNonQuery();
            cmd.Parameters.Clear();
            return n;
        }
    }

    public static decimal Dec(string sql, params SqlParameter[] ps)
    {
        object o = Scalar(sql, ps);
        return o == null ? 0m : Convert.ToDecimal(o, Inv);
    }

    /// <summary>Converts a DataTable to JSON-friendly rows. typeOf maps a column name to a field type (may be null).</summary>
    public static List<Dictionary<string, object>> Rows(DataTable dt, Func<string, string> typeOf)
    {
        var list = new List<Dictionary<string, object>>(dt.Rows.Count);
        foreach (DataRow r in dt.Rows)
        {
            var d = new Dictionary<string, object>(dt.Columns.Count);
            foreach (DataColumn c in dt.Columns)
                d[c.ColumnName] = Fmt(r[c], typeOf == null ? null : typeOf(c.ColumnName));
            list.Add(d);
        }
        return list;
    }

    public static List<Dictionary<string, object>> Rows(DataTable dt)
    {
        return Rows(dt, null);
    }

    public static object Fmt(object v, string type)
    {
        if (v == null || v is DBNull) return null;
        if (v is DateTime)
        {
            var d = (DateTime)v;
            if (type == "date") return d.ToString("yyyy-MM-dd", Inv);
            if (type == "datetime") return d.ToString("yyyy-MM-ddTHH:mm", Inv);
            return d.TimeOfDay.Ticks == 0 ? d.ToString("yyyy-MM-dd", Inv) : d.ToString("yyyy-MM-dd HH:mm", Inv);
        }
        if (v is TimeSpan) return ((TimeSpan)v).ToString(@"hh\:mm", Inv);
        if (v is byte[]) return null;
        return v;
    }
}

public class ApiException : Exception
{
    public int Status;
    public List<string> Errors;

    public ApiException(int status, string message) : base(message) { Status = status; }
    public ApiException(int status, string message, List<string> errors) : base(message) { Status = status; Errors = errors; }
}
