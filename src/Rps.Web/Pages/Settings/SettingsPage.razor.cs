using Microsoft.AspNetCore.Components;
using MudBlazor;
using Rps.Domain;
using Rps.Web.Shared.Api;
using Rps.Web.Entities.Moves.Api;
using Rps.Web.Entities.Moves.Model;

namespace Rps.Web.Pages.Settings;

public partial class SettingsPage
{
    private List<GameMove> rows = [];
    private MoveSetError error;
    private string? noticeKey;
    private bool busy;
    private bool applying;
    private int? dragIndex;
    private int? overIndex;

    [Inject]
    private GameState State { get; set; } = null!;

    [Inject]
    private IMovesApi MovesApi { get; set; } = null!;

    [Inject]
    private IDialogService Dialogs { get; set; } = null!;

    protected override void OnInitialized()
    {
        base.OnInitialized();
        State.Changed += HandleStateChanged;
        Load();
    }

    protected override void OnDisposing() => State.Changed -= HandleStateChanged;

    private void HandleStateChanged()
    {
        if (applying) return;
        Load();
        _ = InvokeAsync(StateHasChanged);
    }

    private void Load()
    {
        rows = State.Moves.ToList();
        error = MoveSetError.None;
    }

    private void Apply()
    {
        error = MoveSet.Validate(rows.Select(row => row.Name));
        if (error != MoveSetError.None) return;

        applying = true;
        try
        {
            State.Replace(rows);
        }
        finally
        {
            applying = false;
        }
    }

    private IReadOnlyList<string> BeatsOf(int index) =>
        new RuleBook(rows.Count).Beaten(index).Select(other => rows[other].Name).ToArray();

    private async Task ChangeCountAsync(int target)
    {
        if (busy || target == rows.Count || !MoveSet.IsAllowedCount(target)) return;

        if (target < rows.Count)
        {
            await ShrinkAsync(target);
            return;
        }

        busy = true;
        noticeKey = null;
        try
        {
            var needed = target - rows.Count;
            var names = await MovesApi.SuggestAsync(rows.Select(row => row.Name).ToArray(), needed, Loc.Language);
            rows.AddRange(names.Take(needed).Select(name => GameMove.Create(name)));
            Apply();
        }
        catch (ApiException)
        {
            noticeKey = "settings.offline";
        }
        finally
        {
            busy = false;
        }
    }

    private async Task ShrinkAsync(int target)
    {
        var renamed = rows.Skip(target).Where(row => row.Renamed).Select(row => row.Name).ToArray();
        if (renamed.Length > 0)
        {
            var confirmed = await Dialogs.ShowMessageBoxAsync(
                Loc["settings.confirm.title"],
                Loc.Format("settings.confirm.text", string.Join(", ", renamed)),
                Loc["settings.confirm.yes"],
                null,
                Loc["settings.confirm.no"]);
            if (confirmed != true) return;
        }

        rows.RemoveRange(target, rows.Count - target);
        noticeKey = null;
        Apply();
    }

    private void Rename(Guid id, string name)
    {
        var index = rows.FindIndex(row => row.Id == id);
        var trimmed = name.Trim();
        if (index < 0 || trimmed == rows[index].Name) return;

        rows[index] = rows[index] with { Name = trimmed, Renamed = true };
        Apply();
    }

    private void Reorder(int from, int to)
    {
        if (from == to || from < 0 || to < 0 || from >= rows.Count || to >= rows.Count) return;

        var row = rows[from];
        rows.RemoveAt(from);
        rows.Insert(to, row);
        Apply();
    }

    private void Drop(int target)
    {
        if (dragIndex is { } source) Reorder(source, target);
        EndDrag();
    }

    private void EndDrag()
    {
        dragIndex = null;
        overIndex = null;
    }

    private void Reset()
    {
        rows = State.CreateDefaults().ToList();
        noticeKey = null;
        Apply();
    }
}
