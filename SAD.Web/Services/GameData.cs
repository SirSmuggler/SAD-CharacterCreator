using SAD_Character_Creator;

namespace SAD.Web.Services
{
    // Downloads the read-only base data and the mod templates that are published with the site
    public class GameData(HttpClient http)
    {
        private Task? loading;

        public DataStore Store { get; } = new(dataDirectory: "");
        public string ItemsTemplate { get; private set; } = "";
        public string MetadataTemplate { get; private set; } = "";

        public Task EnsureLoadedAsync() => loading ??= LoadAsync();

        private async Task LoadAsync()
        {
            string[] contents = await Task.WhenAll(DataStore.DataFileNames.Select(name => http.GetStringAsync($"data/{name}")));
            Dictionary<string, string> files = DataStore.DataFileNames
                .Zip(contents)
                .ToDictionary(p => p.First, p => p.Second);
            Store.LoadAll(name => files[name]);

            ItemsTemplate = await http.GetStringAsync("data/SAD_CC_CompanionMod/items.lua");
            MetadataTemplate = await http.GetStringAsync("data/SAD_CC_CompanionMod/metadata.lua");
        }
    }
}
