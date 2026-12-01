// DataFenceComponents Copyright (c) 2026 All rights reserved.

using System.Data;

namespace Demo.Tests
{
    /// <summary>Demo only, not part of the components. Loads a sample table from a CSV file in the Tests\Data folder, so the simulated database has rows to return.</summary>
    internal static class DemoData
    {
        // The first line of the CSV file holds the column names and every other line is a row.
        // Values cannot contain commas or quotes. All columns are text.
        public static DataTable Load(string tableName)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Tests", "Data", tableName + ".csv");
            string[] lines = File.ReadAllLines(path);
            var table = new DataTable(tableName);
            foreach (string columnName in lines[0].Split(','))
            {
                table.Columns.Add(columnName, typeof(string));
            }

            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Length > 0)
                {
                    table.Rows.Add(lines[i].Split(','));
                }
            }

            return table;
        }

        // The first row as one line, so a demo can show the whole record.
        public static string FirstRow(DataTable? table) =>
            table is null || table.Rows.Count == 0 ? string.Empty : string.Join(", ", table.Rows[0].ItemArray);

        // The first row as column=value pairs, for demos where the column name matters.
        public static string FirstRowWithNames(DataTable? table)
        {
            if (table is null || table.Rows.Count == 0)
            {
                return string.Empty;
            }

            return string.Join(", ", table.Columns.Cast<DataColumn>().Select(c => c.ColumnName + "=" + table.Rows[0][c]));
        }
    }
}
