namespace Fabolus.Core.Geometry;

/// <summary>Settings for <see cref="PartingLineFairing"/>.</summary>
public sealed record PartingLineFairingOptions
{
    /// <summary>
    /// The length the line is stiff over, in mm: a wobble much shorter than about six times this is
    /// taken for noise and removed, a bend much longer is the rim's own and is followed.
    ///
    /// <para>
    /// It is the one number that says what noise is, and it has to be a length along the rim because
    /// nothing local can say it. The creases the line is placed between are found on mesh edges, so
    /// each is known to within about half an edge, and the body's facets sit a few tenths of a
    /// millimetre under a rounded rim's true surface: both errors are as large at one sample as the
    /// wobble being removed, and only show up as errors against their neighbours. At 3 mm the line
    /// keeps half of a wave 19 mm long, a thirtieth of one 8 mm long (which is two edges of these
    /// bodies' meshes there and back), and seven eighths of one 30 mm long.
    /// </para>
    /// </summary>
    public double LengthMm { get; init; } = 3.0;

    /// <summary>
    /// How much of the rim wall the line may use, as a share of the wall's half-width either side of
    /// its middle. Half keeps it in the middle half of the wall; one lets it run up to either crease;
    /// more than one lets it leave the wall by the excess. Not a positive number switches the bound
    /// off.
    ///
    /// <para>
    /// A fair line cuts the inside of every bend the rim makes, and at a bend tighter than
    /// <see cref="LengthMm"/> can follow it would cut straight across. This is what stops it: the line
    /// is held to this much of the wall however much straighter it could be outside it.
    /// </para>
    ///
    /// <para>
    /// Where the traced line is already further from the middle than this, the bound is drawn at the
    /// traced line instead. Fairing never takes a point further from the wall's middle than the larger
    /// of this share and where the trace had it; it does not centre a line the trace left off centre.
    /// </para>
    /// </summary>
    public double WallShare { get; init; } = 0.5;

    /// <summary>
    /// How far outside the body's facets a point of the line may float, in mm. Zero puts every point
    /// on the surface. A point is never let inside the body, whatever this is.
    ///
    /// <para>
    /// A body's mesh is far coarser than its rim is round: on the saved bodies the wall turns through
    /// more than a right angle in five or six millimetres and the faces across it are two to four
    /// millimetres long, so a face's middle lies a few tenths of a millimetre under the corners it
    /// hangs from. A line held on the facets rides that up and down however straight it runs along
    /// the wall, which is most of the turn a traced line shows between neighbouring samples, and no
    /// line that stays on the facets can be without it. Allowing the line to float by about the depth
    /// of that sag lets it be the smooth curve the facets approximate: it rests on the high edges and
    /// bridges the faces between them.
    /// </para>
    ///
    /// <para>
    /// Outside only, so that the line is never hidden under the surface it is drawn on. It needs a
    /// surface that can tell its sides apart (<see cref="ISurfaceSide"/>); given one that cannot, the
    /// line is kept within this distance of the facets on either side.
    /// </para>
    /// </summary>
    public double SurfaceToleranceMm { get; init; }

    /// <summary>
    /// How far off the facets, either side, the line may sit while it is being faired for a result
    /// that is to lie on them (<see cref="SurfaceToleranceMm"/> of zero), in mm; it is put back on its
    /// nearest facet afterwards. Zero, the default, fairs the line on the facets themselves and there
    /// is nothing to put back. Not used for a line that is allowed to float: that one is faired inside
    /// the room it is given.
    ///
    /// <para>
    /// An allowance lets the curve cut the corner where it crosses an edge of the body, which lowers
    /// the sharpest turn it makes over such an edge. But the putting back is one last move that
    /// nothing makes fair. Measured on the eight saved bodies the line zigzags less with no allowance
    /// than with any, and with half a millimetre the kink it left where one body's rim is notched made
    /// a sliver of mould between the halves that the cut could not clear.
    /// </para>
    /// </summary>
    public double FacetAllowanceMm { get; init; }

    /// <summary>How many rounds the solve may take. It stops early once nothing moves.</summary>
    public int MaxIterations { get; init; } = 400;

    public static PartingLineFairingOptions Default { get; } = new();
}

/// <summary>What fairing did to one loop.</summary>
/// <param name="Points">How many points the loop has; fairing does not change it.</param>
/// <param name="Iterations">How many rounds the solve took.</param>
/// <param name="MovedMeanMm">How far the points moved, mean.</param>
/// <param name="MovedP90Mm">The ninetieth percentile of the same.</param>
/// <param name="MovedMaxMm">The furthest any point moved.</param>
/// <param name="HeldByWall">
/// How many points ended on the bound <see cref="PartingLineFairingOptions.WallShare"/> sets. A bend
/// that survives where this is true is one the rim makes: the line could only be straighter there by
/// leaving the share of the wall it was given.
/// </param>
/// <param name="Bounded">How many points had a wall to be held to at all.</param>
/// <param name="OffSurfaceMaxMm">The furthest any point of the result sits off the body.</param>
/// <param name="HeldAt">Which points ended on the wall's bound, by their place in the loop.</param>
public sealed record PartingLineFairingReport(
    int Points, int Iterations, double MovedMeanMm, double MovedP90Mm, double MovedMaxMm,
    int HeldByWall, int Bounded, double OffSurfaceMaxMm, IReadOnlyList<int> HeldAt)
{
    public static PartingLineFairingReport None { get; } = new(0, 0, 0.0, 0.0, 0.0, 0, 0, 0.0, []);
}

/// <summary>
/// Makes a traced parting line fair: the curve that bends least along its length while staying near
/// the line it was given, on the body, and inside the rim wall.
///
/// <para>
/// Stated as one problem rather than as passes of smoothing. For the points <c>x</c> of a closed loop
/// and the traced points <c>c</c> it finds the least of
/// <c>sum |x[i-1] - 2 x[i] + x[i+1]|^2 * (L / h)^4 + sum |x[i] - c[i]|^2</c>, where <c>h</c> is the
/// spacing and <c>L</c> is <see cref="PartingLineFairingOptions.LengthMm"/>, over the curves that keep
/// every point within the allowed share of the wall and the allowed distance of the surface. The first
/// sum is bending, the second is how far the line has been moved, and the ratio of the two is a length
/// - so what the line keeps and what it loses is set in millimetres along the rim, not by a count of
/// passes whose effect depends on how densely the loop happens to be sampled.
/// </para>
///
/// <para>
/// Why the trace needs it. Measured on the eight saved bodies, the noise is not made by any one stage
/// that could be mended. The two creases come from the detector as chains of mesh edges and turn 6 to
/// 27 degrees RMS between samples 2 mm apart; the offset line is one of them walked across the wall,
/// so it has the same shape; and the finishing flow centres each point between the nearest points of
/// those same two creases, which is a noisy target. Separately, a perfectly smooth curve put onto the
/// body turns 10 to 18 degrees RMS on seven of the eight, all of it along the surface normal: that is
/// the facets. Passes of local averaging cannot remove either without also shrinking every real bend,
/// and a projection after each pass puts the second back.
/// </para>
///
/// <para>
/// A bend the rim really makes is kept by the bounds, not by a threshold on its angle. Bending is
/// charged wherever it is, so the fair curve rounds a corner as far as it is allowed to: until it has
/// used its share of the wall on the inside of the bend. What is left is a corner of the rim.
/// </para>
/// </summary>
public static class PartingLineFairing
{
    /// <summary>
    /// The narrowest a wall bound is ever drawn, in mm either side of the middle. Where a rim necks to
    /// nothing its two creases meet, and a share of no width would pin the line to a point found from
    /// two curves that are there least reliable.
    /// </summary>
    private const double NarrowestBoundMm = 0.25;

    /// <summary>
    /// How many times the rim's median width a wall's measured width may be and still be believed.
    /// Past it the two nearest crease points are not across one wall from each other, and the line is
    /// left unbounded there.
    /// </summary>
    private const double BelievedWidthRatio = 3.0;

    /// <summary>
    /// The furthest from where a point already is that the surface is asked for on its behalf, in mm.
    /// Under half the thinnest wall these bodies have, so the answer is always on the skin the point is
    /// on.
    /// </summary>
    private const double LongestReachMm = 1.0;

    /// <summary>Fairs every loop of a line against the rim wall each one runs in.</summary>
    public static PartingLine Fair(
        PartingLine line, IReadOnlyList<PartingBand> bands, PartingLineFairingOptions? options = null,
        ISurfaceProjector? projector = null)
    {
        if (line is null) return line!;

        var faired = new List<IReadOnlyList<Vector3>>(line.Loops.Count);
        foreach (var loop in line.Loops)
            faired.Add(Fair(loop.ToArray(), Nearest(loop, bands), out _, options, projector));

        return new PartingLine(faired);
    }

    /// <summary>Fairs one loop.</summary>
    /// <param name="band">The wall the loop runs in, or null to fair it with no wall to hold it to.</param>
    /// <param name="projector">
    /// Closest-point projection onto the body, or null to fair the loop free of any surface.
    /// </param>
    public static Vector3[] Fair(
        Vector3[] loop, PartingBand? band, out PartingLineFairingReport report,
        PartingLineFairingOptions? options = null, ISurfaceProjector? projector = null)
    {
        options ??= PartingLineFairingOptions.Default;
        report = PartingLineFairingReport.None;

        if (loop is null || loop.Length < 8 || options.LengthMm <= 0.0) return loop!;

        int n = loop.Length;
        double perimeter = 0.0;
        for (int i = 0; i < n; i++) perimeter += loop[i].DistanceTo(loop[(i + 1) % n]);

        double spacing = perimeter / n;
        if (spacing < 1e-6) return loop;

        double stiffness = Math.Pow(options.LengthMm / spacing, 4.0);
        var wall = Wall.Along(loop, band, options, spacing);

        double keptTolerance = Math.Max(options.SurfaceToleranceMm, 0.0);

        // A line that may float is faired in the room it will be left in: outside the facets, by no
        // more than it is allowed. One that is to lie on them is faired on them, or as far off them
        // either side as the allowance says and put back afterwards.
        var side = projector as ISurfaceSide;
        bool floats = keptTolerance > 0.0 && side is not null;
        double fitTolerance = floats ? keptTolerance : Math.Max(keptTolerance, options.FacetAllowanceMm);

        Vector3 Place(Vector3 point, double tolerance)
        {
            bool inside = false;
            var on = floats ? side!.Project(point, out inside) : projector!.Project(point);
            if (inside) return on;

            var off = point - on;
            double distance = off.Length;
            return distance <= tolerance || distance < 1e-12 ? point : on + (off * (tolerance / distance));
        }

        Vector3 Hold(int i, Vector3 point, Vector3 near, double tolerance)
        {
            // Never asked for the surface nearest a point far from where this one already is. A body is
            // a thin shell, so a point a couple of millimetres under one skin is as near the other, and
            // the nearest surface to it flips from skin to skin as it moves. Reached for a step at a
            // time from a point already on the right skin, it stays on that skin.
            var reach = point - near;
            double length = reach.Length;
            if (length > LongestReachMm) point = near + (reach * (LongestReachMm / length));

            // The wall first and the surface second, twice: each can undo a little of the other, and
            // after two rounds what is left of that is far under anything measured here.
            for (int round = 0; round < 2; round++)
            {
                point = wall.Hold(i, point);
                if (projector is null) break;

                point = Place(point, tolerance);
            }

            return point;
        }

        var fair = Solve(loop, stiffness, (i, p, near) => Hold(i, p, near, fitTolerance), options.MaxIterations, out int iterations);

        // Put back to where the caller allows. With nothing allowed off the surface this is the fair
        // curve's nearest point on the facets. A line faired on the facets, and one that floats, are
        // already where they may be, and this changes nothing.
        var result = new Vector3[n];
        for (int i = 0; i < n; i++)
            result[i] = projector is null ? fair[i] : Place(fair[i], keptTolerance);

        var moved = new double[n];
        double offSurface = 0.0;
        var held = new List<int>();
        for (int i = 0; i < n; i++)
        {
            moved[i] = result[i].DistanceTo(loop[i]);
            if (wall.IsAtBound(i, result[i])) held.Add(i);
            if (projector is not null) offSurface = Math.Max(offSurface, result[i].DistanceTo(projector.Project(result[i])));
        }

        Array.Sort(moved);
        report = new PartingLineFairingReport(
            n, iterations, moved.Average(), moved[(int)Math.Round(0.9 * (n - 1))], moved[^1],
            held.Count, wall.Bounded, offSurface, held);

        return result;
    }

    /// <summary>
    /// A closed curve with its short wobble taken out and nothing to hold it to: the least of bending
    /// plus distance moved, with no bounds. What <see cref="Fair(Vector3[], PartingBand?, out PartingLineFairingReport, PartingLineFairingOptions?, ISurfaceProjector?)"/>
    /// returns when it is given neither a wall nor a surface, and the plainest statement of what the
    /// stiff length keeps and what it removes.
    /// </summary>
    public static Vector3[] FairFree(IReadOnlyList<Vector3> loop, double lengthMm)
    {
        int n = loop.Count;
        var points = loop.ToArray();
        if (n < 8 || lengthMm <= 0.0) return points;

        double perimeter = 0.0;
        for (int i = 0; i < n; i++) perimeter += points[i].DistanceTo(points[(i + 1) % n]);

        double spacing = perimeter / n;
        if (spacing < 1e-6) return points;

        var even = Resample(points, n);
        var kernel = Kernel(n, 2.0 * Math.Pow(lengthMm / spacing, 4.0), 2.0);

        var doubled = new Vector3[n];
        for (int i = 0; i < n; i++) doubled[i] = even[i] * 2.0;
        return Convolve(kernel, doubled);
    }

    // ---------------------------------------------------------------- the solve

    /// <summary>
    /// The least of <c>stiffness * sum |second difference|^2 + sum |x - data|^2</c> over the curves
    /// every point of which <paramref name="hold"/> leaves where it is.
    ///
    /// <para>
    /// Two curves are kept: a free one, and the same curve put back inside the bounds. The free one is
    /// the exact least of the bending, the distance moved, and a spring to the held one; the held one
    /// is then taken from it again; and the two are repeated until neither moves. Each step can only
    /// lower the sum of those three, so the pair settles whatever shape the bounds are - which matters,
    /// because the band of space near a body's skin is not convex, and the method that carries the
    /// bounds' reaction from round to round instead of a spring was tried first and never settled on
    /// it.
    /// </para>
    ///
    /// <para>
    /// The spring is then stiffened and the pair settled again, several times, starting each time from
    /// where the last ended. A soft spring finds the shape quickly and leaves the free curve outside
    /// the bounds wherever it is pulling against them; by the stiffest the two curves are a few
    /// thousandths of a millimetre apart, so the held curve that is returned is as fair as the free
    /// one. The quadratic's matrix is the same round every point of a closed loop, so its inverse is
    /// one row, worked out once per spring and applied as a weighted average of each point's
    /// neighbours.
    /// </para>
    /// </summary>
    private static Vector3[] Solve(
        Vector3[] data, double stiffness, Func<int, Vector3, Vector3, Vector3> hold, int maxIterations, out int iterations)
    {
        const double Settled = 1e-4;

        int n = data.Length;
        var held = new Vector3[n];
        for (int i = 0; i < n; i++) held[i] = hold(i, data[i], data[i]);

        var target = new Vector3[n];
        iterations = 0;

        int perSpring = Math.Max(maxIterations / Springs.Length, 1);
        foreach (double spring in Springs)
        {
            var kernel = Kernel(n, 2.0 * stiffness, 2.0 + spring);

            for (int round = 0; round < perSpring; round++)
            {
                iterations++;

                for (int i = 0; i < n; i++) target[i] = (data[i] * 2.0) + (held[i] * spring);
                var free = Convolve(kernel, target);

                double shifted = 0.0;
                for (int i = 0; i < n; i++)
                {
                    var next = hold(i, free[i], held[i]);
                    shifted = Math.Max(shifted, next.DistanceTo(held[i]));
                    held[i] = next;
                }

                if (shifted < Settled) break;
            }
        }

        return held;
    }

    /// <summary>The springs the solve is settled under in turn, as multiples of the weight on distance moved.</summary>
    private static readonly double[] Springs = [1.0, 8.0, 64.0, 512.0];

    /// <summary>
    /// One row of the inverse of <c>bending * D4 + diagonal * I</c> round a closed loop of
    /// <paramref name="n"/> points, where <c>D4</c> is the second difference applied twice. Cut off
    /// where it has fallen to nothing, which it does within a few stiff lengths.
    /// </summary>
    private static double[] Kernel(int n, double bending, double diagonal)
    {
        var cosines = new double[n];
        for (int k = 0; k < n; k++) cosines[k] = Math.Cos(Math.Tau * k / n);

        var inverse = new double[n];
        for (int k = 0; k < n; k++)
        {
            double second = 2.0 - (2.0 * cosines[k]);
            inverse[k] = 1.0 / ((bending * second * second) + diagonal);
        }

        int half = n / 2;
        var row = new double[half + 1];
        for (int j = 0; j <= half; j++)
        {
            double sum = 0.0;
            for (int k = 0; k < n; k++) sum += inverse[k] * cosines[(int)(((long)k * j) % n)];
            row[j] = sum / n;
        }

        int reach = half;
        double floor = Math.Abs(row[0]) * 1e-12;
        while (reach > 1 && Math.Abs(row[reach]) < floor) reach--;

        // An even loop's opposite point is reached once, not from both sides.
        return reach == half ? row : row[..(reach + 1)];
    }

    private static Vector3[] Doubled(Vector3[] values)
    {
        var doubled = new Vector3[values.Length];
        for (int i = 0; i < values.Length; i++) doubled[i] = values[i] * 2.0;
        return doubled;
    }

    private static Vector3[] Convolve(double[] kernel, Vector3[] values)
    {
        int n = values.Length;
        int reach = kernel.Length - 1;
        bool wholeLoop = reach >= n / 2;
        var result = new Vector3[n];

        for (int i = 0; i < n; i++)
        {
            var sum = values[i] * kernel[0];
            for (int j = 1; j <= reach; j++)
            {
                // On a loop of even length the point straight across is its own mirror image.
                if (wholeLoop && n % 2 == 0 && j == n / 2)
                {
                    sum += values[(i + j) % n] * kernel[j];
                    continue;
                }

                sum += (values[(i + j) % n] + values[(((i - j) % n) + n) % n]) * kernel[j];
            }

            result[i] = sum;
        }

        return result;
    }

    // ---------------------------------------------------------------- the wall

    /// <summary>
    /// Where the rim wall is at each point of a loop: its middle, the direction across it, and how far
    /// either side of the middle the line may go.
    /// </summary>
    private sealed class Wall
    {
        private readonly Vector3[] _middle;
        private readonly Vector3[] _across;
        private readonly double[] _reach;

        public int Bounded { get; }

        private Wall(Vector3[] middle, Vector3[] across, double[] reach)
        {
            _middle = middle;
            _across = across;
            _reach = reach;
            Bounded = reach.Count(double.IsFinite);
        }

        public static Wall Along(Vector3[] loop, PartingBand? band, PartingLineFairingOptions options, double spacing)
        {
            int n = loop.Length;
            var middle = new Vector3[n];
            var across = new Vector3[n];
            var reach = new double[n];
            Array.Fill(reach, double.PositiveInfinity);

            if (band?.First is null || band.Second is null || options.WallShare <= 0.0 ||
                band.First.Points.Count < 8 || band.Second.Points.Count < 8 || !band.First.IsClosed || !band.Second.IsClosed)
                return new Wall(middle, across, reach);

            var first = band.First.Points.ToArray();
            var second = band.Second.Points.ToArray();

            var width = new double[n];
            for (int i = 0; i < n; i++)
            {
                var a = Closest(loop[i], first);
                var b = Closest(loop[i], second);
                var chord = b - a;

                width[i] = chord.Length;
                middle[i] = (a + b) * 0.5;
                across[i] = width[i] < 1e-9 ? Vector3.Zero : chord / width[i];
            }

            var sorted = (double[])width.Clone();
            Array.Sort(sorted);
            double median = sorted[n / 2];
            if (median < 1e-6) return new Wall(middle, across, reach);

            // The wall is read between the creases as they were detected, so the share the line is
            // held to is a share of the wall that is there. Its width is never taken wider than it
            // was read, but is not taken at its full reading where its neighbours along the loop say
            // the wall is narrower.
            var kernel = Kernel(n, 2.0 * Math.Pow(options.LengthMm / spacing, 4.0), 2.0);
            var broad = Convolve(kernel, Doubled(width.Select(w => new Vector3(w, 0.0, 0.0)).ToArray()));

            for (int i = 0; i < n; i++)
            {
                // A reading far wider than the rest is two crease points that are not across one wall
                // from each other, and says nothing about where the wall is. A narrow one is kept: it
                // is where the rim necks, which is where a line most needs holding, and if it is a
                // misreading the rule below stops it doing harm.
                if (width[i] > median * BelievedWidthRatio) continue;

                // Never drawn inside where the trace already is. The bound is there to stop the fair
                // curve cutting across a bend, not to centre the line again: the stages before this
                // one placed it by their own reading of the wall, and where that differs from this
                // reading - where two creases run together, at a horn's tip - a bound that insisted
                // would drag the line sideways by the difference and put a kink at each end of it.
                double traced = Math.Abs((loop[i] - middle[i]).Dot(across[i]));
                double share = Math.Max(options.WallShare * Math.Min(width[i], broad[i].X) * 0.5, NarrowestBoundMm);

                // The narrowest bound is still not drawn past the creases themselves, unless more than
                // the whole wall was asked for.
                if (options.WallShare <= 1.0) share = Math.Min(share, width[i] * 0.5);

                reach[i] = Math.Max(share, traced);
            }

            return new Wall(middle, across, reach);
        }

        /// <summary>The point brought back inside the wall's bound, along the direction across the wall.</summary>
        public Vector3 Hold(int i, Vector3 point)
        {
            if (!double.IsFinite(_reach[i])) return point;

            double off = (point - _middle[i]).Dot(_across[i]);
            if (Math.Abs(off) <= _reach[i]) return point;

            return point - (_across[i] * (off - (Math.Sign(off) * _reach[i])));
        }

        public bool IsAtBound(int i, Vector3 point) =>
            double.IsFinite(_reach[i]) &&
            Math.Abs((point - _middle[i]).Dot(_across[i])) >= _reach[i] - 0.02;
    }

    // ---------------------------------------------------------------- helpers

    private static Vector3 Closest(Vector3 from, Vector3[] closedLoop)
    {
        int n = closedLoop.Length;
        var best = from;
        double bestSquared = double.MaxValue;

        for (int i = 0; i < n; i++)
        {
            var a = closedLoop[i];
            var ab = closedLoop[(i + 1) % n] - a;

            double lengthSquared = ab.LengthSquared;
            double t = lengthSquared < 1e-12 ? 0.0 : Math.Clamp((from - a).Dot(ab) / lengthSquared, 0.0, 1.0);

            var on = a + (ab * t);
            double squared = from.DistanceSquared(on);
            if (squared >= bestSquared) continue;

            bestSquared = squared;
            best = on;
        }

        return best;
    }

    /// <summary>A closed curve as <paramref name="count"/> points evenly spaced along its length.</summary>
    private static Vector3[] Resample(Vector3[] points, int count)
    {
        int n = points.Length;
        var cumulative = new double[n + 1];
        for (int i = 0; i < n; i++)
            cumulative[i + 1] = cumulative[i] + points[i].DistanceTo(points[(i + 1) % n]);

        double perimeter = cumulative[n];
        var result = new Vector3[count];

        int segment = 0;
        for (int k = 0; k < count; k++)
        {
            double target = perimeter * k / count;
            while (segment < n - 1 && cumulative[segment + 1] < target) segment++;

            double span = cumulative[segment + 1] - cumulative[segment];
            double t = span > 1e-9 ? Math.Clamp((target - cumulative[segment]) / span, 0.0, 1.0) : 0.0;
            result[k] = points[segment].LerpTo(points[(segment + 1) % n], t);
        }

        return result;
    }

    private static PartingBand? Nearest(IReadOnlyList<Vector3> loop, IReadOnlyList<PartingBand>? bands)
    {
        if (bands is null || bands.Count == 0) return null;

        var best = bands[0];
        double bestDistance = double.MaxValue;

        foreach (var band in bands)
        {
            double total = 0.0;
            int taken = 0;

            for (int i = 0; i < loop.Count; i += Math.Max(loop.Count / 16, 1))
            {
                total += Math.Min(
                    PartingBand.Closest(loop[i], band.First).Distance,
                    PartingBand.Closest(loop[i], band.Second).Distance);
                taken++;
            }

            double mean = taken == 0 ? double.MaxValue : total / taken;
            if (mean >= bestDistance) continue;

            bestDistance = mean;
            best = band;
        }

        return best;
    }
}
