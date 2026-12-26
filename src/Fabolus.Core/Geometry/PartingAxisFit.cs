using System.Text.Json.Serialization;

namespace Fabolus.Core.Geometry;

/// <summary>What kind of surface the axis is being chosen for - see <see cref="PartingAxisFit"/>.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PartingAxisObjective
{
    /// <summary>
    /// A surface carried outward from the line by bearing about a centre, as the mould loft is. It
    /// folds where the footprint crosses itself and where it runs backwards about its centre, so both
    /// count, in that order, ahead of line past the slope limit. The zero value and the default.
    /// </summary>
    Loft,

    /// <summary>
    /// A surface that is a height over the plane across the axis. It has no centre, so a footprint
    /// that runs backwards about one costs it nothing; what it cannot have is two heights over one
    /// place, which is the footprint crossing itself or one loop's footprint crossing another's. Then
    /// line past the slope limit, which no height field through the line can be flatter than.
    /// </summary>
    HeightField,
}

/// <summary>Settings for <see cref="PartingAxisFit.Choose"/>.</summary>
public sealed record PartingAxisOptions
{
    /// <summary>What the axis is chosen for - see <see cref="PartingAxisObjective"/>.</summary>
    public PartingAxisObjective Objective { get; init; } = PartingAxisObjective.Loft;

    /// <summary>
    /// How far from the line's own best-fit normal the axis may be turned, in degrees.
    ///
    /// <para>
    /// The fitted normal is the direction the loop encloses the most area from, and the further the axis
    /// leaves it the more the loop is seen edge-on - until its footprint has no inside left to sweep a
    /// flange out of. The bound is there so a body with no good direction is given something near the
    /// fitted one back rather than one from the far side of the hemisphere that happens to score a
    /// point better.
    /// </para>
    /// </summary>
    public double MaxTiltDeg { get; init; } = 20.0;

    /// <summary>The climb, in degrees off the plane across the axis, past which a stretch of line counts as steep.</summary>
    public double SteepDeg { get; init; } = 45.0;

    /// <summary>Directions tried over the cone in the first pass.</summary>
    public int Directions { get; init; } = 400;

    /// <summary>Rounds of looking closer round the best direction found, each over a cone a third the size.</summary>
    public int Refinements { get; init; } = 2;

    /// <summary>
    /// Doubling back, in degrees of bearing, that one direction has to save over another to be better
    /// on it. A degree: at the distance these lines run from their centres, one step between two
    /// samples is two or three degrees of bearing, so less than one is a sample out of place and not
    /// the way the line goes.
    /// </summary>
    public double BackwardToleranceDeg { get; init; } = 1.0;

    /// <summary>
    /// The same as a share of the least doubling back any direction has; the larger of the two is
    /// used. For a line that doubles back from everywhere - a horseshoe gives back most of a turn
    /// whatever it is seen from - where a fixed part of a degree would pick between directions that
    /// are all alike.
    /// </summary>
    public double BackwardToleranceShare { get; init; } = 0.05;

    /// <summary>
    /// Steep length, in mm, that one direction has to save over another to be better on it - about
    /// one step of the line.
    /// </summary>
    public double SteepToleranceMm { get; init; } = 2.0;

    /// <summary>
    /// The same as a share of the line's whole length; the larger of the two is used. A tenth: a
    /// direction is worth leaving the fitted normal for when it takes that much of the line off the
    /// slope limit, and not for less.
    /// </summary>
    public double SteepToleranceShare { get; init; } = 0.1;

    /// <summary>
    /// How far either side of <see cref="SteepDeg"/> a stretch of line counts as partly steep, in
    /// degrees: nothing of it below the limit less this, all of it above the limit plus this, and in
    /// proportion between. Zero counts a stretch wholly or not at all, and then a line that runs at
    /// the limit for a long way - which several of the saved bodies' do - is all steep from one
    /// direction and not steep at all from another a degree away.
    /// </summary>
    public double SteepBandDeg { get; init; } = 5.0;

    /// <summary>
    /// The length the line is smoothed over before it is looked at, in mm; zero looks at it as it is.
    /// What is chosen on is the way the line goes, not where each sample of it landed: a traced line
    /// crosses its own footprint, or steps back along it, by a fraction of a millimetre wherever it
    /// climbs steeply, and which directions that shows from changes with every sample. A millimetre
    /// takes out what is one or two samples long and leaves anything a centimetre long as it is.
    /// </summary>
    public double SmoothingMm { get; init; } = 1.0;

    /// <summary>Which of the directions left equal by everything else is taken.</summary>
    public PartingAxisTieBreak TieBreak { get; init; } = PartingAxisTieBreak.NearestFittedNormal;

    /// <summary>The direction the mould is carried up, for <see cref="PartingAxisTieBreak.SquarestToMould"/>.</summary>
    public Vector3 MouldAxis { get; init; } = Vector3.UnitZ;

    public static PartingAxisOptions Default { get; } = new();
}

/// <summary>Which of the directions <see cref="PartingAxisFit.Choose"/> finds equal it takes.</summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PartingAxisTieBreak
{
    /// <summary>The one nearest the line's own best-fit normal. The zero value and the default.</summary>
    NearestFittedNormal,

    /// <summary>
    /// The one most nearly square to <see cref="PartingAxisOptions.MouldAxis"/>, and of those the
    /// nearest the fitted normal.
    /// </summary>
    SquarestToMould,
}

/// <summary>
/// What a parting line looks like from one direction: the things a surface swept out of it along that
/// direction inherits.
/// </summary>
/// <param name="Axis">The direction, unit length.</param>
/// <param name="FootprintCrossings">How many times the loops' footprints, seen along the axis, cross themselves.</param>
/// <param name="FootprintOverlaps">How many times one loop's footprint crosses another's.</param>
/// <param name="BackSteps">Segments of the outer loop whose bearing about its centre runs against the way the loop winds.</param>
/// <param name="BackwardDeg">The same, as the bearing those segments give back in all, in degrees.</param>
/// <param name="SteepLengthMm">Length of line, over every loop, climbing more steeply than the limit.</param>
/// <param name="SteepestClimbDeg">The steepest any segment climbs, in degrees off the plane across the axis.</param>
/// <param name="HeightRangeMm">How far the outer loop reaches along the axis.</param>
/// <param name="TiltDeg">How far the axis is from the outer loop's best-fit normal, in degrees.</param>
/// <param name="NearSteepLengthMm">
/// <paramref name="SteepLengthMm"/> with a stretch that climbs within a band of the limit counted in
/// part - see <see cref="PartingAxisOptions.SteepBandDeg"/>. The same number where no band is asked for.
/// </param>
public readonly record struct PartingAxisScore(
    Vector3 Axis, int FootprintCrossings, int FootprintOverlaps, int BackSteps, double BackwardDeg,
    double SteepLengthMm, double SteepestClimbDeg, double HeightRangeMm, double TiltDeg, double NearSteepLengthMm);

/// <summary>
/// Chooses the axis a parting surface is built on for what the surface needs, rather than for the
/// plane the line happens to lie nearest.
///
/// <para>
/// A surface swept out of a line inherits two things from the direction it is swept across. Where the
/// line's footprint - the line seen along the axis - crosses itself or runs backwards about its own
/// centre, a surface carried outward from it has to pass over itself, and the two halves hook. And a
/// surface through a curve is at least as steep as the curve, so wherever the line climbs past the
/// print limit against the axis the mating face beside it does too, whatever is done further out.
/// Both are properties of the pair (line, axis), and the line's best-fit normal optimises neither: it
/// is the direction the loop encloses most area from, which says nothing about a notch that overhangs
/// by a few degrees.
/// </para>
///
/// <para>
/// So the directions round the fitted normal are scored on those things in the order they hurt -
/// footprint crossings, then doubling back, then length of line past the limit - and among directions
/// that tie, the one nearest the fitted normal wins. The last rule is what keeps a body that already
/// had nothing wrong with it on the axis it had, and it matters: the fitted normal is the direction
/// the line ranges least in height from, so every degree away from it makes a surface through the
/// line steeper everywhere else. The steepest single climb is reported and not chosen on. Chosen on,
/// it moved eye's axis 16 degrees to bring one segment from 64 degrees to 48, and the flange built on
/// that axis was steeper for it (7.7% of it past 45 degrees against 3.2%).
/// </para>
///
/// <para>
/// A tie is anything within a stated margin, and the margins are the size of what a line's samples
/// do by chance. With none, the axis followed the samples: fairing a traced line moved it a fifth of
/// a millimetre and its fitted normal a fifth of a degree, and the axis chosen for it moved 4 to 20
/// degrees on five of the eight saved bodies - to the nearest direction from which one 0.4 mm step
/// did not run backwards, or one segment at the slope limit fell under it, or a footprint that
/// crosses itself from everywhere was counted to cross once less. So the line is looked at with its
/// wobble taken out, a stretch near the slope limit counts in part, and a direction has to be
/// better than the fitted normal by more than a margin to be taken instead of it.
/// </para>
///
/// <para>
/// Which of those things matter depends on the surface - see <see cref="PartingAxisObjective"/>. A
/// loft cares about doubling back because it maps the line to the mould's outline by bearing; a
/// height field does not, and cares instead that no two loops lie over each other.
/// </para>
///
/// <para>
/// Pure geometry on the line alone: no body, no engine. That is deliberate. The axis is resolved by
/// <see cref="Features.PartingSplit.PartingMeshFeature.ResolveAxis"/> from the line and the recipe, in
/// the view and in a replay alike, and both have to arrive at the same answer from the same two things.
/// </para>
/// </summary>
public static class PartingAxisFit
{
    /// <summary>
    /// Newell's method: the area-weighted normal of the loop's best-fit plane, or zero for a loop that
    /// encloses no area from any direction.
    /// </summary>
    public static Vector3 FittedNormal(IReadOnlyList<Vector3> loop)
    {
        var normal = Vector3.Zero;
        for (int i = 0; i < loop.Count; i++)
        {
            var a = loop[i];
            var b = loop[(i + 1) % loop.Count];
            normal += new Vector3(
                (a.Y - b.Y) * (a.Z + b.Z),
                (a.Z - b.Z) * (a.X + b.X),
                (a.X - b.X) * (a.Y + b.Y));
        }

        return normal.LengthSquared < 1e-12 ? Vector3.Zero : normal.Normalize();
    }

    /// <summary>What <paramref name="line"/> looks like along <paramref name="axis"/>.</summary>
    public static PartingAxisScore Score(PartingLine line, Vector3 axis, double steepDeg = 45.0, double steepBandDeg = 0.0)
    {
        if (line is null || !line.IsValid || axis == Vector3.Zero) return default;

        axis = axis.Normalize();
        var fitted = FittedNormal(line.Loops[0]);
        return Score(line, axis, steepDeg, steepBandDeg, fitted == Vector3.Zero ? axis : fitted);
    }

    private static PartingAxisScore Score(PartingLine line, Vector3 axis, double steepDeg, double steepBandDeg, Vector3 fitted)
    {
        var (u, v) = Frame(axis);
        double steepSin = Math.Sin(steepDeg * Math.PI / 180.0);

        int crossings = 0, overlaps = 0;
        double steepLength = 0.0, nearSteepLength = 0.0, steepestSin = 0.0;
        var footprints = new List<(double[] X, double[] Y)>(line.Loops.Count);

        foreach (var loop in line.Loops)
        {
            int n = loop.Count;
            var x = new double[n];
            var y = new double[n];
            for (int i = 0; i < n; i++)
            {
                x[i] = loop[i].Dot(u);
                y[i] = loop[i].Dot(v);
            }

            crossings += Crossings(x, y);
            foreach (var other in footprints) overlaps += Crossings(x, y, other.X, other.Y);
            footprints.Add((x, y));

            for (int i = 0; i < n; i++)
            {
                var step = loop[(i + 1) % n] - loop[i];
                double length = step.Length;
                if (length < 1e-9) continue;

                double sin = Math.Abs(step.Dot(axis)) / length;
                steepestSin = Math.Max(steepestSin, sin);
                if (sin > steepSin) steepLength += length;

                if (steepBandDeg <= 0.0)
                {
                    if (sin > steepSin) nearSteepLength += length;
                }
                else
                {
                    double climb = Math.Asin(Math.Min(1.0, sin)) * 180.0 / Math.PI;
                    nearSteepLength += length * Math.Clamp((climb - steepDeg + steepBandDeg) / (2.0 * steepBandDeg), 0.0, 1.0);
                }
            }
        }

        var outer = line.Loops[0];
        var (backSteps, backward) = Backward(outer, u, v);

        double low = double.MaxValue, high = double.MinValue;
        foreach (var p in outer)
        {
            double h = p.Dot(axis);
            low = Math.Min(low, h);
            high = Math.Max(high, h);
        }

        return new PartingAxisScore(
            axis, crossings, overlaps, backSteps, backward * 180.0 / Math.PI, steepLength,
            Math.Asin(Math.Min(1.0, steepestSin)) * 180.0 / Math.PI, high - low,
            Math.Acos(Math.Clamp(Math.Abs(axis.Dot(fitted)), 0.0, 1.0)) * 180.0 / Math.PI, nearSteepLength);
    }

    /// <summary>
    /// The direction within <see cref="PartingAxisOptions.MaxTiltDeg"/> of the outer loop's best-fit
    /// normal that the line looks best from - see the type's remarks for what "best" is. Returns the
    /// default score, with a zero axis, for a line with no plane of its own. The score returned is of
    /// the line as it is, seen along the axis chosen.
    /// </summary>
    public static PartingAxisScore Choose(PartingLine line, PartingAxisOptions? options = null)
    {
        if (line is null || !line.IsValid) return default;
        options ??= PartingAxisOptions.Default;

        var fitted = FittedNormal(line.Loops[0]);
        if (fitted == Vector3.Zero) return default;

        // What is chosen on is the line with its wobble taken out.
        var shape = options.SmoothingMm > 0.0
            ? new PartingLine(line.Loops
                .Select(loop => (IReadOnlyList<Vector3>)PartingLineFairing.FairFree(loop, options.SmoothingMm))
                .ToList())
            : line;

        double length = 0.0;
        foreach (var loop in shape.Loops)
            for (int i = 0; i < loop.Count; i++) length += loop[i].DistanceTo(loop[(i + 1) % loop.Count]);

        Seen Look(Vector3 direction)
        {
            var asItIs = Score(line, direction, options.SteepDeg, options.SteepBandDeg, fitted);
            return new Seen(
                ReferenceEquals(shape, line) ? asItIs : Score(shape, direction, options.SteepDeg, options.SteepBandDeg, fitted),
                asItIs);
        }

        // Every direction looked at stays in the running, so that a later round, which looks closer
        // round the best so far, is held to the best that any round found and not only to its own.
        var seen = new List<Seen> { Look(fitted) };
        var best = seen[0];
        var centre = fitted;
        double cone = options.MaxTiltDeg;
        double leastAlong = Math.Cos(options.MaxTiltDeg * Math.PI / 180.0) - 1e-12;

        for (int round = 0; round <= options.Refinements; round++)
        {
            foreach (var direction in Cone(centre, cone, options.Directions))
            {
                // A later round looks round the best so far, which may sit at the edge of the bound.
                if (direction.Dot(fitted) < leastAlong) continue;
                seen.Add(Look(direction));
            }

            best = Best(seen, options, length);
            centre = best.AsItIs.Axis;
            cone /= 3.0;
        }

        return best.AsItIs;
    }

    /// <summary>One direction: the line as it is chosen on, with its wobble taken out, and as it is.</summary>
    private readonly record struct Seen(PartingAxisScore Shape, PartingAxisScore AsItIs);

    /// <summary>
    /// The winner by elimination, a criterion at a time. Each step keeps every direction that is not
    /// worse than the best by a stated margin, so the fitted normal - which the last step takes
    /// whenever it is still there - is left only for a direction that is clearly better:
    /// <list type="bullet">
    /// <item>one the footprint does not cross itself from, when it does from the normal. Fewer
    /// crossings without none is not better: the footprint is still not simple, and how many times a
    /// line that lies over itself is counted to cross changes with every sample. The crossing has to
    /// be in the way the line goes for the normal to be left; once it is left, it is left for a
    /// direction the line as it is does not cross from either, where there is one;</item>
    /// <item>for a loft, one that saves more doubling back than
    /// <see cref="PartingAxisOptions.BackwardToleranceDeg"/> or
    /// <see cref="PartingAxisOptions.BackwardToleranceShare"/>;</item>
    /// <item>one that takes more of the line off the slope limit than
    /// <see cref="PartingAxisOptions.SteepToleranceMm"/> or
    /// <see cref="PartingAxisOptions.SteepToleranceShare"/>.</item>
    /// </list>
    /// </summary>
    private static Seen Best(List<Seen> candidates, PartingAxisOptions options, double lengthMm)
    {
        static int Crossings(PartingAxisScore score) => score.FootprintCrossings + score.FootprintOverlaps;

        if (candidates.Any(c => Crossings(c.Shape) == 0))
        {
            candidates = candidates.Where(c => Crossings(c.Shape) == 0).ToList();

            bool normalStays = candidates.Any(c => c.Shape.TiltDeg < 1e-4);
            if (!normalStays && candidates.Any(c => Crossings(c.AsItIs) == 0))
                candidates = candidates.Where(c => Crossings(c.AsItIs) == 0).ToList();
        }

        if (options.Objective == PartingAxisObjective.Loft)
        {
            double backward = candidates.Min(c => c.Shape.BackwardDeg);
            double allowed = backward + Math.Max(options.BackwardToleranceDeg, options.BackwardToleranceShare * backward);
            candidates = candidates.Where(c => c.Shape.BackwardDeg <= allowed).ToList();
        }

        double steep = candidates.Min(c => c.Shape.NearSteepLengthMm);
        double allowedSteep = steep + Math.Max(options.SteepToleranceMm, options.SteepToleranceShare * lengthMm);
        candidates = candidates.Where(c => c.Shape.NearSteepLengthMm <= allowedSteep).ToList();

        if (options.TieBreak == PartingAxisTieBreak.SquarestToMould && options.MouldAxis != Vector3.Zero)
        {
            var up = options.MouldAxis.Normalize();
            double squarest = candidates.Min(c => Math.Abs(c.Shape.Axis.Dot(up)));
            candidates = candidates.Where(c => Math.Abs(c.Shape.Axis.Dot(up)) <= squarest + 1e-9).ToList();
        }

        var best = candidates[0];
        foreach (var candidate in candidates)
            if (candidate.Shape.TiltDeg < best.Shape.TiltDeg) best = candidate;

        return best;
    }

    /// <summary>
    /// Directions spread evenly over the cone of half-angle <paramref name="coneDeg"/> about
    /// <paramref name="centre"/>, on a spiral so there is no pole and no seam. The same directions for
    /// the same inputs, always: the axis is part of a recipe that has to replay.
    /// </summary>
    public static IEnumerable<Vector3> Cone(Vector3 centre, double coneDeg, int count)
    {
        var (u, v) = Frame(centre);
        double golden = Math.PI * (3.0 - Math.Sqrt(5.0));
        double least = Math.Cos(coneDeg * Math.PI / 180.0);

        for (int i = 0; i < count; i++)
        {
            double along = 1.0 - ((1.0 - least) * (i + 0.5) / count);
            double across = Math.Sqrt(Math.Max(0.0, 1.0 - (along * along)));
            yield return ((centre * along)
                + (u * (across * Math.Cos(golden * i)))
                + (v * (across * Math.Sin(golden * i)))).Normalize();
        }
    }

    /// <summary>
    /// Bearings about the footprint's centre that run against the loop's own winding: how many
    /// segments, and how much bearing they give back. The centre is the mean of the points, which is
    /// the centre the mould loft takes its bearings about.
    /// </summary>
    private static (int Steps, double Radians) Backward(IReadOnlyList<Vector3> loop, Vector3 u, Vector3 v)
    {
        int n = loop.Count;
        double cu = 0.0, cv = 0.0;
        foreach (var p in loop)
        {
            cu += p.Dot(u);
            cv += p.Dot(v);
        }

        cu /= n;
        cv /= n;

        var bearing = new double[n];
        for (int i = 0; i < n; i++)
            bearing[i] = Math.Atan2(loop[i].Dot(v) - cv, loop[i].Dot(u) - cu);

        double turning = 0.0;
        for (int i = 0; i < n; i++) turning += Wrap(bearing[(i + 1) % n] - bearing[i]);
        double sign = turning >= 0.0 ? 1.0 : -1.0;

        int steps = 0;
        double total = 0.0;
        for (int i = 0; i < n; i++)
        {
            double step = sign * Wrap(bearing[(i + 1) % n] - bearing[i]);
            if (step >= 0.0) continue;

            steps++;
            total -= step;
        }

        return (steps, total);
    }

    private static int Crossings(double[] x, double[] y)
    {
        int n = x.Length;
        int crossings = 0;

        for (int i = 0; i < n; i++)
        {
            int i2 = (i + 1) % n;
            double minX = Math.Min(x[i], x[i2]), maxX = Math.Max(x[i], x[i2]);
            double minY = Math.Min(y[i], y[i2]), maxY = Math.Max(y[i], y[i2]);

            for (int j = i + 2; j < n; j++)
            {
                if (i == 0 && j == n - 1) continue;   // neighbours across the seam

                int j2 = (j + 1) % n;
                if (Math.Max(x[j], x[j2]) < minX || Math.Min(x[j], x[j2]) > maxX
                    || Math.Max(y[j], y[j2]) < minY || Math.Min(y[j], y[j2]) > maxY)
                    continue;

                double d1 = Side(x[i], y[i], x[i2], y[i2], x[j], y[j]);
                double d2 = Side(x[i], y[i], x[i2], y[i2], x[j2], y[j2]);
                double d3 = Side(x[j], y[j], x[j2], y[j2], x[i], y[i]);
                double d4 = Side(x[j], y[j], x[j2], y[j2], x[i2], y[i2]);
                if (d1 * d2 < 0 && d3 * d4 < 0) crossings++;
            }
        }

        return crossings;
    }

    /// <summary>How many times one closed footprint crosses another.</summary>
    private static int Crossings(double[] ax, double[] ay, double[] bx, double[] by)
    {
        int crossings = 0;

        for (int i = 0; i < ax.Length; i++)
        {
            int i2 = (i + 1) % ax.Length;
            double minX = Math.Min(ax[i], ax[i2]), maxX = Math.Max(ax[i], ax[i2]);
            double minY = Math.Min(ay[i], ay[i2]), maxY = Math.Max(ay[i], ay[i2]);

            for (int j = 0; j < bx.Length; j++)
            {
                int j2 = (j + 1) % bx.Length;
                if (Math.Max(bx[j], bx[j2]) < minX || Math.Min(bx[j], bx[j2]) > maxX
                    || Math.Max(by[j], by[j2]) < minY || Math.Min(by[j], by[j2]) > maxY)
                    continue;

                double d1 = Side(ax[i], ay[i], ax[i2], ay[i2], bx[j], by[j]);
                double d2 = Side(ax[i], ay[i], ax[i2], ay[i2], bx[j2], by[j2]);
                double d3 = Side(bx[j], by[j], bx[j2], by[j2], ax[i], ay[i]);
                double d4 = Side(bx[j], by[j], bx[j2], by[j2], ax[i2], ay[i2]);
                if (d1 * d2 < 0 && d3 * d4 < 0) crossings++;
            }
        }

        return crossings;
    }

    private static double Side(double ax, double ay, double bx, double by, double px, double py) =>
        ((bx - ax) * (py - ay)) - ((by - ay) * (px - ax));

    private static double Wrap(double angle)
    {
        while (angle > Math.PI) angle -= Math.Tau;
        while (angle < -Math.PI) angle += Math.Tau;
        return angle;
    }

    private static (Vector3 U, Vector3 V) Frame(Vector3 axis)
    {
        var seed = Math.Abs(axis.Dot(Vector3.UnitY)) < 0.9 ? Vector3.UnitY : Vector3.UnitX;
        var u = seed.Cross(axis).Normalize();
        return (u, axis.Cross(u));
    }
}
