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
    /// A land narrower than this share of the mould's longest side, along a tenth of the line, is
    /// narrow. The land is the mould's own wall, and a wall is thin or thick for the size of the mould
    /// it is on, so this is a proportion and a statement about the wall a mould should be built with
    /// more than about any split. A mould built with a wall of 5% of its body's longest side has a wall
    /// of about 4.5% of its own, and passes; one built at 3% does not. A placeholder until a wall has
    /// been chosen by eye from the wall ladder.
    /// </summary>
    public const double NarrowLandPctOfMould = 4.0;

    /// <summary>And whatever the size of the mould, a land under this is narrow: it is the app's own default wall.</summary>
    public const double NarrowLandP10Mm = 2.5;

    /// <summary>The land's threshold for a body file written before the mould's size was: millimetres alone.</summary>
    private const double NarrowLandOldP10Mm = 4.0;

    /// <summary>
    /// A half whose thinnest section is under this share of its own longest side is thin for its size.
    /// The same placeholder as the land's, asked of the whole half instead of the mating face.
    /// </summary>
    public const double ThinSectionPctOfSide = 4.0;

    /// <summary>A half that tips over at a smaller tilt than this, stood on the better of the mould's two flat ends, would tip.</summary>
    public const double UnsteadyTipDeg = 10.0;

    /// <summary>
    /// A half with this much of its exit curve in one stretch under 60° has a knife edge: where its
    /// mating face runs out of the mould it ends in a blade and not a shoulder. The angle is the one
    /// the track rebuilding the parting surface is working to: nothing of the curve under 60°.
    /// </summary>
    public const double KnifeEdgeStretchMm = 2.0;

    /// <summary>
    /// A half whose thickness along the pull, where it is thinnest, is under this share of the wall
    /// the mould was built with has a thin end. The same track's other target.
    /// </summary>
    public const double ThinEndOfWall = 0.8;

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
        if (Least(quality, "section", "thinnestPctOfLongestSide") < ThinSectionPctOfSide) faults.Add("thin for its size");
        if (NarrowLand(card, quality)) faults.Add("narrow land");
        if (NoFlatEnd(quality) || Least(quality, "standUp", "tippingDeg") < UnsteadyTipDeg) faults.Add("would tip");

        var line = card?["quality"]?["line"]?["all"];
        if ((Number(line, "wobbleRmsMm") ?? 0) > NoisyWobbleRmsMm || (Number(line, "sharpTurnsPer100Mm") ?? 0) > NoisySharpPer100Mm)
            faults.Add("noisy line");
        if (Worst(quality, "cavityEdge", "offTracedMaxMm") > StrayedMm) faults.Add("off the line");
        if (Worst(quality, "cavityEdge", "pctOfEdgeLipUnder30Deg") > SharpLipPctOfEdge) faults.Add("sharp lip");
        if (Worst(quality, "roughness", "p99Mm") > RoughP99Mm || Worst(quality, "roughness", "roughestLocalRmsMm") > RoughPatchRmsMm)
            faults.Add("rough");
        if (Sum(quality, "thin", "under1BySplitMm2") > ThinByCutMm2) faults.Add("thin flap");
        if (Sum(quality, "holes", "count") > 0) faults.Add("hole");
        if (KnifeStretch(quality) >= KnifeEdgeStretchMm) faults.Add("knife edge");
        if (Least(quality, "thinEnd", "leastInWalls") < ThinEndOfWall) faults.Add("thin end");
        if ((Number(quality, "curving", "lineOffFlatRmsMm") ?? 0) > CurvedLineOffFlatRmsMm) faults.Add("curved line");
        if ((Number(quality, "curving", "overshootMm") ?? 0) > CurvedOvershootMm
            || (Number(quality, "curving", "faceOffFlatRmsMm") ?? 0) - (Number(quality, "curving", "lineOffFlatRmsMm") ?? 0) > CurvedPastLineMm)
            faults.Add("curved face");

        return new Quality(faults, true);
    }

    /// <summary>The land along the narrowest tenth of the line as a share of the mould's longest side, if the mould's size was written.</summary>
    private static double? LandPct(JsonNode? card, JsonNode? quality) =>
        Number(card?["mould"], "mouldLongestSideMm") is { } side && side > 0.0 && double.IsFinite(Least(quality, "land", "p10Mm"))
            ? 100.0 * Least(quality, "land", "p10Mm") / side
            : null;

    private static bool NarrowLand(JsonNode? card, JsonNode? quality)
    {
        double p10 = Least(quality, "land", "p10Mm");
        return LandPct(card, quality) is { } pct ? pct < NarrowLandPctOfMould || p10 < NarrowLandP10Mm : p10 < NarrowLandOldP10Mm;
    }

    /// <summary>Whether either half has nothing flat on either end of the mould to stand on.</summary>
    private static bool NoFlatEnd(JsonNode? quality) =>
        quality?["halves"] is JsonArray halves && halves.Any(half => Flag(half?["standUp"], "standsOnAFlatEnd") == false);

    // ==================================================================== one run

    /// <summary>
    /// What the moulds of this run were built with, at the head of the summary: the wall is the land
    /// round every cavity, and a run on rebuilt moulds must not be read as one on the saved ones.
    /// </summary>
    private static void AppendMoulds(StringBuilder md, List<(string Body, JsonNode Card)> cards)
    {
        static string Offsets(JsonNode? offsets) =>
            offsets is null ? "not recorded" : $"wall {F2(offsets, "wallMm")} mm, base {F2(offsets, "baseMm")} mm, top {F2(offsets, "topMm")} mm";

        // What was asked of the run, which is one thing for every body of it even where the
        // millimetres it comes to differ from body to body.
        static string Of(JsonNode card)
        {
            var mould = card["mould"];
            if (mould is null) return "not recorded";
            if (Flag(mould, "rebuilt") != true) return $"as saved in the fixture, {Offsets(mould["built"])}";

            string asked = Text(mould, "asked");
            string plus = Number(mould, "plusMmAsked") is { } more && more > 0.0 ? Invariant($" and {more:0.##} mm more") : "";
            return Number(mould, "percentAsked") is { } percent
                ? Invariant($"rebuilt for this run with a wall, base and top of {percent:0.##}% of the longest side of the body each is built round{plus}, and never under {2.5:0.#} mm (FABOLUS_SCORECARD_WALL={asked}); the fixture holds {Offsets(mould["saved"])}")
                : $"rebuilt for this run at {Offsets(mould["built"])} (FABOLUS_SCORECARD_WALL={(asked == "-" ? "set" : asked)}); the fixture holds {Offsets(mould["saved"])}";
        }

        var said = cards.Select(c => (c.Body, Text: Of(c.Card))).ToList();
        if (said.All(s => s.Text == "not recorded")) return;

        md.AppendLine();
        if (said.Select(s => s.Text).Distinct().Count() == 1)
        {
            md.AppendLine($"**Moulds: {said[0].Text}.** The wall is the land round the cavity; see Quality.");
        }
        else
        {
            md.AppendLine("**Moulds differ between the bodies of this folder, so it holds more than one run:**").AppendLine();
            foreach (var (body, text) in said) md.AppendLine($"- {body}: {text}");
        }

        if (!cards.Any(c => c.Card["mould"]?["mouldLongestSideMm"] is not null)) return;

        // A wall is thin or thick for the size of what it is on, so each is given as a share as well.
        static string Size(JsonNode? size) => size is JsonArray { Count: 3 } v ? $"{v[0]} × {v[1]} × {v[2]}" : "-";

        md.AppendLine();
        Row(md, "body", "body, mm", "mould, mm", "wall mm", "base / top mm", "wall, % of the body's longest side", "wall, % of the mould's longest side");
        Rule(md, 7);
        foreach (var (body, card) in cards)
        {
            var mould = card["mould"];
            if (mould is null) continue;

            Row(md, body, Size(mould["bodySizeMm"]), Size(mould["mouldSizeMm"]), F2(mould["built"], "wallMm"),
                $"{F2(mould["built"], "baseMm")} / {F2(mould["built"], "topMm")}",
                F1(mould, "wallPctOfBodyLongestSide"), F1(mould, "wallPctOfMouldLongestSide"));
        }

        // A rebuilt mould in more than one part: said here because no picture shows it. A part well
        // inside the mould on every side is the cavity, closed in by a top its channels do not reach
        // through.
        static bool Inside(JsonNode? part, JsonNode? against)
        {
            if (part?["boundsMin"] is not JsonArray { Count: 3 } low || part["boundsMax"] is not JsonArray { Count: 3 } high) return false;
            if (against?["rebuiltBoundsMin"] is not JsonArray { Count: 3 } least || against["rebuiltBoundsMax"] is not JsonArray { Count: 3 } most) return false;

            for (int axis = 0; axis < 3; axis++)
            {
                if (low[axis]!.GetValue<double>() - least[axis]!.GetValue<double>() < 0.5) return false;
                if (most[axis]!.GetValue<double>() - high[axis]!.GetValue<double>() < 0.5) return false;
            }

            return true;
        }

        var sealedIn = new List<string>();
        var inParts = new List<string>();
        foreach (var (body, card) in cards)
        {
            var against = card["mould"]?["againstSaved"];
            if (against?["rebuiltPartsBeyondTheFirst"] is not JsonArray { Count: > 0 } more) continue;

            if (more.Count == 1 && Inside(more[0], against))
            {
                double below = against!["rebuiltBoundsMax"]![2]!.GetValue<double>() - more[0]!["boundsMax"]![2]!.GetValue<double>();
                sealedIn.Add(Invariant($"{body} ({below:0.#} mm)"));
            }
            else
            {
                inParts.Add($"{body} ({more.Count + 1} parts)");
            }
        }

        if (sealedIn.Count > 0)
        {
            md.AppendLine();
            md.AppendLine(
                $"**The cavity is closed inside the rebuilt mould on {sealedIn.Count} of {cards.Count}: {string.Join(", ", sealedIn)}.** " +
                "The mould is two parts, its outside and its cavity, with nothing joining them: its air channels end that far below its top.");
        }

        // The channels of a mould built at other offsets are carried up with its top, as the app does.
        var carried = cards.Where(c => Flag(c.Card["mould"]?["channels"], "carriedUpToTheNewTop") == true).ToList();
        if (carried.Count > 0)
        {
            double above = Number(carried[0].Card["mould"]!["channels"]!, "endAboveTheTopMm") ?? double.NaN;
            md.AppendLine();
            md.AppendLine(Invariant(
                $"Air channels: on {carried.Count} of {cards.Count} the fixture's channels were carried up to end {above:0.#} mm above the rebuilt mould, as the app's mould view does when the wall is changed. Saved and built lengths are under `mould.channels` in the body's file."));
        }

        if (inParts.Count > 0)
        {
            md.AppendLine();
            md.AppendLine($"**The rebuilt mould is in more than one part on: {string.Join(", ", inParts)}.** See `mould.againstSaved` in the body's file.");
        }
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
        md.AppendLine("what is wrong; a figure in **bold** is past its threshold. The thresholds are proposals and no gate reads them.");
        md.AppendLine("Thin is a proportion: a wall is thin or thick for the size of the piece it is on, so the three figures that say");
        md.AppendLine("whether a mould looks thin are given against a longest side, with the millimetres beside them.");
        md.AppendLine(Invariant($"A half is thin for its size if its thinnest section is under {ThinSectionPctOfSide:0.#}% of its own longest side; a land is narrow"));
        md.AppendLine(Invariant($"under {NarrowLandPctOfMould:0.#}% of the mould's longest side along a tenth of the line, or under {NarrowLandP10Mm:0.#} mm whatever the size; a half would"));
        md.AppendLine(Invariant($"tip if, stood on the better of the mould's two flat ends, it falls over at a tilt of under {UnsteadyTipDeg:0}°, or has nothing"));
        md.AppendLine("flat to stand on. Those three numbers are placeholders until a wall has been chosen from the wall ladder. A traced line is noisy past");
        md.AppendLine(Invariant($"{NoisyWobbleRmsMm:0.##} mm RMS wobble or {NoisySharpPer100Mm:0.#} sharp turns per 100 mm; the line as cut is off the line past {StrayedMm:0.#} mm from the traced one;"));
        md.AppendLine(Invariant($"a half has a sharp lip if it meets its cavity at under 30° along more than {SharpLipPctOfEdge:0}% of that edge;"));
        md.AppendLine(Invariant($"a mating face is rough past {RoughP99Mm:0.##} mm at its worst hundredth or {RoughPatchRmsMm:0.##} mm RMS over its roughest 2 mm; a split has a thin flap with"));
        md.AppendLine(Invariant($"more than {ThinByCutMm2:0} mm² under 1 mm thick that the cut made, and a hole if the mating face of either half has any"));
        md.AppendLine("ring of edge beside its rim and its cavity that the mould's own channels do not account for; a half has a knife");
        md.AppendLine(Invariant($"edge if, where its mating face runs out of the mould, {KnifeEdgeStretchMm:0.#} mm or more of that edge in one stretch is under 60° inside"));
        md.AppendLine(Invariant($"the half, and a thin end if along the pull it is anywhere under {ThinEndOfWall:0.#} of the mould's wall thick behind its cavity, which"));
        md.AppendLine("no wall cures: both come of the halves pulling apart at a slant to the way the mould was carried up;");
        md.AppendLine(Invariant($"a line is curved if it lies more than {CurvedLineOffFlatRmsMm:0.#} mm (RMS)"));
        md.AppendLine("from the plane that fits it best, which is the shape of the body and of where the line was traced, so every");
        md.AppendLine("split through that line curves as much and only a different line would not; a");
        md.AppendLine(Invariant($"face is curved if it leaves the line's own range of heights by more than {CurvedOvershootMm:0.#} mm or lies more than {CurvedPastLineMm:0.#} mm (RMS)"));
        md.AppendLine("further from flat than its line does, which is bending the line did not ask for. Every figure is defined");
        md.AppendLine("under Quality below, and drawn in `<body>-halves.jpg`, `<body>-standing.jpg` and `<body>-halves-detail.jpg`.").AppendLine();

        Row(md, "body", "sweep", "mould wall / base mm (wall as % of the mould's longest side)",
            "thinnest section of the thinner half: % of its longest side (mm)",
            "land: p10 as % of the mould's longest side; p10 / median mm (% of line under 2 mm)",
            "standing, the worse half: tips at ° (height ÷ narrowest footprint)",
            "traced line: wobble RMS mm, sharp turns per 100 mm", "line as cut: wobble RMS mm, furthest off the traced mm",
            "lip under 30°, % of the worse half's edge",
            "mating face: p99 mm, roughest 2 mm patch RMS mm", "under 1 mm made by the cut, mm² (largest patch mm², its median mm)",
            "holes through the mating face (nearest to the cavity mm)",
            "knife edge, the worse half: sharpest °; under 60° mm (% of the exit curve); under 45° mm",
            "thin end, upper / lower: of the wall (mm); pull off square °",
            "curving: line off flat RMS mm; face past the line: overshoot mm, off flat RMS face − line mm", "quality");
        Rule(md, 16);
        foreach (var (body, card) in cards)
            foreach (string sweep in QualitySweeps)
            {
                if (card["sweeps"]?[sweep] is not { } result) continue;

                var quality = result["quality"];
                if (Flag(quality, "measured") != true)
                {
                    Row(md, body, Short(sweep), Wall(card), "-", "-", "-", "-", "-", "-", "-", "-", "-", "-", "-", "-", quality is null ? "-" : "not measured: " + Text(quality, "reason"));
                    continue;
                }

                var line = card["quality"]?["line"]?["all"];
                double wobble = Number(line, "wobbleRmsMm") ?? 0, sharp = Number(line, "sharpTurnsPer100Mm") ?? 0;
                double offFlat = (Number(quality, "curving", "faceOffFlatRmsMm") ?? 0) - (Number(quality, "curving", "lineOffFlatRmsMm") ?? 0);
                double overshoot = Number(quality, "curving", "overshootMm") ?? 0;
                var patch = LargestPatch(quality);

                Row(md, body, Short(sweep), Wall(card),
                    Thinnest(quality),
                    $"{Mark(LandPct(card, quality) ?? double.NaN, "0.0", NarrowLand(card, quality))}; {Least(quality, "land", "p10Mm").ToString("0.0", CultureInfo.InvariantCulture)} / {Least(quality, "land", "medianMm").ToString("0.0", CultureInfo.InvariantCulture)} ({Worst(quality, "land", "pctOfLineUnder2Mm").ToString("0.#", CultureInfo.InvariantCulture)})",
                    Standing(quality),
                    $"{Mark(wobble, "0.00", wobble > NoisyWobbleRmsMm)}, {Mark(sharp, "0.0", sharp > NoisySharpPer100Mm)}",
                    $"{Worst(quality, "cavityEdge", "wobbleRmsMm").ToString("0.00", CultureInfo.InvariantCulture)}, {Mark(Worst(quality, "cavityEdge", "offTracedMaxMm"), "0.0", Worst(quality, "cavityEdge", "offTracedMaxMm") > StrayedMm)}",
                    Mark(Worst(quality, "cavityEdge", "pctOfEdgeLipUnder30Deg"), "0", Worst(quality, "cavityEdge", "pctOfEdgeLipUnder30Deg") > SharpLipPctOfEdge),
                    $"{Mark(Worst(quality, "roughness", "p99Mm"), "0.00", Worst(quality, "roughness", "p99Mm") > RoughP99Mm)}, {Mark(Worst(quality, "roughness", "roughestLocalRmsMm"), "0.00", Worst(quality, "roughness", "roughestLocalRmsMm") > RoughPatchRmsMm)}",
                    $"{Mark(Sum(quality, "thin", "under1BySplitMm2"), "0", Sum(quality, "thin", "under1BySplitMm2") > ThinByCutMm2)}" +
                        (patch is null ? "" : $" ({F0(patch, "areaMm2")}, {F2(patch, "medianMm")})"),
                    Sum(quality, "holes", "count") > 0
                        ? $"**{Sum(quality, "holes", "count").ToString("0", CultureInfo.InvariantCulture)}** ({Least(quality, "holes", "nearestToCavityEdgeMm").ToString("0.0", CultureInfo.InvariantCulture)})"
                        : quality?["halves"]?[0]?["holes"] is null ? "-" : "0",
                    Knife(quality), ThinEnd(quality),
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
        md.AppendLine("than 0.01 mm from the uncut mould's surface or facing against it, so made by the cut; **cavity**, a face lying on a face of the uncut");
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
        md.AppendLine("- **Holes.** A patch of mating face has a rim, where it runs out of the mould, and an edge on the cavity. Any");
        md.AppendLine("  other closed ring of edge where it stops against the outer wall is a hole through the half: the cut came out");
        md.AppendLine("  through the far side of it. Counted, with the length of rim and how near the nearest comes to the cavity's");
        md.AppendLine("  edge, which is how much mould is left between the casting and the open air. A ring that is mostly channel is a");
        md.AppendLine("  channel coming up through the land; the mould was given that, and it is counted apart.");
        md.AppendLine("- **Land.** From every millimetre of the traced line, the straight distance to the nearest edge where the patch of");
        md.AppendLine("  mating face it sits on meets the outer wall. This is the mould's own wall as the parting sees it: a mould is an");
        md.AppendLine("  outline grown by its wall and given a base and a top, so the land is about the wall where the line runs along");
        md.AppendLine("  the side of the body and about the base or the top where it runs over one end, and wider only where the mating");
        md.AppendLine("  face crosses it at a slant. A channel is not outer wall, so the land beside a channel is measured past it to");
        md.AppendLine("  the outside. *Enclosed* is line whose patch never reaches the outside (the web across a hole through the");
        md.AppendLine("  body); *off the face* is line with no mating face within 3 mm of it, which is what a channel's mouth leaves.");
        md.AppendLine("- **Thin for its size.** A wall is thin or thick for the size of the piece it is part of: two millimetres is a");
        md.AppendLine("  tenth of a small mould's thickness and a hundredth of a large one's length. Three figures are proportions, each");
        md.AppendLine("  with its millimetres beside it. The *wall* the mould was built with, as a share of the mould's longest side (and");
        md.AppendLine("  of the body's, which is what `FABOLUS_SCORECARD_WALL=5%` sets; `1.5%+15` is 1.5% and 15 mm more). The *land*, as a share of the mould's longest");
        md.AppendLine("  side. And each half's *thinnest section* as a share of that half's own longest side: the thickness, measured as");
        md.AppendLine("  the thin parts are, that a twentieth of the half's wall by area is thinner than, with the middle of the largest");
        md.AppendLine("  stretch of wall at or under it. The very least thickness of a half is always a feather edge and says nothing");
        md.AppendLine("  of the piece; a twentieth is enough wall to be the thing a person sees. Beside it, the thickness half the wall");
        md.AppendLine("  is under.");
        md.AppendLine("- **Standing.** A mould is an outline carried straight up, so it has two flat ends: the planes of its least and");
        md.AppendLine("  greatest z. Each half is stood on each in turn. It rests on the part of its surface lying in that plane (within");
        md.AppendLine("  0.02 mm), and what holds it up is the convex hull of that part. The *tipping angle* is the least tilt, about any");
        md.AppendLine("  edge of the hull, that carries the half's centre of mass past that edge: the angle whose tangent is the");
        md.AppendLine("  distance from the centre of mass, seen from above, to the nearest edge of the hull, over the height of the");
        md.AppendLine("  centre of mass above the plane. Zero means it is past the edge already and falls on its own. *Slenderness* is");
        md.AppendLine("  the half's height above the plane over the narrowest width of the hull. A half is reported on the end it");
        md.AppendLine("  stands on better, and flagged if neither end gives it a square millimetre to stand on. Uniform density is");
        md.AppendLine("  assumed, and nothing is said of how the piece would be printed: a slicer can lay a half on its back, and a brim");
        md.AppendLine("  holds a slender print down. This is the half as an object on a bench.");
        md.AppendLine("- **Knife edges.** The mating face leaves the mould along a curve, the *exit curve*: where it meets the side");
        md.AppendLine("  wall, the top or the base (a channel is not counted). Along it each half has an edge, and the figure is the");
        md.AppendLine("  angle of that edge inside the half's own material: 90° is a square shoulder, 20° is a blade that will not");
        md.AppendLine("  print cleanly and will not last. It is taken at every piece of the curve between the outer face that piece is");
        md.AppendLine("  an edge of and the lie of the mating face beside it, which is the mating face's normal averaged by area over");
        md.AppendLine("  every face of it within 1.5 mm, so one sliver left by the cut does not set it. Given: the smallest angle a");
        md.AppendLine("  millimetre of the curve is at or under; the length under 30°, under 45° and under 60°, and as a share of the");
        md.AppendLine("  curve; how much of the length under 45° is on the side wall and how much on the top or base; and the longest");
        md.AppendLine("  single stretch under 45° and under 60°, with where each is. Pieces under an angle that share a corner are one stretch, and a stretch");
        md.AppendLine("  under 1 mm is not counted as one. A piece at 170° or more is no edge and is left out of the curve: it is a face");
        md.AppendLine("  of the outer wall the cut moved by more than a hundredth of a millimetre, lying flush with the wall beside it.");
        md.AppendLine("  The angle is of the edge itself. A half that tapers to a narrow flat, or to a point where three faces meet, can");
        md.AppendLine("  look as sharp as a blade and have no edge under 45°; the thin end, below, is what");
        md.AppendLine("  says that. The two halves' angles at one place add to a half turn, so a blade on one half is a blunt edge on the");
        md.AppendLine("  other at the same place. A thicker wall does not take a knife edge away: the angle is how the mating face lies");
        md.AppendLine("  against the outside where it meets it, and more wall is more of the same slant, so the blade is longer.");
        md.AppendLine("  The back of a feather lies within a hundredth of a millimetre of the mould's own face; it is told from that");
        md.AppendLine("  face by facing the other way, and counted as mating face.");
        md.AppendLine("- **Thin end.** A mould is its outline carried straight up z, with the cavity a wall's width inside it all");
        md.AppendLine("  round. *Pull off square* is the angle between the parting axis and the plane square to z: at 0° the halves");
        md.AppendLine("  pull apart sideways and the mating face stands upright in the block; at 20° it leans 20°, runs through the block");
        md.AppendLine("  at a slant, and each half is thick at one end and thin at the other. The *thin end* is how thick a half is");
        md.AppendLine("  along the pull where it is thinnest. The half is crossed by level lines that run the way the pull does as seen");
        md.AppendLine("  from above, one a millimetre or so across the width of the cavity it holds and from the mould's base to its");
        md.AppendLine("  top; on each, how much of the half the line passes through. A line that passes through the cavity measures the");
        md.AppendLine("  wall the mould has behind it, which no parting surface changes: it has a column of its own and is no part of the");
        md.AppendLine("  thin end. Of the lines that miss the cavity the least is given three times: a quarter of a");
        md.AppendLine("  millimetre inside the mould's top, the same inside its base, and anywhere between, which is where a half whose");
        md.AppendLine("  mating face runs out through its own side wall comes to nothing; each in millimetres and as a multiple of the");
        md.AppendLine("  wall the mould was built with. A half as thick as the wall behind its cavity that keeps that to both ends");
        md.AppendLine("  scores 1 or more; a mating face that stays square to a leaning pull beyond the line leaves about 1 less the");
        md.AppendLine("  tangent of the lean at one end; a half that does not reach an end scores 0 there. Only the width of the cavity");
        md.AppendLine("  is crossed: every half of a rounded mould narrows to nothing along the pull at its two sides, where its wall");
        md.AppendLine("  turns to meet the mating face square, and that is a corner and no thin end. A line thinner than both its");
        md.AppendLine("  neighbours across the width is taken as they are, and a line that meets a channel's bore is left out. *Mating");
        md.AppendLine("  face's lean there* is how the mating face stands within a wall and a half of the thinnest place: its lean from");
        md.AppendLine("  z, the middle one by area. 0° is a face that runs straight up the mould and would keep the whole wall; the pull's");
        md.AppendLine("  own lean is a face square to the pull; more is a face leaning further over than square, which is how a half");
        md.AppendLine("  comes to a point. Beside it, *thin end ÷ thick end by area*: the area the half has of the flat end of the mould");
        md.AppendLine("  it has less of, over the area it has of the other.");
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

        if (cards.Any(c => QualitySweeps.Any(sweep => c.Card["sweeps"]?[sweep]?["quality"]?["halves"]?[0]?["section"] is not null)))
        {
            md.AppendLine().AppendLine("### Thin for its size: each half's thinnest section against its own longest side").AppendLine();
            Row(md, "body", "sweep", "half", "half, mm", "longest side mm", "thinnest section mm", "% of the longest side", "at", "that stretch mm²",
                "half the wall is under mm", "% of the longest side", "land p10 mm", "% of the longest side");
            Rule(md, 13);
            Halves(cards, (body, sweep, half) =>
            {
                var section = half["section"];
                static string Size(JsonNode? size) => size is JsonArray { Count: 3 } v ? $"{v[0]} × {v[1]} × {v[2]}" : "-";
                double? side = Number(section, "longestSideMm"), land = Number(half["land"], "p10Mm");
                Row(md, body, Short(sweep), Text(half, "name"), Size(section?["sizeMm"]), F1(section, "longestSideMm"),
                    F2(section, "thinnestMm"), F1(section, "thinnestPctOfLongestSide"), Place(section?["thinnestAt"]), F0(section, "thinnestStretchMm2"),
                    F2(section, "medianMm"), F1(section, "medianPctOfLongestSide"), F1(half["land"], "p10Mm"),
                    side is > 0 && land is { } l ? (100.0 * l / side.Value).ToString("0.#", CultureInfo.InvariantCulture) : "-");
            });

            md.AppendLine().AppendLine("### Standing: each half on the mould's two flat ends").AppendLine();
            Row(md, "body", "sweep", "half", "stands better on", "tips at °", "height ÷ narrowest footprint", "height mm", "narrowest footprint mm",
                "base: contact mm², tips at °, slenderness", "top: contact mm², tips at °, slenderness", "centre of mass");
            Rule(md, 11);
            Halves(cards, (body, sweep, half) =>
            {
                var stand = half["standUp"];
                static string End(JsonNode? stand, string name)
                {
                    var end = (stand?["ends"] as JsonArray)?.FirstOrDefault(e => Text(e, "end") == name);
                    if (end is null) return "-";
                    return Flag(end, "flat") == true
                        ? $"{F0(end, "contactAreaMm2")}, {F1(end, "tippingDeg")}, {F1(end, "slenderness")}"
                        : $"{F1(end, "contactAreaMm2")}, nothing flat";
                }

                Row(md, body, Short(sweep), Text(half, "name"),
                    Flag(stand, "standsOnAFlatEnd") == true ? Text(stand, "betterEnd") : "**neither end**",
                    F1(stand, "tippingDeg"), F1(stand, "slenderness"), F1(stand, "heightMm"), F1(stand, "footprintNarrowestMm"),
                    End(stand, "base"), End(stand, "top"), Place(stand?["centreOfMass"]));
            });
        }

        if (cards.Any(c => QualitySweeps.Any(sweep => c.Card["sweeps"]?[sweep]?["quality"]?["halves"]?[0]?["holes"] is not null)))
        {
            md.AppendLine().AppendLine("### Holes through the mating face").AppendLine();
            Row(md, "body", "sweep", "half", "holes", "rim in all mm", "largest: rim mm", "at", "nearest to the cavity's edge mm", "at", "channels up through the land");
            Rule(md, 10);
            Halves(cards, (body, sweep, half) =>
            {
                var holes = half["holes"];
                Row(md, body, Short(sweep), Text(half, "name"), Text(holes, "count"), F1(holes, "perimeterMm"), F1(holes, "largestPerimeterMm"),
                    Place(holes?["largestAt"]), F2(holes, "nearestToCavityEdgeMm"), Place(holes?["nearestAt"]), Text(holes, "channelMouths"));
            });
        }

        if (cards.Any(c => QualitySweeps.Any(sweep => c.Card["sweeps"]?[sweep]?["quality"]?["halves"]?[0]?["exit"] is not null)))
        {
            md.AppendLine().AppendLine("### Knife edges: the edge each half has where its mating face leaves the mould").AppendLine();
            Row(md, "body", "sweep", "half", "exit curve mm", "sharpest ° (over 1 mm of it)", "median °", "under 30°: mm (%)", "under 45°: mm (%)",
                "under 60°: mm (%)", "under 45°: on the side wall / on the top or base mm", "stretches under 45°: number, longest mm", "at",
                "stretches under 60°: number, longest mm", "at");
            Rule(md, 14);
            Halves(cards, (body, sweep, half) =>
            {
                var exit = half["exit"];
                double longest = Number(exit, "longestUnder60Mm") ?? Number(exit, "longestUnder45Mm") ?? 0;
                Row(md, body, Short(sweep), Text(half, "name"), F0(exit, "lengthMm"), F0(exit, "smallestOver1MmDeg"), F0(exit, "medianDeg"),
                    $"{F1(exit, "under30Mm")} ({F1(exit, "under30Pct")})", $"{F1(exit, "under45Mm")} ({F1(exit, "under45Pct")})",
                    $"{F1(exit, "under60Mm")} ({F1(exit, "under60Pct")})",
                    $"{F1(exit, "under45OnSideWallMm")} / {F1(exit, "under45OnTopOrBaseMm")}",
                    $"{Text(exit, "stretchesUnder45")}, {F1(exit, "longestUnder45Mm")}", Place(exit?["longestUnder45At"]),
                    $"{Text(exit, "stretchesUnder60")}, {Mark(longest, "0.0", longest >= KnifeEdgeStretchMm)}", Place(exit?["longestUnder60At"]));
            });

            md.AppendLine().AppendLine("### Thin end: how thick each half is along the pull where it is thinnest").AppendLine();
            Row(md, "body", "sweep", "half", "pull off square °", "a face square to the pull would leave, of the wall", "wall mm", "thin end: of the wall (mm)", "where",
                "mating face's lean there °", "at the top: of the wall (mm; median across the width mm)", "at the base: of the wall (mm; median mm)", "between the ends: of the wall (mm)", "at",
                "the mould's own wall behind the cavity, along the pull: of the wall (mm)", "by area: thin end mm² ÷ thick end mm²");
            Rule(md, 15);
            foreach (var (body, card) in cards)
                foreach (string sweep in QualitySweeps)
                {
                    if (card["sweeps"]?[sweep]?["quality"] is not { } quality || quality["halves"] is not JsonArray halves) continue;

                    // On paper: a mating face that stays square to the pull beyond the line leaves the
                    // wall less the wall times the tangent of the lean at one end of each half.
                    double lean = Number(quality["wedge"], "pullOffSquareDeg") ?? double.NaN;
                    string square = double.IsFinite(lean) ? Math.Max(0.0, 1.0 - Math.Tan(lean * Math.PI / 180.0)).ToString("0.00", CultureInfo.InvariantCulture) : "-";
                    foreach (var half in halves)
                    {
                        var thin = half?["thinEnd"];
                        var stand = half?["standUp"];
                        double ratio = Number(stand, "thinEndOverThickEnd") ?? double.NaN;
                        string byArea = $"{Text(stand, "thinEnd")} {F0(stand, "thinEndAreaMm2")} ÷ {F0(stand, "thickEndAreaMm2")} = {(double.IsFinite(ratio) ? ratio.ToString("0.00", CultureInfo.InvariantCulture) : "-")}";
                        if (Flag(thin, "measured") != true)
                        {
                            Row(md, body, Short(sweep), Text(half, "name"), F1(quality["wedge"], "pullOffSquareDeg"), square, "-", thin is null ? "-" : "not measured: " + Text(thin, "reason"), "-", "-", "-", "-", "-", "-", "-", byArea);
                            continue;
                        }

                        double least = Number(thin, "leastInWalls") ?? double.NaN;
                        Row(md, body, Short(sweep), Text(half, "name"), F1(quality["wedge"], "pullOffSquareDeg"), square, F2(thin, "wallMm"),
                            $"{Mark(least, "0.00", least < ThinEndOfWall)} ({F1(thin, "leastMm")})", Text(thin, "leastIs"), F0(thin, "faceLeanAtThinEndDeg"),
                            $"{F2(thin, "topInWalls")} ({F1(thin, "topMm")}; {F1(thin, "topMedianMm")})", $"{F2(thin, "baseInWalls")} ({F1(thin, "baseMm")}; {F1(thin, "baseMedianMm")})",
                            $"{F2(thin, "betweenInWalls")} ({F1(thin, "betweenMm")})", Place(thin?["leastAt"]),
                            $"{F2(thin, "behindCavityInWalls")} ({F1(thin, "behindCavityMm")})", byArea);
                    }
                }
        }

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
        md.AppendLine("twentieth of the figure, or under 0.005, is left as noise. More is better for the land, the thinnest section,");
        md.AppendLine("the tipping angle, the sharpest angle of a knife edge and the thin end; less is better for");
        md.AppendLine("everything else.").AppendLine();
        Row(md, "body", "sweep", "quality", "mould wall / base mm (wall as % of the mould's longest side)",
            "thinnest section, % of the half's longest side", "thinnest section mm", "tips at °", "height ÷ narrowest footprint",
            "land p10 mm", "land median mm", "% of line with land under 2 mm",
            "line wobble RMS mm", "sharp turns per 100 mm", "zigzag ° per 100 mm", "as cut: wobble RMS mm", "off the traced max mm", "lip under 30° % of edge",
            "face p99 mm", "roughest patch mm", "under 1 mm by the cut mm²", "under 2 mm by the cut mm²", "holes",
            "knife edge: sharpest °", "under 60° mm, both halves", "under 45° mm, both halves", "thin end, of the wall",
            "overshoot mm", "off flat face − line mm", "face bend ° over 10 mm");
        Rule(md, 29);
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
                    Halved(q => Least(q, "section", "thinnestPctOfLongestSide"), moreIsBetter: true),
                    Halved(q => Least(q, "section", "thinnestMm"), moreIsBetter: true),
                    Halved(q => Least(q, "standUp", "tippingDeg"), moreIsBetter: true),
                    Halved(q => Worst(q, "standUp", "slenderness")),
                    Halved(q => Least(q, "land", "p10Mm"), moreIsBetter: true), Halved(q => Least(q, "land", "medianMm"), moreIsBetter: true),
                    Halved(q => Worst(q, "land", "pctOfLineUnder2Mm")),
                    Line("wobbleRmsMm"), Line("sharpTurnsPer100Mm"), Line("zigzagDegPer100Mm"),
                    Halved(q => Worst(q, "cavityEdge", "wobbleRmsMm")), Halved(q => Worst(q, "cavityEdge", "offTracedMaxMm")),
                    Halved(q => Worst(q, "cavityEdge", "pctOfEdgeLipUnder30Deg")),
                    Halved(q => Worst(q, "roughness", "p99Mm")), Halved(q => Worst(q, "roughness", "roughestLocalRmsMm")),
                    Halved(q => Sum(q, "thin", "under1BySplitMm2")), Halved(q => Sum(q, "thin", "under2BySplitMm2")),
                    Halved(q => Sum(q, "holes", "count")),
                    Halved(q => Least(q, "exit", "smallestOver1MmDeg"), moreIsBetter: true),
                    Halved(q => q?["halves"]?[0]?["exit"]?["under60Mm"] is null ? double.NaN : Sum(q, "exit", "under60Mm")),
                    Halved(q => q?["halves"]?[0]?["exit"] is null ? double.NaN : Sum(q, "exit", "under45Mm")),
                    Halved(q => Least(q, "thinEnd", "leastInWalls"), moreIsBetter: true),
                    Halved(q => Number(q, "curving", "overshootMm") ?? 0), Halved(PastLine),
                    Halved(q => Number(q, "curving", "faceBendDegPer10Mm") ?? 0));
            }
        }

        md.AppendLine().AppendLine($"Quality: {better} cell(s) better, {worse} worse.");
    }

    // ==================================================================== helpers

    private static bool Measured(JsonNode? sweep) => Flag(sweep?["quality"], "measured") == true;

    /// <summary>The wall and base this body's mould was built with, and the wall as a share of the mould's longest side; marked when it is not the saved mould.</summary>
    private static string Wall(JsonNode? card)
    {
        var mould = card?["mould"];
        if (mould is null) return "-";

        string share = Number(mould, "wallPctOfMouldLongestSide") is { } pct ? Invariant($" ({pct:0.0}%)") : "";
        return $"{F2(mould["built"], "wallMm")} / {F2(mould["built"], "baseMm")}{share}{(Flag(mould, "rebuilt") == true ? " rebuilt" : "")}";
    }

    /// <summary>The thinner half's thinnest section, as a share of that half's longest side and in millimetres.</summary>
    private static string Thinnest(JsonNode? quality)
    {
        if (quality?["halves"] is not JsonArray halves) return "-";

        var thinner = halves.Select(half => half?["section"]).Where(section => Number(section, "thinnestPctOfLongestSide") is not null)
            .OrderBy(section => Number(section, "thinnestPctOfLongestSide")).FirstOrDefault();
        if (thinner is null) return "-";

        double pct = Number(thinner, "thinnestPctOfLongestSide") ?? double.NaN;
        return $"{Mark(pct, "0.0", pct < ThinSectionPctOfSide)} ({F2(thinner, "thinnestMm")})";
    }

    /// <summary>The half that tips over soonest: the tilt it falls at on its better end, and how tall it is for its footprint.</summary>
    private static string Standing(JsonNode? quality)
    {
        if (quality?["halves"] is not JsonArray halves || halves.All(half => half?["standUp"] is null)) return "-";
        if (NoFlatEnd(quality)) return "**nothing flat to stand on**";

        var worse = halves.Select(half => half?["standUp"]).Where(stand => Number(stand, "tippingDeg") is not null)
            .OrderBy(stand => Number(stand, "tippingDeg")).FirstOrDefault();
        if (worse is null) return "-";

        double tips = Number(worse, "tippingDeg") ?? double.NaN;
        return $"{Mark(tips, "0", tips < UnsteadyTipDeg)} ({F1(worse, "slenderness")})";
    }

    /// <summary>The longest stretch of exit curve under 60° on either half; under 45° for a run recorded before 60° was measured.</summary>
    private static double KnifeStretch(JsonNode? quality) =>
        quality?["halves"]?[0]?["exit"]?["longestUnder60Mm"] is not null ? Worst(quality, "exit", "longestUnder60Mm") : Worst(quality, "exit", "longestUnder45Mm");

    /// <summary>The half with more knife edge: its sharpest angle, and how much of its exit curve is under 60° and under 45°.</summary>
    private static string Knife(JsonNode? quality)
    {
        if (quality?["halves"] is not JsonArray halves) return "-";

        var worse = halves.Select(half => half?["exit"]).Where(exit => Number(exit, "under45Mm") is not null)
            .OrderByDescending(exit => Number(exit, "longestUnder60Mm") ?? Number(exit, "longestUnder45Mm") ?? 0).ThenByDescending(exit => Number(exit, "under45Mm")).FirstOrDefault();
        if (worse is null) return "-";

        double longest = Number(worse, "longestUnder60Mm") ?? Number(worse, "longestUnder45Mm") ?? 0;
        return $"{F0(worse, "smallestOver1MmDeg")}; {Mark(Number(worse, "under60Mm") ?? double.NaN, "0", longest >= KnifeEdgeStretchMm)} ({F0(worse, "under60Pct")}); {F0(worse, "under45Mm")}";
    }

    /// <summary>Each half's thin end as a multiple of the wall and in millimetres, and how far the pull leans from square to the mould.</summary>
    private static string ThinEnd(JsonNode? quality)
    {
        if (quality?["halves"] is not JsonArray halves || halves.All(half => half?["thinEnd"] is null)) return "-";

        string Of(JsonNode? half)
        {
            var thin = half?["thinEnd"];
            if (Flag(thin, "measured") != true) return "-";

            double walls = Number(thin, "leastInWalls") ?? double.NaN;
            return $"{Mark(walls, "0.00", walls < ThinEndOfWall)} ({F1(thin, "leastMm")})";
        }

        return $"{string.Join(" / ", halves.Select(Of))}; {F0(quality["wedge"], "pullOffSquareDeg")}";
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
