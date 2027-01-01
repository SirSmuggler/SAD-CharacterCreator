using Microsoft.JSInterop;

namespace SAD.Web.Services
{
    // Browser replacements for the desktop file dialogs and a local auto save
    public class BrowserFiles(IJSRuntime js)
    {
        private const string AutoSaveKey = "sad-team";

        public ValueTask Download(string fileName, byte[] content, string contentType) =>
            js.InvokeVoidAsync("sadFiles.download", fileName, content, contentType);

        public ValueTask AutoSave(string json) => js.InvokeVoidAsync("localStorage.setItem", AutoSaveKey, json);

        public ValueTask<string?> LoadAutoSave() => js.InvokeAsync<string?>("localStorage.getItem", AutoSaveKey);
    }
}
