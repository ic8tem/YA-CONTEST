// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;

namespace YaContest.Core.Net;

/// <summary>Comandi «DX» per il cluster.</summary>
public static class DxCommands
{
    /// <summary>Spot di un'altra stazione: la frequenza su cui la si ascolta.</summary>
    public static string Spot(double freqKHz, string call) => string.Create(CultureInfo.InvariantCulture, $"DX {freqKHz:0.0} {call}");
    /// <summary>Spot di sé stessi: in split vale la frequenza di trasmissione, è lì che ci sentono.</summary>
    public static string Self(double freqKHz, double? splitTxKHz, string call) => Spot(splitTxKHz ?? freqKHz, call) + " CQ";
}
