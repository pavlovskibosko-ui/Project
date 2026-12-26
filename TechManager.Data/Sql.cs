using System.Data;
using Microsoft.Data.SqlClient;

namespace TechManager.Data;

internal static class Sql
{
    public static void NVarChar(SqlCommand command, string name, int length, string value)
    {
        var parameter = command.Parameters.Add(name, SqlDbType.NVarChar, length);
        parameter.Value = value;
    }

    public static void Int(SqlCommand command, string name, int value)
    {
        command.Parameters.Add(name, SqlDbType.Int).Value = value;
    }

    public static void Decimal61(SqlCommand command, string name, decimal value)
    {
        var parameter = command.Parameters.Add(name, SqlDbType.Decimal);
        parameter.Precision = 6;
        parameter.Scale = 1;
        parameter.Value = value;
    }

    public static void Date(SqlCommand command, string name, DateTime value)
    {
        command.Parameters.Add(name, SqlDbType.Date).Value = value.Date;
    }

    public static void DateTime2(SqlCommand command, string name, DateTime value)
    {
        command.Parameters.Add(name, SqlDbType.DateTime2).Value = value;
    }
}
