namespace TaskHub.MVC.Services;

public static class LocalEnv
{
    public static void Load(string path)
    {
        var number = 0;
        foreach (var raw in File.ReadLines(path))
        {
            number++;
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;
            if (line.StartsWith("export ", StringComparison.Ordinal)) line = line[7..].TrimStart();
            var separator = line.IndexOf('=');
            if (separator <= 0)
                throw new FormatException($"Invalid .env assignment on line {number}.");
            var name = line[..separator].Trim();
            if (name.Length == 0 || !(char.IsAsciiLetter(name[0]) || name[0] == '_') ||
                name.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '_'))
                throw new FormatException($"Invalid .env key on line {number}.");
            var value = line[(separator + 1)..].Trim();
            if (value.Length >= 2 && (value[0] == '"' || value[0] == '\''))
            {
                if (value[^1] != value[0])
                    throw new FormatException($"Unclosed .env quotation on line {number}.");
                value = value[1..^1];
            }
            if (Environment.GetEnvironmentVariable(name) is null)
                Environment.SetEnvironmentVariable(name, value);
        }
    }
}
