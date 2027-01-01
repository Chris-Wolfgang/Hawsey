using System.Threading.Channels;

namespace Wolfgang.Hawsey.UI.Shared.Tests.Unit.Pages;

/// <summary>
/// The pauses of a paced <see cref="Wolfgang.Hawsey.Engine.Game.GameSession"/>, held until
/// the test releases them. The game stops in each pause, so what the page shows during it
/// can be read at any time, however slowly the test runs.
/// </summary>
internal sealed class HeldPauses
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    private readonly Channel<TaskCompletionSource> _started = Channel.CreateUnbounded<TaskCompletionSource>();
    private readonly List<TaskCompletionSource> _held = [];



    /// <summary>The session's pause: ends when the test releases it, whatever its length.</summary>
    public Task PauseAsync(int _)
    {
        var pause = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _started.Writer.TryWrite(pause);

        return pause.Task;
    }



    /// <summary>
    /// Waits until the game is in a pause this has not yet returned. Each call takes one
    /// pause, in the order the game started them. Fails when none starts.
    /// </summary>
    public async Task NextAsync()
    {
        var pause = await _started
            .Reader
            .ReadAsync()
            .AsTask()
            .WaitAsync(Timeout);

        _held.Add(pause);
    }



    /// <summary>Ends every pause <see cref="NextAsync"/> has returned so far.</summary>
    public void Release()
    {
        foreach (var pause in _held)
        {
            pause.SetResult();
        }

        _held.Clear();
    }
}
