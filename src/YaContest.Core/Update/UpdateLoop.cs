// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Core.Update;

/// <summary>Quando si cercano da sole le versioni nuove: all'avvio e ogni 6 ore, mai durante un contest. In gara non si scarica niente: si aspetta la fine.</summary>
public static class UpdateLoop
{
    public static readonly TimeSpan Every = TimeSpan.FromHours(6), InContest = TimeSpan.FromMinutes(10);

    /// <summary>Gira finché <paramref name="wait"/> non lancia un'eccezione. on: controllo automatico acceso. check: cerca e scarica.</summary>
    public static async Task Run(Func<bool> on, Func<Task<bool>> contest, Func<Task> check, Func<TimeSpan, Task> wait)
    {
        while (true)
        {
            if (on() && !await contest().ConfigureAwait(false)) { try { await check().ConfigureAwait(false); } catch { } }
            // si riguarda anche dopo il controllo: la gara può essere cominciata mentre scaricava
            await wait(on() && await contest().ConfigureAwait(false) ? InContest : Every).ConfigureAwait(false);
        }
    }
}
