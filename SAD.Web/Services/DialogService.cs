using Microsoft.AspNetCore.Components;

namespace SAD.Web.Services
{
    // Shows dialog components on top of the page and lets the caller await the result, like ShowDialog in the desktop app
    public class DialogService
    {
        public sealed class Entry
        {
            public required Type ComponentType { get; init; }
            public required Dictionary<string, object?> Parameters { get; init; }
            public TaskCompletionSource<object?> Completion { get; } = new();
        }

        private readonly List<Entry> open = [];

        public IReadOnlyList<Entry> Open => open;

        public event Action? Changed;

        // The component must declare a [Parameter] Action<object?> Close, which is supplied here
        public async Task<TResult?> Show<TComponent, TResult>(Dictionary<string, object?>? parameters = null) where TComponent : IComponent
        {
            Entry entry = new() { ComponentType = typeof(TComponent), Parameters = parameters ?? [] };
            entry.Parameters["Close"] = (Action<object?>)(result => Close(entry, result));
            open.Add(entry);
            Changed?.Invoke();
            object? result = await entry.Completion.Task;
            return result is TResult value ? value : default;
        }

        public Task Message(string title, string text) =>
            Show<Dialogs.MessageDialog, bool>(new() { ["Title"] = title, ["Text"] = text });

        public Task<bool> Confirm(string title, string text) =>
            Show<Dialogs.MessageDialog, bool>(new() { ["Title"] = title, ["Text"] = text, ["YesNo"] = true });

        // Lets the user pick one item, used for the choices events ask for
        public async Task<T?> Select<T>(string title, string prompt, IEnumerable<T> items, Func<T, string> display) where T : class
        {
            List<(object Item, string Label)> options = items.Select(i => ((object)i, display(i))).ToList();
            return await Show<Dialogs.SelectionDialog, object>(new() { ["Title"] = title, ["Prompt"] = prompt, ["Options"] = options }) as T;
        }

        private void Close(Entry entry, object? result)
        {
            open.Remove(entry);
            Changed?.Invoke();
            entry.Completion.TrySetResult(result);
        }
    }
}
