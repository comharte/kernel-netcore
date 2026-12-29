using static Comharte.Kernel.Components.Repository.Database.ConnectionStringBuilderConfiguration;

namespace Comharte.Kernel.Components.Repository.Database;

public class ConnectionStringBuilderConfiguration : Dictionary<string, ConnectionStringParameters>
{
    public class ConnectionStringParameters
    {
        public string Server { get; set; } = string.Empty;

        public string Database { get; set; } = string.Empty;
    }
}
