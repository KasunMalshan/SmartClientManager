using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SmartClientManager.Helpers
{
    /// <summary>
    /// RFC 4180 compliant CSV serializer and parser that operates strictly in memory.
    /// Ensures fields containing commas, quotes, or newlines are safely preserved.
    /// </summary>
    public static class CsvHelper
    {
        public static string EscapeField(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            bool mustQuote = value.Contains(',') || value.Contains('"') || value.Contains('\r') || value.Contains('\n');
            if (!mustQuote)
            {
                return value;
            }

            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        public static string FormatRow(IEnumerable<string?> fields)
        {
            var sb = new StringBuilder();
            bool first = true;

            foreach (string? field in fields)
            {
                if (!first)
                {
                    sb.Append(',');
                }

                sb.Append(EscapeField(field));
                first = false;
            }

            return sb.ToString();
        }

        public static List<List<string>> ParseCsv(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new InvalidDataException("CSV payload is empty.");
            }

            var rows = new List<List<string>>();
            var currentRow = new List<string>();
            var currentField = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < content.Length; i++)
            {
                char ch = content[i];

                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < content.Length && content[i + 1] == '"')
                        {
                            currentField.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        currentField.Append(ch);
                    }
                }
                else
                {
                    if (ch == '"')
                    {
                        if (currentField.Length > 0)
                        {
                            throw new InvalidDataException("Malformed CSV: unexpected quote character inside unquoted field.");
                        }

                        inQuotes = true;
                    }
                    else if (ch == ',')
                    {
                        currentRow.Add(currentField.ToString());
                        currentField.Clear();
                    }
                    else if (ch == '\r' || ch == '\n')
                    {
                        if (ch == '\r' && i + 1 < content.Length && content[i + 1] == '\n')
                        {
                            i++;
                        }

                        currentRow.Add(currentField.ToString());
                        currentField.Clear();

                        if (currentRow.Count > 1 || !string.IsNullOrEmpty(currentRow[0]))
                        {
                            rows.Add(currentRow);
                        }

                        currentRow = new List<string>();
                    }
                    else
                    {
                        currentField.Append(ch);
                    }
                }
            }

            if (inQuotes)
            {
                throw new InvalidDataException("Malformed CSV: unclosed quoted field.");
            }

            if (currentField.Length > 0 || currentRow.Count > 0)
            {
                currentRow.Add(currentField.ToString());
                if (currentRow.Count > 1 || !string.IsNullOrEmpty(currentRow[0]))
                {
                    rows.Add(currentRow);
                }
            }

            return rows;
        }
    }
}
