namespace BO;

using System.Reflection;
using System.Text;

public static class Tools
{
    public static string ToStringProperty<T>(this T obj)
    {
        if (obj is null) return string.Empty;

        var sb = new StringBuilder();
        var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (var p in props)
        {
            object? val;
            try
            {
                val = p.GetValue(obj);
            }
            catch
            {
                val = null;
            }

            sb.Append(p.Name).Append("=");

            if (val is null)
            {
                sb.Append("null");
            }
            else if (val is string)
            {
                sb.Append(val);
            }
            else if (val is System.Collections.IEnumerable enumerable)
            {
                sb.Append("[");
                var first = true;
                foreach (var it in enumerable)
                {
                    if (!first) sb.Append(", ");
                    if (it is null)
                        sb.Append("null");
                    else
                        sb.Append(it.ToString());
                    first = false;
                }
                sb.Append("]");
            }
            else
            {
                sb.Append(val.ToString());
            }

            sb.Append("; ");
        }

        return sb.ToString().Trim();
    }
}
