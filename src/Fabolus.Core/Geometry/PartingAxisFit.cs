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
    /// Doubling back, in degrees of bearing, that two directions may differ by and still count as equal
    /// on it. Below a hundredth of a degree the difference is one segment a few microns long.
    /// </summary>
    public double BackwardToleranceDeg { get; init; } = 0.01;

    /// <summary>
    /// Steep length, in mm, that two directions may differ by and still count as equal on it - about
    /// one segment of the line. Without it the search chases a single segment that sits at the limit
    /// right across the cone.
    /// </summary>
    public double SteepToleranceMm { get; init; } = 2.0;

    public static PartingAxisOptions Default { get; } = new();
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
public readonly record struct PartingAxisScore(
    Vector3 Axis, int FootprintCrossings, int FootprintOverlaps, int BackSteps, double BackwardDeg,
    double SteepLengthMm, double SteepestClimbDeg, double HeightRangeMm, double TiltDeg);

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
    public static PartingAxisScore Score(PartingLine line, Vector3 axis, double steepDeg = 45.0)
    {
        if (line is null || !line.IsValid || axis == Vector3.Zero) return default;

        axis = axis.Normalize();
        var fitted = FittedNormal(line.Loops[0]);
        return Score(line, axis, steepDeg, fitted == Vector3.Zero ? axis : fitted);
    }

    private static PartingAxisScore Score(PartingLine line, Vector3 axis, double steepDeg, Vector3 fitted)
    {
        var (u, v) = Frame(axis);
        double steepSin = Math.Sin(steepDeg * Math.PI / 180.0);

        int crossings = 0, overlaps = 0;
        double steepLength = 0.0, steepestSin = 0.0;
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
            Math.Acos(Math.Clamp(Math.Abs(axis.Dot(fitted)), 0.0, 1.0)) * 180.0 / Math.PI);
    }

    /// <summary>
    /// The direction within <see cref="PartingAxisOptions.MaxTiltDeg"/> of the outer loop's best-fit
    /// normal that the line looks best from - see the type's remarks for what "best" is. Returns the
    /// default score, with a zero axis, for a line with no plane of its own.
    /// </summary>
    public static PartingAxisScore Choose(PartingLine line, PartingAxisOptions? options = null)
    {
        if (line is null || !line.IsValid) return default;
        options ??= PartingAxisOptions.Default;

        var fitted = FittedNormal(line.Loops[0]);
        if (fitted == Vector3.Zero) return default;

        var best = Score(line, fitted, options.SteepDeg, fitted);
        var centre = fitted;
        double cone = options.MaxTiltDeg;
        double leastAlong = Math.Cos(options.MaxTiltDeg * Math.PI / 180.0) - 1e-12;

        for (int round = 0; round <= options.Refinements; round++)
        {
            var candidates = new List<PartingAxisScore>(options.Directions + 1) { best };
            foreach (var direction in Cone(centre, cone, options.Directions))
            {
                // A later round looks round the best so far, which may sit at the edge of the bound.
                if (direction.Dot(fitted) < leastAlong) continue;
                candidates.Add(Score(line, direction, options.SteepDeg, fitted));
            }

            best = Best(candidates, options);
            centre = best.Axis;
            cone /= 3.0;
        }

        return best;
    }

    /// <summary>
    /// The winner by elimination, a criterion at a time: fewest crossings, of a loop with itself or
    /// with another; of those, for a loft, least doubling back; of those, least steep length; of
    /// those, nearest the fitted normal. Each step keeps everything within its tolerance of the best,
    /// so a criterion further down is not thrown away for a difference further up that is only noise.
    /// </summary>
    private static PartingAxisScore Best(List<PartingAxisScore> candidates, PartingAxisOptions options)
    {
        int crossings = candidates.Min(c => c.FootprintCrossings + c.FootprintOverlaps);
        candidates = candidates.Where(c => c.FootprintCrossings + c.FootprintOverlaps == crossings).ToList();

        if (options.Objective == PartingAxisObjective.Loft)
        {
            // None and a little are not the same thing to a loft: one step backwards is one fold. So
            // where some direction sees the footprint without any, only such directions stay, and
            // the tolerance is for telling apart directions that all have some.
            if (candidates.Any(c => c.BackSteps == 0))
            {
                candidates = candidates.Where(c => c.BackSteps == 0).ToList();
            }
            else
            {
                double backward = candidates.Min(c => c.BackwardDeg);
                candidates = candidates.Where(c => c.BackwardDeg <= backward + options.BackwardToleranceDeg).ToList();
            }
        }

        double steep = candidates.Min(c => c.SteepLengthMm);
        candidates = candidates.Where(c => c.SteepLengthMm <= steep + options.SteepToleranceMm).ToList();

        var best = candidates[0];
        foreach (var candidate in candidates)
            if (candidate.TiltDeg < best.TiltDeg) best = candidate;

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
