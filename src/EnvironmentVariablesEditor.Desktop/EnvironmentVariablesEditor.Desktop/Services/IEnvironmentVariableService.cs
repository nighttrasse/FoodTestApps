using System.Collections.Generic;

namespace EnvironmentVariablesEditor.Desktop.Services;

public interface IEnvironmentVariableService
{
    IReadOnlyDictionary<string, string?> GetValues(IEnumerable<string> names);

    bool SetValue(string name, string value);
}
