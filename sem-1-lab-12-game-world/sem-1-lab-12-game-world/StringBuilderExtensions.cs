
using System.Text;

namespace Game;

public static class StringBuilderExtensions
{
    public static void AppendGameEvent(
        this StringBuilder builder,
        int step,
        int x,
        int y,
        string result)
    {
        builder.Append("Ход ");
        builder.Append(step);
        builder.Append(" | (");
        builder.Append(x);
        builder.Append(", ");
        builder.Append(y);
        builder.Append(") | ");
        builder.AppendLine(result);
    }
}
