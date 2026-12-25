using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;

namespace Fabolus.Core.Tests.Diagnostics;

/// <summary>
/// The quality half of the report: whether a split that passes its gates is one anybody would want to
/// cast in. The gates say a split is two sound halves; they say nothing of a parting line that wobbles,
/// a mating face that is ragged, or a half the cut left paper thin, and a mould can have all three and
/// pass. Everything here is read from the per-body files, so a threshold can be moved and the tables
/// rebuilt without cutting a mould.
/// </summary>
internal static partial class PartingScorecardReport
{
    /// <summary>The parting meshes whose halves are measured: the two the app would really use.</summary>
    private static readonly string[] QualitySweeps = ["MouldLoft", "HeightField"];

    // ---------------------------------------------------------------------------------------------
    // The thresholds. Proposals, drawn from the baseline so that the two bodies whose moulds look
    // right (scalp, test_bolus_standard) come out clean on the line and the ones that look wrong do
    // not. They decide a word in a table and nothing else: no gate reads them.
    // ---------------------------------------------------------------------------------------------

    /// <summary>A traced line further than this (RMS) from itself smoothed over 10 mm is noisy.</summary>
    public const double NoisyWobbleRmsMm = 0.20;

    /// <summary>Or one with more turns sharper than 20° than this in every 100 mm.</summary>
    public const double NoisySharpPer100Mm = 5.0;

    /// <summary>A line as cut that strays further than this from the line as traced has moved.</summary>
    public const double StrayedMm = 3.0;

    /// <summary>A half whose lip is sharper than 30° along more than this share of its cavity edge has a sharp lip.</summary>
    public const double SharpLipPctOfEdge = 10.0;

    /// <summary>A mating face whose worst hundredth departs from itself smoothed by more than this is rough.</summary>
    public const double RoughP99Mm = 0.10;

    /// <summary>Or one with a 2 mm patch whose RMS departure is more than this.</summary>
    public const double RoughPatchRmsMm = 0.20;

    /// <summary>More than this much of the two halves' skin under 1 mm thick, made by the cut, is thin.</summary>
    public const double ThinByCutMm2 = 25.0;

    /// <summary>
    /// A land narrower than this along a tenth of the line is narrow. The land is the mould's own wall,
    /// so this is a statement about the wall a mould should be built with more than about any split:
    /// the fixtures' 2 mm wall fails it on every body and a 5 mm wall is expected to pass.
    /// </summary>
    public const double NarrowLandP10Mm = 4.0;

    /// <summary>
    /// A traced line further than this (RMS) from the one plane that fits it best is a curved line, and
    /// the split through it curves as much. This is the body's shape and where the line was put, not a
    /// fault of any parting mesh; it has a word because a split that curves is what a person sees.
    /// </summary>
    public const double CurvedLineOffFlatRmsMm = 5.0;

    /// <summary>A mating face that leaves the line's own range of heights by more than this is curved.</summary>
    public const double CurvedOvershootMm = 2.0;

    /// <summary>Or one that lies further from flat than its own line does by more than this (RMS).</summary>
    public const double CurvedPastLineMm = 1.0;

    /// <summary>What the quality measures add up to for one body and parting mesh.</summary>
    public sealed record Quality(IReadOnlyList<string> Faults, bool Measured)
    {
        public string Word => !Measured ? "-" : Faults.Count == 0 ? "clean" : string.Join(", ", Faults);
    }

    /// <summary>
    /// Sorts one parting mesh's quality measurements into faults. The line's own noise belongs to the
    /// body, so it is the same for both parting meshes; the rest is each mesh's own.
    /// </summary>
    public static Quality JudgeQuality(JsonNode? card, JsonNode? sweep)
    {
        var quality = sweep?["quality"];
        if (Flag(quality, "measured") != true) return new Quality([], false);

        var faults = new List<string>();
        if (Least(quality, "land", "p10Mm") < NarrowLandP10Mm) faults.Add("narrow land");

        var line = card?["quality"]?["line"]?["all"];
        if ((Number(line, "wobbleRmsMm") ?? 0) > NoisyWobbleRmsMm || (Number(line, "sharpTurnsPer100Mm") ?? 0) > NoisySharpPer100Mm)
            faults.Add("noisy line");
        if (Worst(quality, "cavityEdge", "offTracedMaxMm") > StrayedMm) faults.Add("off the line");
        if (Worst(quality, "cavityEdge", "pctOfEdgeLipUnder30Deg") > SharpLipPctOfEdge) faults.Add("sharp lip");
        if (Worst(quality, "roughness", "p99Mm") > RoughP99Mm || Worst(quality, "roughness", "roughestLocalRmsMm") > RoughPatchRmsMm)
            faults.Add("rough");
        if (Sum(quality, "thin", "under1BySplitMm2") > ThinByCutMm2) faults.Add("thin flap");
        if ((Number(quality, "curving", "lineOffFlatRmsMm") ?? 0) > CurvedLineOffFlatRmsMm) faults.Add("curved line");
        if ((Number(quality, "curving", "overshootMm") ?? 0) > CurvedOvershootMm
            || (Number(quality, "curving", "faceOffFlatRmsMm") ?? 0) - (Number(quality, "curving", "lineOffFlatRmsMm") ?? 0) > CurvedPastLineMm)
            faults.Add("curved face");

        return new Quality(faults, true);
    }

    // ==================================================================== one run

    /// <summary>
    /// What the moulds of this run were built with, at the head of the summary: the wall is the land
    /// round every cavity, and a run on rebuilt moulds must not be read as one on the saved ones.
    /// </summary>
    private static void AppendMoulds(StringBuilder md, List<(string Body, JsonNode Card)> cards)
    {
        static string Offsets(JsonNode? offsets) =>
            offsets is null ? "not recorded" : $"wall {F2(offsets, "wallMm")} mm, base {F2(offsets, "baseMm")} mm, top {F2(offsets, "topMm")} mm";

        static string Of(JsonNode card)
        {
            var mould = card["mould"];
            if (mould is null) return "not recorded";

            return Flag(mould, "rebuilt") == true
                ? $"rebuilt for this run at {Offsets(mould["built"])} (FABOLUS_SCORECARD_WALL); the fixture holds {Offsets(mould["saved"])}"
                : $"as saved in the fixture, {Offsets(mould["built"])}";
        }

        var said = cards.Select(c => (c.Body, Text: Of(c.Card))).ToList();
        if (said.All(s => s.Text == "not recorded")) return;

        md.AppendLine();
        if (said.Select(s => s.Text).Distinct().Count() == 1)
        {
            md.AppendLine($"**Moulds: {said[0].Text}.** The wall is the land round the cavity; see Quality.");
            return;
        }

        md.AppendLine("**Moulds differ between the bodies of this folder, so it holds more than one run:**").AppendLine();
        foreach (var (body, text) in said) md.AppendLine($"- {body}: {text}");
    }

    /// <summary>The short table that sits beside the gates: one row a body and parting mesh, one word at the end.</summary>
    private static void AppendQualityVerdict(StringBuilder md, List<(string Body, JsonNode Card)> cards)
    {
        if (!cards.Any(c => c.Card["quality"] is not null)) return;

        md.AppendLine().AppendLine("## Quality verdict (proposed thresholds)").AppendLine();
        md.AppendLine("A split can pass every gate above and still be a mould nobody would cast in. This is the other question: is the");
        md.AppendLine("land round the cavity wide enough, is the line clean, is the mating face smooth, did the cut leave anything thin.");
        md.AppendLine("It is asked of the finished halves of the two parting meshes the app would use. The land comes first because it");
        md.AppendLine("is what makes a mould look thin: it is the mould's own wall seen across the mating face, so it is set by the wall");
        md.AppendLine("the mould was built with, given beside it, and no parting mesh can widen it. The word is `clean` or the list of");
        md.AppendLine("what is wrong; a figure in **bold** is past its threshold. The thresholds are proposals and no gate reads them:");
        md.AppendLine(Invariant($"a land is narrow under {NarrowLandP10Mm:0.#} mm along a tenth of the line; a traced line is noisy past"));
        md.AppendLine(Invariant($"{NoisyWobbleRmsMm:0.##} mm RMS wobble or {NoisySharpPer100Mm:0.#} sharp turns per 100 mm; the line as cut is off the line past {StrayedMm:0.#} mm from the traced one;"));
        md.AppendLine(Invariant($"a half has a sharp lip if it meets its cavity at under 30° along more than {SharpLipPctOfEdge:0}% of that edge;"));
        md.AppendLine(Invariant($"a mating face is rough past {RoughP99Mm:0.##} mm at its worst hundredth or {RoughPatchRmsMm:0.##} mm RMS over its roughest 2 mm; a split has a thin flap with"));
        md.AppendLine(Invariant($"more than {ThinByCutMm2:0} mm² under 1 mm thick that the cut made; a line is curved if it lies more than {CurvedLineOffFlatRmsMm:0.#} mm (RMS)"));
        md.AppendLine("from the plane that fits it best, which is the shape of the body and of where the line was traced, so every");
        md.AppendLine("split through that line curves as much and only a different line would not; a");
        md.AppendLine(Invariant($"face is curved if it leaves the line's own range of heights by more than {CurvedOvershootMm:0.#} mm or lies more than {CurvedPastLineMm:0.#} mm (RMS)"));
        md.AppendLine("further from flat than its line does, which is bending the line did not ask for. Every figure is defined");
        md.AppendLine("under Quality below, and drawn in `<body>-halves.jpg` and `<body>-halves-detail.jpg`.").AppendLine();

        Row(md, "body", "sweep", "mould wall / base mm", "land: p10 / median mm (% of line under 2 mm)",
            "traced line: wobble RMS mm, sharp turns per 100 mm", "line as cut: wobble RMS mm, furthest off the traced mm",
            "lip under 30°, % of the worse half's edge",
            "mating face: p99 mm, roughest 2 mm patch RMS mm", "under 1 mm made by the cut, mm² (largest patch mm², its median mm)",
            "curving: line off flat RMS mm; face past the line: overshoot mm, off flat RMS face − line mm", "quality");
        Rule(md, 11);
        foreach (var (body, card) in cards)
            foreach (string sweep in QualitySweeps)
            {
                if (card["sweeps"]?[sweep] is not { } result) continue;

                var quality = result["quality"];
                if (Flag(quality, "measured") != true)
                {
                    Row(md, body, Short(sweep), Wall(card), "-", "-", "-", "-", "-", "-", "-", quality is null ? "-" : "not measured: " + Text(quality, "reason"));
                    continue;
                }

                var line = card["quality"]?["line"]?["all"];
                double wobble = Number(line, "wobbleRmsMm") ?? 0, sharp = Number(line, "sharpTurnsPer100Mm") ?? 0;
                double offFlat = (Number(quality, "curving", "faceOffFlatRmsMm") ?? 0) - (Number(quality, "curving", "lineOffFlatRmsMm") ?? 0);
                double overshoot = Number(quality, "curving", "overshootMm") ?? 0;
                var patch = LargestPatch(quality);

                Row(md, body, Short(sweep), Wall(card),
                    $"{Mark(Least(quality, "land", "p10Mm"), "0.0", Least(quality, "land", "p10Mm") < NarrowLandP10Mm)} / {Least(quality, "land", "medianMm").ToString("0.0", CultureInfo.InvariantCulture)} ({Worst(quality, "land", "pctOfLineUnder2Mm").ToString("0.#", CultureInfo.InvariantCulture)})",
                    $"{Mark(wobble, "0.00", wobble > NoisyWobbleRmsMm)}, {Mark(sharp, "0.0", sharp > NoisySharpPer100Mm)}",
                    $"{Worst(quality, "cavityEdge", "wobbleRmsMm").ToString("0.00", CultureInfo.InvariantCulture)}, {Mark(Worst(quality, "cavityEdge", "offTracedMaxMm"), "0.0", Worst(quality, "cavityEdge", "offTracedMaxMm") > StrayedMm)}",
                    Mark(Worst(quality, "cavityEdge", "pctOfEdgeLipUnder30Deg"), "0", Worst(quality, "cavityEdge", "pctOfEdgeLipUnder30Deg") > SharpLipPctOfEdge),
                    $"{Mark(Worst(quality, "roughness", "p99Mm"), "0.00", Worst(quality, "roughness", "p99Mm") > RoughP99Mm)}, {Mark(Worst(quality, "roughness", "roughestLocalRmsMm"), "0.00", Worst(quality, "roughness", "roughestLocalRmsMm") > RoughPatchRmsMm)}",
                    $"{Mark(Sum(quality, "thin", "under1BySplitMm2"), "0", Sum(quality, "thin", "under1BySplitMm2") > ThinByCutMm2)}" +
                        (patch is null ? "" : $" ({F0(patch, "areaMm2")}, {F2(patch, "medianMm")})"),
                    $"{Mark(Number(quality, "curving", "lineOffFlatRmsMm") ?? 0, "0.0", (Number(quality, "curving", "lineOffFlatRmsMm") ?? 0) > CurvedLineOffFlatRmsMm)}; {Mark(overshoot, "0.0", overshoot > CurvedOvershootMm)}, {Mark(offFlat, "0.0", offFlat > CurvedPastLineMm)}",
                    JudgeQuality(card, result).Word);
            }
    }

    /// <summary>The definitions, and every figure behind the verdict.</summary>
    private static void AppendQuality(StringBuilder md, List<(string Body, JsonNode Card)> cards)
    {
        if (!cards.Any(c => c.Card["quality"] is not null)) return;

        md.AppendLine().AppendLine("## Quality").AppendLine();
        md.AppendLine("What each figure is. All of it is measured on the finished halves, not on the parting mesh, so it is what a");
        md.AppendLine("person holding the two halves would see. A half's faces are sorted four ways: **mating face**, anything further");
        md.AppendLine("than 0.01 mm from the uncut mould's surface, so made by the cut; **cavity**, a face lying on a face of the uncut");
        md.AppendLine("mould whose three corners are within 1 mm of the body; **outer wall**, a face of the uncut mould within 1 mm of");
        md.AppendLine("the mould's shell and facing the way the shell does there (the shell is the mould before the body and its pouring");
        md.AppendLine("and vent channels were taken out, built again from the fixture's mould definition); **channel**, the rest.");
        md.AppendLine("Samples are spread evenly over the faces, one every 0.25 mm² on the mating face and one every 1 mm² elsewhere, so");
        md.AppendLine("every area below is a count of samples and good to about that grain.").AppendLine();

        md.AppendLine("- **Line noise.** The line is walked in 0.5 mm steps and low-passed along its own length with a Gaussian of");
        md.AppendLine("  σ = 2.5 mm, which takes out anything shorter than about 10 mm and leaves the shape. *Wobble* is how far each");
        md.AppendLine("  step lies from the smoothed line: RMS, 95th percentile, furthest. An honest corner of the body costs under a");
        md.AppendLine("  millimetre once and nothing along the rest, so it moves the furthest figure and hardly the RMS. A *sharp turn*");
        md.AppendLine("  is a place where two 2 mm chords either side of a point meet at more than 20°, counted once a peak and given");
        md.AppendLine("  per 100 mm of line. *Zigzag* is turning that is undone again within 10 mm, in degrees per 100 mm: the sum of the");
        md.AppendLine("  turn angles in each 10 mm window less the turn the window makes as a whole. A smooth bend scores none however");
        md.AppendLine("  tight; a line stepping from side to side scores all of it. *Turning* is the plain sum, for scale.");
        md.AppendLine("- **Line as cut.** The same figures for the edge where the mating face meets the cavity, which is the parting line");
        md.AppendLine("  the mould really has, and how far that edge lies from the traced line. Pieces of edge shorter than 10 mm are");
        md.AppendLine("  counted as fragments and left out of the noise. The *lip angle* is the angle the half's own material makes");
        md.AppendLine("  along that edge, between its mating face and its cavity, by length of edge: 90° is a square shoulder, a few");
        md.AppendLine("  degrees is a feather that will not print and will not last. The two halves' angles at one place add to about");
        md.AppendLine("  a half turn, so a sharp lip on one half means the line sits off the body's outline as the cut sees it.");
        md.AppendLine("- **Roughness.** Each sample of the mating face is compared with a smooth surface fitted to the samples round it:");
        md.AppendLine("  a quadric, weighted by a Gaussian of σ = 1.5 mm out to 3.75 mm, the sample itself left out. The departure is");
        md.AppendLine("  measured square to the fitted surface: RMS, 99th percentile, furthest. Ripples, steps and creases shorter than a");
        md.AppendLine("  few millimetres show; a face that is smooth but curved does not. *Roughest patch* is the largest RMS over any");
        md.AppendLine("  2 mm of face. *Along the axis* is the same departure measured up and down the parting axis instead.");
        md.AppendLine("- **Thin parts.** From every sample a ray goes straight into the half to the next face of the same half. A sample");
        md.AppendLine("  is thin if that is under 1 mm (or 2 mm) and the face it reaches is back to back with the one it left, within");
        md.AppendLine("  60°, so the inside of a square edge does not count. It is *made by the cut* if either end of the ray is on the");
        md.AppendLine("  mating face, and it is sorted by what the mating face is thin against: the *cavity* (a lip along the parting");
        md.AppendLine("  line, where the mating face meets the body's skin at a shallow angle), the *outer wall* (a feather where the");
        md.AppendLine("  mating face runs out of the mould, or a sheet where it runs along close under the mould's top or base, which is");
        md.AppendLine("  the mould's wall again), a *channel*, or *more mating face* (a flap between two sheets of the cut). The same is");
        md.AppendLine("  done to the uncut mould, which is the thinness the mould had before anybody split it.");
        md.AppendLine("  Thin samples made by the cut within 1.5 mm of one another are one patch; patches under 2 mm² are dropped; the");
        md.AppendLine("  largest is given with its median thickness and where it is.");
        md.AppendLine("- **Land.** From every millimetre of the traced line, the straight distance to the nearest edge where the patch of");
        md.AppendLine("  mating face it sits on meets the outer wall. This is the mould's own wall as the parting sees it: a mould is an");
        md.AppendLine("  outline grown by its wall and given a base and a top, so the land is about the wall where the line runs along");
        md.AppendLine("  the side of the body and about the base or the top where it runs over one end, and wider only where the mating");
        md.AppendLine("  face crosses it at a slant. A channel is not outer wall, so the land beside a channel is measured past it to");
        md.AppendLine("  the outside. *Enclosed* is line whose patch never reaches the outside (the web across a hole through the");
        md.AppendLine("  body); *off the face* is line with no mating face within 3 mm of it, which is what a channel's mouth leaves.");
        md.AppendLine("- **Curving.** *Overshoot* is how far the mating face rises above the line's highest point plus how far it dips");
        md.AppendLine("  below its lowest, along the parting axis: a face stretched across its line has no need to leave the line's own");
        md.AppendLine("  range. *Off flat* is the RMS distance from the one plane that fits best, for the face and for the line; the");
        md.AppendLine("  difference is bending the line did not ask for. *Bend* is how far the face turns between two places 10 mm");
        md.AppendLine("  apart, mean and 90th percentile over every such pair, the face's direction at a place being that of a plane");
        md.AppendLine("  fitted to everything of it within 5 mm so that roughness is not counted as bending; beside it, the line's mean");
        md.AppendLine("  change of climb over 10 mm, which is the bending the line forces on any face through it. None of these says");
        md.AppendLine("  whether a bend is in a place that matters: a face that is flat everywhere but folds once beside the cavity");
        md.AppendLine("  scores well. None tells a face that has to bend, because the body does, from one that need not: the line's own");
        md.AppendLine("  off-flat figure is the shape of the body and of where the line was traced, and the split inherits it.").AppendLine();

        md.AppendLine("### The traced line").AppendLine();
        Row(md, "body", "loop", "length mm", "wobble RMS / p95 / max mm", "worst wobble at", "sharp turns (per 100 mm)", "zigzag ° per 100 mm",
            "turning ° per 100 mm", "off flat RMS / max mm");
        Rule(md, 9);
        foreach (var (body, card) in cards)
        {
            if (card["quality"]?["line"] is not { } line) continue;

            var loops = line["perLoop"] as JsonArray ?? [];
            var flat = card["sweeps"]?["MouldLoft"]?["quality"]?["curving"] ?? card["sweeps"]?["HeightField"]?["quality"]?["curving"];
            var rows = loops.Select((loop, i) => (Name: i.ToString(CultureInfo.InvariantCulture), Loop: loop)).ToList();
            if (loops.Count != 1) rows.Add(("all", line["all"]));
            foreach (var (name, loop) in rows)
                Row(md, name == rows[0].Name ? body : "↳", name, F0(loop, "lengthMm"),
                    $"{F3(loop, "wobbleRmsMm")} / {F2(loop, "wobbleP95Mm")} / {F2(loop, "wobbleMaxMm")}", Place(loop?["wobbleMaxAt"]),
                    $"{Text(loop, "sharpTurns")} ({F1(loop, "sharpTurnsPer100Mm")})", F0(loop, "zigzagDegPer100Mm"), F0(loop, "turningDegPer100Mm"),
                    name == rows[^1].Name ? $"{F1(flat, "lineOffFlatRmsMm")} / {F1(flat, "lineOffFlatMaxMm")}" : "");
        }

        md.AppendLine().AppendLine("### The line as cut: the edge where the mating face meets the cavity").AppendLine();
        Row(md, "body", "sweep", "half", "length mm (pieces)", "fragments (mm)", "wobble RMS / p95 / max mm", "sharp turns per 100 mm", "zigzag ° per 100 mm",
            "off the traced line: mean / max mm", "furthest off at", "lip angle: p10 / median °", "% of edge with a lip under 30° / 45°");
        Rule(md, 12);
        Halves(cards, (body, sweep, half) =>
        {
            var edge = half["cavityEdge"];
            Row(md, body, Short(sweep), Text(half, "name"), $"{F0(edge, "lengthMm")} ({Text(edge, "chains")})",
                $"{Text(edge, "fragments")} ({F0(edge, "fragmentsMm")})",
                $"{F3(edge, "wobbleRmsMm")} / {F2(edge, "wobbleP95Mm")} / {F2(edge, "wobbleMaxMm")}", F1(edge, "sharpTurnsPer100Mm"),
                F0(edge, "zigzagDegPer100Mm"), $"{F2(edge, "offTracedMeanMm")} / {F1(edge, "offTracedMaxMm")}", Place(edge?["offTracedMaxAt"]),
                $"{F0(edge, "lipP10Deg")} / {F0(edge, "lipMedianDeg")}", $"{F0(edge, "pctOfEdgeLipUnder30Deg")} / {F0(edge, "pctOfEdgeLipUnder45Deg")}");
        });

        md.AppendLine().AppendLine("### Mating face roughness").AppendLine();
        Row(md, "body", "sweep", "half", "mating face mm²", "RMS / p99 / max mm", "along the axis: RMS / p99 mm", "roughest 2 mm patch RMS mm", "at", "% not measured");
        Rule(md, 9);
        Halves(cards, (body, sweep, half) =>
        {
            var rough = half["roughness"];
            Row(md, body, Short(sweep), Text(half, "name"), F0(half, "matingAreaMm2"),
                $"{F3(rough, "rmsMm")} / {F2(rough, "p99Mm")} / {F2(rough, "maxMm")}", $"{F3(rough, "alongAxisRmsMm")} / {F2(rough, "alongAxisP99Mm")}",
                F2(rough, "roughestLocalRmsMm"), Place(rough?["roughestAt"]), F1(rough, "unmeasuredPct"));
        });

        md.AppendLine().AppendLine("### Thin parts").AppendLine();
        md.AppendLine("The uncut mould's own row comes first for each body: what was thin before the split.").AppendLine();
        Row(md, "body", "sweep", "half", "skin mm²", "under 1 mm: mm² (%)", "of it made by the cut: mm² (%)",
            "that against cavity / outer wall / channel / more mating face mm²", "under 2 mm: mm² (%)", "of it made by the cut: mm² (%)",
            "patches the cut made", "largest: mm², median mm", "at");
        Rule(md, 12);
        foreach (var (body, card) in cards)
        {
            if (card["quality"]?["mould"] is { } own)
                Row(md, body, "uncut mould", "-", F0(own, "areaMm2"), $"{F1(own, "under1Mm2")} ({F2(own, "under1Pct")})", "-", "-",
                    $"{F1(own, "under2Mm2")} ({F2(own, "under2Pct")})", "-", "-", "-", "-");

            foreach (string sweep in QualitySweeps)
            {
                if (card["sweeps"]?[sweep]?["quality"]?["halves"] is not JsonArray halves) continue;

                foreach (var half in halves)
                {
                    var thin = half?["thin"];
                    var patch = thin?["worstPatchBySplit"];
                    Row(md, body, Short(sweep), Text(half, "name"), F0(half, "areaMm2"),
                        $"{F1(thin, "under1Mm2")} ({F2(thin, "under1Pct")})", $"{F1(thin, "under1BySplitMm2")} ({F2(thin, "under1BySplitPct")})",
                        $"{F0(thin, "under1BySplitAgainstCavityMm2")} / {F0(thin, "under1BySplitAgainstOuterWallMm2")} / {F0(thin, "under1BySplitAgainstChannelMm2")} / {F0(thin, "under1BySplitBetweenMatingFacesMm2")}",
                        $"{F1(thin, "under2Mm2")} ({F2(thin, "under2Pct")})", $"{F1(thin, "under2BySplitMm2")} ({F2(thin, "under2BySplitPct")})",
                        Text(thin, "patchesBySplit"), patch is null ? "-" : $"{F1(patch, "areaMm2")}, {F2(patch, "medianMm")}", Place(patch?["at"]));
                }
            }
        }

        md.AppendLine().AppendLine("### Land: from the traced line to the outer wall, across the mating face").AppendLine();
        Row(md, "body", "sweep", "half", "least mm", "at", "p10 mm", "median mm", "% of line under 1 mm", "% under 2 mm", "% enclosed", "% off the face");
        Rule(md, 11);
        Halves(cards, (body, sweep, half) =>
        {
            var land = half["land"];
            Row(md, body, Short(sweep), Text(half, "name"), F2(land, "minMm"), Place(land?["minAt"]), F1(land, "p10Mm"), F1(land, "medianMm"),
                F1(land, "pctOfLineUnder1Mm"), F1(land, "pctOfLineUnder2Mm"), F1(land, "pctOfLineEnclosed"), F1(land, "pctOfLineOffTheFace"));
        });

        md.AppendLine().AppendLine("### Curving: the mating face against its line").AppendLine();
        Row(md, "body", "sweep", "height range along the axis: face mm (line mm)", "overshoot mm", "off flat RMS / max: face mm", "line mm", "face − line RMS mm",
            "bend ° over 10 mm: face mean / p90 (line's climb)");
        Rule(md, 8);
        foreach (var (body, card) in cards)
            foreach (string sweep in QualitySweeps)
            {
                if (card["sweeps"]?[sweep]?["quality"]?["curving"] is not { } curving) continue;

                double past = (Number(curving, "faceOffFlatRmsMm") ?? 0) - (Number(curving, "lineOffFlatRmsMm") ?? 0);
                Row(md, body, Short(sweep), $"{F1(curving, "faceHeightRangeMm")} ({F1(curving, "lineHeightRangeMm")})", F1(curving, "overshootMm"),
                    $"{F1(curving, "faceOffFlatRmsMm")} / {F1(curving, "faceOffFlatMaxMm")}", $"{F1(curving, "lineOffFlatRmsMm")} / {F1(curving, "lineOffFlatMaxMm")}",
                    past.ToString("0.#", CultureInfo.InvariantCulture), $"{F1(curving, "faceBendDegPer10Mm")} / {F1(curving, "faceBendP90DegPer10Mm")} ({F1(curving, "lineBendDegPer10Mm")})");
            }

        md.AppendLine().AppendLine("### What the quality measures cost, ms").AppendLine();
        Row(md, ["body", "line and uncut mould", .. QualitySweeps.Select(sweep => Short(sweep) + " halves")]);
        Rule(md, 2 + QualitySweeps.Length);
        foreach (var (body, card) in cards)
            Row(md, [body, Text(card["quality"], "ms"), .. QualitySweeps.Select(sweep => Text(card["sweeps"]?[sweep]?["quality"], "ms"))]);
    }

    // ==================================================================== two runs

    /// <summary>
    /// The quality figures of two runs side by side. Kept apart from the gates' comparison and counted
    /// on its own, so the line that says how many gate cells moved still means what it did.
    /// </summary>
    private static void AppendQualityComparison(StringBuilder md, Dictionary<string, JsonNode> before, List<(string Body, JsonNode Card)> after)
    {
        if (!after.Any(c => c.Card["quality"] is not null)) return;

        int better = 0, worse = 0;
        md.AppendLine().AppendLine("## Quality").AppendLine();
        md.AppendLine("Two halves are given as their worse one, except the thin area, which is the two added. A change under a");
        md.AppendLine("twentieth of the figure, or under 0.005, is left as noise. Land is the one column where more is better.").AppendLine();
        Row(md, "body", "sweep", "quality", "mould wall / base mm", "land p10 mm", "land median mm", "% of line with land under 2 mm",
            "line wobble RMS mm", "sharp turns per 100 mm", "zigzag ° per 100 mm", "as cut: wobble RMS mm", "off the traced max mm", "lip under 30° % of edge",
            "face p99 mm", "roughest patch mm", "under 1 mm by the cut mm²", "under 2 mm by the cut mm²",
            "overshoot mm", "off flat face − line mm", "face bend ° over 10 mm");
        Rule(md, 20);
        foreach (var (body, card) in after)
        {
            before.TryGetValue(body, out var old);
            foreach (string sweep in QualitySweeps)
            {
                var now = card["sweeps"]?[sweep];
                var was = old?["sweeps"]?[sweep];
                if (now?["quality"] is null && was?["quality"] is null) continue;

                var nowLine = card["quality"]?["line"]?["all"];
                var wasLine = old?["quality"]?["line"]?["all"];
                string Line(string key) => Fine(Number(wasLine, key), Number(nowLine, key), false, ref better, ref worse);
                string Halved(Func<JsonNode?, double> read, bool moreIsBetter = false) =>
                    Fine(Measured(was) ? read(was!["quality"]) : null, Measured(now) ? read(now!["quality"]) : null, moreIsBetter, ref better, ref worse);
                static double PastLine(JsonNode? q) => (Number(q, "curving", "faceOffFlatRmsMm") ?? 0) - (Number(q, "curving", "lineOffFlatRmsMm") ?? 0);

                Row(md, body, Short(sweep), Changed(JudgeQuality(old, was).Word, JudgeQuality(card, now).Word),
                    Changed(Wall(old), Wall(card)),
                    Halved(q => Least(q, "land", "p10Mm"), moreIsBetter: true), Halved(q => Least(q, "land", "medianMm"), moreIsBetter: true),
                    Halved(q => Worst(q, "land", "pctOfLineUnder2Mm")),
                    Line("wobbleRmsMm"), Line("sharpTurnsPer100Mm"), Line("zigzagDegPer100Mm"),
                    Halved(q => Worst(q, "cavityEdge", "wobbleRmsMm")), Halved(q => Worst(q, "cavityEdge", "offTracedMaxMm")),
                    Halved(q => Worst(q, "cavityEdge", "pctOfEdgeLipUnder30Deg")),
                    Halved(q => Worst(q, "roughness", "p99Mm")), Halved(q => Worst(q, "roughness", "roughestLocalRmsMm")),
                    Halved(q => Sum(q, "thin", "under1BySplitMm2")), Halved(q => Sum(q, "thin", "under2BySplitMm2")),
                    Halved(q => Number(q, "curving", "overshootMm") ?? 0), Halved(PastLine),
                    Halved(q => Number(q, "curving", "faceBendDegPer10Mm") ?? 0));
            }
        }

        md.AppendLine().AppendLine($"Quality: {better} cell(s) better, {worse} worse.");
    }

    // ==================================================================== helpers

    private static bool Measured(JsonNode? sweep) => Flag(sweep?["quality"], "measured") == true;

    /// <summary>The wall and base this body's mould was built with, marked when it is not the saved mould.</summary>
    private static string Wall(JsonNode? card)
    {
        var mould = card?["mould"];
        return mould is null ? "-" : $"{F2(mould["built"], "wallMm")} / {F2(mould["built"], "baseMm")}{(Flag(mould, "rebuilt") == true ? " (rebuilt)" : "")}";
    }

    private static IEnumerable<double> OfHalves(JsonNode? quality, string group, string key) =>
        quality?["halves"] is JsonArray halves
            ? halves.Select(half => Number(half?[group], key)).Where(v => v is { } n && double.IsFinite(n)).Select(v => v!.Value)
            : [];

    /// <summary>The larger of the two halves' figures.</summary>
    private static double Worst(JsonNode? quality, string group, string key) => OfHalves(quality, group, key).DefaultIfEmpty(0.0).Max();

    /// <summary>The smaller of the two halves' figures, for the ones where less is worse.</summary>
    private static double Least(JsonNode? quality, string group, string key) => OfHalves(quality, group, key).DefaultIfEmpty(double.PositiveInfinity).Min();

    private static double Sum(JsonNode? quality, string group, string key) => OfHalves(quality, group, key).Sum();

    private static JsonNode? LargestPatch(JsonNode? quality) =>
        quality?["halves"] is JsonArray halves
            ? halves.Select(half => half?["thin"]?["worstPatchBySplit"]).Where(p => p is not null).OrderByDescending(p => Number(p, "areaMm2") ?? 0).FirstOrDefault()
            : null;

    private static void Halves(List<(string Body, JsonNode Card)> cards, Action<string, string, JsonNode> visit)
    {
        foreach (var (body, card) in cards)
            foreach (string sweep in QualitySweeps)
                if (card["sweeps"]?[sweep]?["quality"]?["halves"] is JsonArray halves)
                    foreach (var half in halves)
                        if (half is not null) visit(body, sweep, half);
    }

    private static string Place(JsonNode? at) =>
        at is JsonArray { Count: 3 } p ? $"({p[0]}, {p[1]}, {p[2]})" : "-";

    private static string Mark(double value, string format, bool past)
    {
        string text = double.IsFinite(value) ? value.ToString(format, CultureInfo.InvariantCulture) : "-";
        return past ? $"**{text}**" : text;
    }

    private static string Invariant(FormattableString text) => FormattableString.Invariant(text);

    /// <summary>
    /// A before and after for figures that are fractions of a millimetre, where the tenth of a unit the
    /// gates' comparison calls noise would hide every change worth seeing.
    /// </summary>
    private static string Fine(double? before, double? after, bool moreIsBetter, ref int better, ref int worse)
    {
        static string Show(double value) => !double.IsFinite(value) ? "-"
            : Math.Abs(value) >= 100 ? value.ToString("0", CultureInfo.InvariantCulture)
            : Math.Abs(value) >= 10 ? value.ToString("0.#", CultureInfo.InvariantCulture)
            : value.ToString("0.##", CultureInfo.InvariantCulture);

        if (after is not { } now || !double.IsFinite(now)) return before is { } gone && double.IsFinite(gone) ? $"{Show(gone)} → -" : "-";
        if (before is not { } was || !double.IsFinite(was)) return Show(now);
        if (Math.Abs(now - was) < Math.Max(0.005, 0.05 * Math.Max(Math.Abs(now), Math.Abs(was)))) return Show(now);

        bool good = moreIsBetter ? now > was : now < was;
        if (good) better++; else worse++;
        return $"{Show(was)} → {Show(now)} {(good ? "▼" : "▲")}";
    }
}
