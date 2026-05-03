namespace EnvironmentVariablesEditor.Desktop.Services;

public class EnvironmentVariableService : IEnvironmentVariableService
{
    public IReadOnlyDictionary<string, string?> GetValues(IEnumerable<string> names)
    {
        var result = new Dictionary<string, string?>();
        foreach (var name in names)
        {
            var value = Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.User);

            if (value == null)
            {
                value = string.Empty;
                // What should be the default value for a non-existing environment variable?
                SetValue(name, value);
            }

            result[name] = value;
        }

        return result;
    }

    public bool SetValue(string name, string value)
    {
        var previousValue = Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.User);

        if (previousValue == value)
        {
            return false;
        }

        Environment.SetEnvironmentVariable(name, value, EnvironmentVariableTarget.User);
        return true;
    }
}
