// Script de un solo fichero (.NET 10): sin compilación AOT, que no hace falta aquí.
#:property PublishAot=false
#:project ../../src/Concilia.Core/Concilia.Core.csproj

// Documento extra de PURE de la evaluación 2 (SPRAT, autor, 26-11-2026): la
// cobertura del catálogo frente a los 70 requisitos que trae el propio
// documento, escritos por sus autores (docs/evaluacion-2/sprat/requisitos-sprat.md).
// Es la referencia que no ha hecho ni el autor ni una IA.
//
// Dos órdenes, desde la raíz del repositorio y con la API en marcha:
//   hojas:    lee de la API el trabajo del catálogo del proyecto y su comparación
//             de A, B y el árbitro (que trae el texto de las tres propuestas, sin
//             leer data/), y escribe docs/evaluacion-2/sprat/revision/cobertura.csv:
//             cada requisito del documento frente a cada propuesta, en orden
//             aleatorio y sin decir de quién es, con los 3 elementos más parecidos
//             por embeddings. El autor rellena la columna «cubierta» (sí / en
//             parte / no). La clave, aparte, en claves.json.
//   calcular: lee la hoja y escribe docs/evaluacion-2/sprat/cobertura.md: la
//             cobertura de A, B y la unión frente a los 70 requisitos y frente a
//             los 25 de prioridad 1 y 2, con «sí» = 1 y «en parte» = ½. Al lado, la
//             estimación automática (el elemento más parecido desde 0,70), solo
//             como comparación: la medida es la del autor. Si existe
//             revision/comprobacion-catalogo-completo.csv (02-12-2026), añade la
//             cobertura tras la comprobación con los catálogos completos.
//
// Uso:
//   dotnet run scripts/evaluacion/sprat-cobertura.cs -- hojas ["PURE · sprat (evaluación 2)"] [--api http://127.0.0.1:8080]
//   dotnet run scripts/evaluacion/sprat-cobertura.cs -- calcular
using System.Globalization;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Concilia.Core.Embeddings;

const int Seed = 135;
var api = args.SkipWhile(a => a != "--api").Skip(1).FirstOrDefault()?.TrimEnd('/') ?? "http://127.0.0.1:8080";
var positional = args.Where((a, i) => !a.StartsWith("--") && (i == 0 || args[i - 1] != "--api")).ToList();
var folder = Path.Combine("docs", "evaluacion-2", "sprat");
var sheetFolder = Path.Combine(folder, "revision");
var utf8Bom = new UTF8Encoding(true);
var es = CultureInfo.GetCultureInfo("es-ES");
string[] slots = ["A", "B", "unión"];

switch (positional.FirstOrDefault())
{
    case "hojas":
        await Sheets(positional.Count > 1 ? positional[1] : "PURE · sprat (evaluación 2)");
        break;
    case "calcular":
        Calculate();
        break;
    default:
        Console.WriteLine("Uso: sprat-cobertura.cs hojas [proyecto] [--api url] | calcular");
        return 1;
}
return 0;

async Task Sheets(string projectName)
{
    var reference = Reference();
    Console.WriteLine($"{reference.Count} requisitos de referencia.");
    using var http = new HttpClient { BaseAddress = new Uri(api), Timeout = TimeSpan.FromMinutes(5) };
    var project = (await http.GetFromJsonAsync<JsonArray>("/projects"))!.First(p => p!["name"]!.GetValue<string>() == projectName)!;
    var jobs = (await http.GetFromJsonAsync<JsonArray>($"/projects/{project["id"]}/jobs"))!;
    var job = jobs.Select(j => j!["job"]!).Where(j => j["kind"]!.GetValue<string>() == "catalog-v0" && j["finishedAt"] is not null)
        .OrderBy(j => j["createdAt"]!.GetValue<DateTimeOffset>()).Last();
    var comparison = (await http.GetFromJsonAsync<JsonObject>($"/jobs/{job["id"]}/comparison"))!;

    // The three proposals, from the comparison: each element of A and B once, and the union.
    var items = slots.ToDictionary(s => s, _ => new Dictionary<string, string>());
    foreach (var row in comparison["rows"]!.AsArray())
    {
        if (row!["kind"]!.GetValue<string>() == "Merged")
            items["unión"][row["arbiterId"]!.GetValue<string>()] = row["arbiterText"]!.GetValue<string>();
        foreach (var (slot, key) in new[] { ("A", "a"), ("B", "b") })
            foreach (var e in row[key]!.AsArray())
                items[slot][e!["id"]!.GetValue<string>()] = e["text"]!.GetValue<string>();
    }
    foreach (var s in slots) Console.WriteLine($"{s}: {items[s].Count} elementos");

    using var embedder = new OnnxTextEmbedder(Path.Combine("models", "paraphrase-multilingual-MiniLM-L12-v2"));
    var all = reference.Select(r => r.Definition).Concat(items.Values.SelectMany(d => d.Values)).Distinct().ToList();
    var vectors = new Dictionary<string, float[]>();
    for (var start = 0; start < all.Count; start += 256)
    {
        var batch = all.Skip(start).Take(256).ToList();
        var v = embedder.Embed(batch);
        for (var i = 0; i < batch.Count; i++) vectors[batch[i]] = v[i];
    }

    var rows = new List<(string[] Cells, JsonObject Key)>();
    foreach (var r in reference)
        foreach (var slot in slots)
        {
            var nearest = items[slot].Select(kv => (Id: kv.Key, Text: kv.Value, Sim: VectorMath.Cosine(vectors[r.Definition], vectors[kv.Value])))
                .OrderByDescending(x => x.Sim).Take(3).ToList();
            rows.Add(([r.Id, r.Priority, r.Definition, string.Join("\n", nearest.Select((x, n) => $"{n + 1}. {x.Text}")), ""],
                new JsonObject { ["requisito"] = r.Id, ["prioridad"] = r.Priority, ["propuesta"] = slot,
                    ["mas_parecido"] = nearest[0].Id, ["similitud"] = Math.Round(nearest[0].Sim, 3) }));
        }

    Directory.CreateDirectory(sheetFolder);
    var random = new Random(Seed);
    var shuffled = rows.OrderBy(_ => random.Next()).ToList();
    var csv = new StringBuilder();
    csv.AppendLine(string.Join(";", new[] { "fila", "requisito", "prioridad", "definicion", "elementos_mas_parecidos", "cubierta" }.Select(Cell)));
    var keys = new JsonObject { ["proyecto"] = projectName, ["trabajo"] = job["id"]!.GetValue<string>(), ["fecha"] = DateTime.Now.ToString("dd-MM-yyyy HH:mm") };
    var sheetKeys = new JsonObject();
    for (var i = 0; i < shuffled.Count; i++)
    {
        csv.AppendLine(string.Join(";", new[] { (i + 1).ToString() }.Concat(shuffled[i].Cells).Select(Cell)));
        sheetKeys[(i + 1).ToString()] = shuffled[i].Key;
    }
    keys["cobertura"] = sheetKeys;
    File.WriteAllText(Path.Combine(sheetFolder, "cobertura.csv"), csv.ToString(), utf8Bom);
    File.WriteAllText(Path.Combine(sheetFolder, "claves.json"), keys.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }), new UTF8Encoding(false));
    Console.WriteLine($"cobertura.csv: {shuffled.Count} filas, en {sheetFolder}");
}

void Calculate()
{
    var keys = JsonNode.Parse(File.ReadAllText(Path.Combine(sheetFolder, "claves.json")))!["cobertura"]!.AsObject();
    var rows = ReadSheet(Path.Combine(sheetFolder, "cobertura.csv"))
        .Select(r => (Row: r, Key: keys[r["fila"]]!)).ToList();
    var pending = rows.Count(x => Answer(x.Row["cubierta"]) is null);

    // The check against the full catalogs (02-12-2026, confirmed by the author): the
    // sheet showed only the 3 most similar elements. A cell changes only when the
    // element that covers it was not among them («estaba_entre_los_3» = no).
    var checkPath = Path.Combine(sheetFolder, "comprobacion-catalogo-completo.csv");
    var checkedCells = File.Exists(checkPath)
        ? ReadSheet(checkPath).Where(r => r["estaba_entre_los_3"] == "no" && Answer(r["comprobacion"]) is not null)
            .ToDictionary(r => r["fila"], r => Answer(r["comprobacion"])!)
        : [];
    static double Score(string? answer) => answer switch { "sí" => 1.0, "en parte" => 0.5, _ => 0.0 };

    string Line(string slot, Func<JsonNode, bool> filter)
    {
        var mine = rows.Where(x => x.Key["propuesta"]!.GetValue<string>() == slot && filter(x.Key)).ToList();
        var answered = mine.Where(x => Answer(x.Row["cubierta"]) is not null).ToList();
        var human = answered.Count == 0 ? double.NaN : answered.Average(x => Score(Answer(x.Row["cubierta"])));
        var afterCheck = answered.Count == 0 ? double.NaN
            : answered.Average(x => Score(checkedCells.GetValueOrDefault(x.Row["fila"]) ?? Answer(x.Row["cubierta"])));
        var auto = mine.Count == 0 ? double.NaN : mine.Average(x => x.Key["similitud"]!.GetValue<double>() >= 0.70 ? 1.0 : 0.0);
        string P(double v) => double.IsNaN(v) ? "—" : (v * 100).ToString("F1", es) + " %";
        return $"| {(slot == "unión" ? "Unión" : slot)} | {P(human)} | {P(afterCheck)} | {answered.Count} de {mine.Count} | {P(auto)} |";
    }

    var md = new StringBuilder();
    md.AppendLine("# SPRAT: cobertura del catálogo frente a los requisitos del documento");
    md.AppendLine();
    md.AppendLine($"Generado por `scripts/evaluacion/sprat-cobertura.cs` el {DateTime.Now:dd-MM-yyyy HH:mm}, con la hoja `revision/cobertura.csv` revisada por el autor a ciegas (sin saber de qué propuesta es cada fila). Cobertura = (sí + ½·en parte) / requisitos revisados. «Automática»: el elemento más parecido de la propuesta llega a 0,70 de similitud; solo para comparar, la medida es la del autor.");
    md.AppendLine().AppendLine($"«Tras la comprobación»: con las {checkedCells.Count} casillas de `revision/comprobacion-catalogo-completo.csv` en las que el elemento que cubre el requisito estaba en el catálogo, pero no entre los 3 que enseñaba la hoja (comprobación de Claude con los catálogos completos, confirmada por el autor el 02-12-2026).");
    if (pending > 0) md.AppendLine().AppendLine($"**Faltan {pending} filas por revisar.**");
    foreach (var (title, filter) in new (string, Func<JsonNode, bool>)[]
             {
                 ("Frente a los 70 requisitos", _ => true),
                 ("Frente a los 25 de prioridad 1 y 2 (lo que el cliente pidió para esta versión, P-001)", k => k["prioridad"]!.GetValue<string>() != "3"),
                 ("Solo los 45 de prioridad 3", k => k["prioridad"]!.GetValue<string>() == "3"),
             })
    {
        md.AppendLine().AppendLine($"## {title}").AppendLine();
        md.AppendLine("| Propuesta | Cobertura (autor, a ciegas) | Tras la comprobación | Revisadas | Automática |").AppendLine("| --- | --- | --- | --- | --- |");
        foreach (var slot in slots) md.AppendLine(Line(slot, filter));
    }
    File.WriteAllText(Path.Combine(folder, "cobertura.md"), md.ToString(), new UTF8Encoding(false));
    Console.WriteLine($"Escrito {Path.Combine(folder, "cobertura.md")} ({pending} filas sin revisar).");
}

List<(string Id, string Priority, string Definition)> Reference() =>
    File.ReadLines(Path.Combine(folder, "requisitos-sprat.md"))
        .Select(l => Regex.Match(l, @"^\|\s*((?:N?FR-[A-Z0-9]+|SR)\s+\d+)\s*\|\s*(\d)\s*\|\s*(.+?)\s*\|\s*$"))
        .Where(m => m.Success).Select(m => (m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value)).ToList();

static string Cell(string value) => $"\"{value.Replace("\"", "\"\"")}\"";

static List<Dictionary<string, string>> ReadSheet(string path)
{
    var text = File.ReadAllText(path).TrimStart('﻿');
    var records = new List<List<string>>();
    var field = new StringBuilder();
    var record = new List<string>();
    var quoted = false;
    for (var i = 0; i < text.Length; i++)
    {
        var c = text[i];
        if (quoted)
        {
            if (c == '"' && i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
            else if (c == '"') quoted = false;
            else field.Append(c);
        }
        else if (c == '"') quoted = true;
        else if (c == ';') { record.Add(field.ToString()); field.Clear(); }
        else if (c == '\n') { record.Add(field.ToString().TrimEnd('\r')); field.Clear(); records.Add(record); record = []; }
        else field.Append(c);
    }
    if (field.Length > 0 || record.Count > 0) { record.Add(field.ToString()); records.Add(record); }
    var header = records[0];
    return records.Skip(1).Where(r => r.Count == header.Count)
        .Select(r => header.Select((h, i) => (h, r[i])).ToDictionary(x => x.h, x => x.Item2)).ToList();
}

static string? Answer(string? value)
{
    var v = (value ?? "").Trim().ToLowerInvariant();
    return v switch
    {
        "sí" or "si" or "s" or "x" or "1" => "sí",
        "en parte" or "parte" or "p" or "parcial" => "en parte",
        "no" or "n" or "0" => "no",
        _ => null,
    };
}
