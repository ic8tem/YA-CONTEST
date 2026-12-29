// YA-CONTEST — GPL-3.0-or-later
// Estrazione dei testi dell'interfaccia dal codice C#: le chiavi delle traduzioni sono i testi italiani, così come sono scritti.
// I testi con dati dentro ($"Trovati {n} QSO" oppure "Trovati " + n + " QSO") diventano una chiave sola: «Trovati {0} QSO»,
// che il programma riconosce al momento di mostrare la scritta (YaContest.Core/Lang.cs).
// Uso: Estrai <cartella src> <file di uscita tsv>; ogni riga: testo TAB file:riga TAB contesto TAB esito (ok/scarto).
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// metodi e costruttori i cui argomenti non sono scritte per l'utente
var noCall = new HashSet<string>(StringComparer.Ordinal)
{
    "StartsWith", "EndsWith", "IndexOf", "LastIndexOf", "Replace", "Split", "Equals", "Trim", "TrimEnd", "TrimStart", "ToString", "ParseExact", "TryParseExact",
    "IsMatch", "Match", "Matches", "Regex", "Combine", "Res", "GetResourceObservable", "FindResource", "Parse", "AddWithValue", "SqliteCommand", "Exec", "Uri",
    "GetProperty", "TryGetProperty", "GetEnvironmentVariable", "SetEnvironmentVariable", "GetFiles", "EnumerateFiles", "Exists", "GetString", "FontFamily", "SetKey",
    "GetCultureInfo", "DllImport", "GetEncoding", "Write_", "Import", "TryAddWithoutValidation", "Load_", "GetDirectories", "ProcessStartInfo", "Elem", "Attribute", "Element", "WriteElementString", "WriteAttributeString",
    "WriteStartElement", "GetManifestResourceStream", "EnumerateDirectories", "Mutex", "XElement", "XAttribute", "Descendants", "ProductInfoHeaderValue", "GetExport", "TryGetExport", "nameof", "NumberFormat", "Family", "Diagnostics.Write",
};
string src = args[0];
using var w = new StreamWriter(args[1], false, new UTF8Encoding(false));
foreach (var f in Directory.EnumerateFiles(src, "*.cs", SearchOption.AllDirectories).OrderBy(x => x, StringComparer.Ordinal))
{
    if (f.Contains("/obj/") || f.Contains("/bin/") || f.Contains("\\obj\\") || f.Contains("\\bin\\")) continue;
    var tree = CSharpSyntaxTree.ParseText(File.ReadAllText(f), new CSharpParseOptions(LanguageVersion.Latest));
    foreach (var e in tree.GetRoot().DescendantNodes().OfType<ExpressionSyntax>())
    {
        if (!IsString(e) || InsideLarger(e)) continue;
        var (key, _) = Template(e);
        if (key.Trim().Length == 0 || key.Any(c => char.IsControl(c) && c is not ('\n' or '\r')) || key.Replace("\r\n", "\n").Contains('\r')) continue;
        int line = tree.GetLineSpan(e.Span).StartLinePosition.Line + 1;
        string ctx = Context(e, out bool bad);
        w.WriteLine($"{Esc(key)}\t{Path.GetRelativePath(src, f)}:{line}\t{ctx}\t{(bad ? "scarto" : "ok")}");
    }
}

static string Esc(string s) => s.Replace("\r\n", "\n").Replace("\n", "\\n").Replace("\t", "\\t");

static bool IsString(ExpressionSyntax e) => e switch
{
    LiteralExpressionSyntax l => l.IsKind(SyntaxKind.StringLiteralExpression),
    InterpolatedStringExpressionSyntax => true,
    BinaryExpressionSyntax b when b.IsKind(SyntaxKind.AddExpression) => Flat(b).Any(p => p is InterpolatedStringExpressionSyntax || p is LiteralExpressionSyntax l && l.IsKind(SyntaxKind.StringLiteralExpression)),
    _ => false,
};

// parte di una somma o di un'interpolazione già raccolta per intero? (una stringa dentro un buco {…} invece è un testo a sé)
static bool InsideLarger(ExpressionSyntax e)
{
    SyntaxNode n = e;
    while (n.Parent is ParenthesizedExpressionSyntax p) n = p;
    return n.Parent is BinaryExpressionSyntax b && b.IsKind(SyntaxKind.AddExpression) && IsString(b);
}

static IEnumerable<ExpressionSyntax> Flat(ExpressionSyntax e)
{
    while (e is ParenthesizedExpressionSyntax p && p.Expression is LiteralExpressionSyntax or ParenthesizedExpressionSyntax { Expression: BinaryExpressionSyntax } && e is ParenthesizedExpressionSyntax q && IsString(q.Expression)) e = q.Expression;
    if (e is BinaryExpressionSyntax b && b.IsKind(SyntaxKind.AddExpression)) { foreach (var x in Flat(b.Left)) yield return x; foreach (var x in Flat(b.Right)) yield return x; }
    else yield return e;
}

static (string, int) Template(ExpressionSyntax e)
{
    var sb = new StringBuilder(); int n = 0; bool lastHole = false;
    void Hole() { if (!lastHole) sb.Append('{').Append(n++).Append('}'); lastHole = true; }
    void Lit(string s) { if (s.Length > 0) { sb.Append(s); lastHole = false; } }
    foreach (var p in Flat(e))
        switch (p)
        {
            case LiteralExpressionSyntax l when l.IsKind(SyntaxKind.StringLiteralExpression): Lit(l.Token.ValueText); break;
            case LiteralExpressionSyntax l when l.IsKind(SyntaxKind.CharacterLiteralExpression): Lit(l.Token.ValueText); break;
            case InterpolatedStringExpressionSyntax i:
                foreach (var c in i.Contents)
                    if (c is InterpolatedStringTextSyntax t) Lit(t.TextToken.ValueText.Replace("{{", "{").Replace("}}", "}"));
                    else Hole();
                break;
            default: Hole(); break;
        }
    return (sb.ToString(), n);
}

string Context(ExpressionSyntax e, out bool bad)
{
    bad = false; SyntaxNode n = e;
    string first = "";
    for (var p = n.Parent; p != null; n = p, p = p.Parent)
    {
        switch (p)
        {
            case AttributeSyntax: bad = true; return "attributo";
            case CaseSwitchLabelSyntax or PatternSyntax: bad = true; return "case";
            case BinaryExpressionSyntax b when b.IsKind(SyntaxKind.EqualsExpression) || b.IsKind(SyntaxKind.NotEqualsExpression): bad = true; return "confronto";
            case BracketedArgumentListSyntax: bad = true; return "indice";
            case InterpolationFormatClauseSyntax: bad = true; return "formato";
            case ArgumentSyntax a when p.Parent?.Parent is InvocationExpressionSyntax inv:
                {
                    string full = inv.Expression.ToString(), name = full.Split('.').Last().Split('<')[0].Split('?')[0];
                    if (first == "") first = "arg " + name;
                    if (noCall.Contains(name) || full == "Diagnostics.Write") { bad = true; return "arg " + name; }
                    if (full.StartsWith("File.") || full.StartsWith("Path.") || full.StartsWith("Directory.") || full.StartsWith("Process.") || full.StartsWith("Regex.")) { bad = true; return "arg " + full; }
                    break;
                }
            case ArgumentSyntax a when p.Parent?.Parent is ObjectCreationExpressionSyntax oc:
                {
                    string name = oc.Type.ToString().Split('.').Last();
                    if (first == "") first = "new " + name;
                    if (noCall.Contains(name) || name.EndsWith("Exception")) { bad = noCall.Contains(name); return "new " + name; }
                    break;
                }
            case AssignmentExpressionSyntax asg when asg.Right == n: return first + " =" + asg.Left.ToString().Split('.').Last();
            case ThrowExpressionSyntax or ThrowStatementSyntax: return first + " throw";
            case VariableDeclaratorSyntax v: return first + " var " + v.Identifier.Text;
            case ReturnStatementSyntax or ArrowExpressionClauseSyntax:
                {
                    var m = p.Ancestors().FirstOrDefault(x => x is MethodDeclarationSyntax or PropertyDeclarationSyntax or LocalFunctionStatementSyntax);
                    string nm = m switch { MethodDeclarationSyntax a => a.Identifier.Text, PropertyDeclarationSyntax b => b.Identifier.Text, LocalFunctionStatementSyntax c => c.Identifier.Text, _ => "?" };
                    return first + " ret " + nm;
                }
            case StatementSyntax or MemberDeclarationSyntax: return first;
        }
    }
    return first;
}
