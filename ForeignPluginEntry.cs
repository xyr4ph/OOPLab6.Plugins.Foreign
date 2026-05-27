using System.Collections.Generic;
using OOPLab6.Plugins;

namespace OOPLab6.Plugins.Foreign
{
    /// <summary>
    /// Entry point of the foreign plugin. Implements the host's IForeignPlugin contract
    /// while keeping all internal types independent of the host's native factory/renderer interfaces.
    /// </summary>
    public class ForeignPluginEntry : IForeignPlugin
    {
        public string GetPluginName() => "Foreign Shapes Pack";

        public List<object> GetShapeProviders() => new List<object> { new PentagonFactory() };

        public Dictionary<string, object> GetRenderMappings() => new()
        {
            { typeof(Pentagon).FullName!, new PentagonRenderer() }
        };
    }
}