// YA-CONTEST — GPL-3.0-or-later
// Le tre domande su un rotore (fine corsa, overlap, settori vietati) e la prova di 10°, per la verifica guidata. I testi sono
// quelli di YA-ROT di IC8TEM, riusati dall'autore in YA-CONTEST (GPL-3.0). Stessi dati di Impostazioni › Rotori d'antenna.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Radio.Rotators;

namespace YaContest.App;

public static class RotorQuestions
{
    public static readonly string[] Stops = { "Sud passante (fine corsa a Nord, di serie)", "Nord passante (fine corsa a Sud)" };
    public const string StopHint = "Con il fine corsa a Nord da 283° a 87° si gira passando per il Sud e l'eventuale overlap sta a Nord; con il fine corsa a Sud («nord passante») si passa per il Nord e l'overlap sta a Sud. Conta per i settori vietati, per la strada scelta e per l'indicazione OVERLAP.";
    public const string SectorHint = "Uno per riga, gradi geografici da-a in senso orario, e se vuoi un nome: «120-150 tetto del vicino». Un comando verso un settore vietato, o che dovrebbe attraversarlo, viene rifiutato con un avviso. Vale per tutto: clic, sked, giro d'ascolto, giro libero, Luna.";
    public const string SectorError = "i settori vietati si scrivono uno per riga, così: 120-150 tetto del vicino";

    /// <summary>Chi decide da che parte gira l'antenna, se non è (solo) questo programma; vuoto per gli altri tipi.</summary>
    public static string WhoTurns(RotorConfig c) => c.Type == "prosistel" ? "Con il Prosistel il giro lo sceglie il controllore dentro i suoi limiti: metti qui lo stesso fine corsa. Il controllo sulla strada vale solo se girano nello stesso modo."
        : !c.KnowsPath ? "Da che parte girare lo decide l'altro programma: fine corsa e overlap si impostano lì. Qui contano i settori vietati, e si controlla solo la direzione da puntare, non la strada." : "";

    /// <summary>Le domande per <paramref name="c"/>: ogni risposta vale subito e chiama <paramref name="changed"/>. <paramref name="test"/> = prova di 10°, null = senza pulsante; <paramref name="stop"/> = STOP.</summary>
    public static Control Build(RotorConfig c, string title, Action changed, Func<(string Text, bool Turns)>? test, Action? stop = null)
    {
        static TextBlock T(string s, double size = 13, string res = "YaText") => new TextBlock { Text = s, FontSize = size, TextWrapping = TextWrapping.Wrap }.Res(TextBlock.ForegroundProperty, res);
        var p = new StackPanel { Spacing = 6 };
        var h = T(title, 15); h.FontWeight = FontWeight.Bold; p.Children.Add(h);
        if (WhoTurns(c) is { Length: > 0 } who) p.Children.Add(T(who, 12, "YaMuted"));
        if (c.KnowsPath)
        {
            var side1 = new ComboBox { ItemsSource = Stops, SelectedIndex = c.NorthPassing ? 1 : 0, MinWidth = 330 };
            var over = new NumericUpDown { Minimum = 0, Maximum = 90, FormatString = "0", MinWidth = 120 };
            var side = T("");
            bool filling = false;
            void Show()
            {
                filling = true;
                bool can = c.NorthPassing ? c.TakesNorthOverlap : c.TakesOverlap && c.MinAz == 0;
                over.IsEnabled = can; over.Value = !can ? 0 : c.NorthPassing ? c.NorthOverlap : Math.Clamp(c.MaxAz - 360, 0, 90);
                side.Text = (c.NorthPassing ? "2. Overlap a Sud (gradi oltre il giro completo)" : "2. Overlap a Nord (gradi oltre il giro completo)") + (can ? "" : c.Type == "gs232" ? ": il GS-232 non accetta gradi oltre 450, quindi qui non si usa" : ": questo controllore non lo accetta");
                filling = false;
            }
            side1.SelectionChanged += (_, _) => { if (side1.SelectedIndex < 0) return; c.NorthPassing = side1.SelectedIndex == 1; Show(); changed(); };
            over.ValueChanged += (_, _) =>
            {
                if (filling) return;
                int v = (int)(over.Value ?? 0);
                if (c.NorthPassing) c.NorthOverlap = v; else c.MaxAz = 360 + v;
                changed();
            };
            p.Children.Add(T("1. Da che parte sta il fine corsa?")); p.Children.Add(side1); p.Children.Add(T(StopHint, 12, "YaMuted"));
            p.Children.Add(side); p.Children.Add(over);
            p.Children.Add(T("0 = nessun overlap. Scrivilo solo se il controllore dice e accetta quei gradi.", 12, "YaMuted"));
            Show();
        }
        var bad = T("", 12, "YaMult1"); bad.IsVisible = false;
        var sect = new TextBox { Text = RotorSectors.Lines(c.SectorList), AcceptsReturn = true, MinHeight = 64, Watermark = "120-150 tetto del vicino" };
        sect.TextChanged += (_, _) =>
        {
            bool ok = c.SetSectors(sect.Text);
            bad.Text = ok ? "" : "Non salvato: " + SectorError; bad.IsVisible = !ok;
            if (ok) changed();
        };
        p.Children.Add(T((c.KnowsPath ? "3. " : "") + "Settori vietati (l'antenna non ci punta e non ci passa)")); p.Children.Add(sect); p.Children.Add(bad); p.Children.Add(T(SectorHint, 12, "YaMuted"));
        if (test != null)
        {
            var said = T("", 12, "YaNew");
            var go = new Button { Content = "Prova: gira di 10°" };
            ToolTip.SetTip(go, "L'antenna si muove davvero, solo con questo clic, e rispetta fine corsa e settori vietati");
            // Invio porta avanti la guida: non deve mai muovere l'antenna
            go.AddHandler(Avalonia.Input.InputElement.KeyDownEvent, (_, e) => { if (e.Key == Avalonia.Input.Key.Enter) e.Handled = true; }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
            // dopo il giro si chiede se è andato dalla parte giusta
            var yes = new Button { Content = "Sì" }; var no = new Button { Content = "No, al contrario" };
            var asked = T("L'antenna si è mossa da quella parte?"); asked.VerticalAlignment = VerticalAlignment.Center;
            var ask = new WrapPanel { IsVisible = false, Children = { asked, yes, no } };
            foreach (var x in ask.Children) x.Margin = new Thickness(0, 0, 8, 4);
            yes.Click += (_, _) => { ask.IsVisible = false; said.Text = "Bene: il rotore è a posto."; };
            no.Click += (_, _) => { ask.IsVisible = false; said.Text = "Il verso è scambiato: controlla i fili del motore o l'impostazione del controllore, poi rifai la prova. Fino ad allora non comandarlo dal PC: potrebbe entrare nei settori vietati."; };
            go.Click += (_, _) => { var (text, turns) = test(); said.Text = text; ask.IsVisible = turns; };
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { go } };
            if (stop != null) { var b = new Button { Content = "STOP", FontWeight = FontWeight.Bold, FontSize = 18, Padding = new Thickness(28, 8) }.Res(Button.ForegroundProperty, "YaMult1"); b.Click += (_, _) => { stop(); said.Text = "Rotore fermo"; }; row.Children.Add(b); }
            p.Children.Add(row); p.Children.Add(said); p.Children.Add(ask);
        }
        return new Border { Child = p, Padding = new Thickness(10), CornerRadius = new CornerRadius(4), BorderThickness = new Thickness(1) }.Res(Border.BorderBrushProperty, "YaBorder");
    }
}
