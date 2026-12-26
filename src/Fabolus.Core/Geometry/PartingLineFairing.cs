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
    ///
    /// <para>
    /// The wall, the share of it and where the trace was are all those of the place a point is, not of
    /// the place it was traced: a fair curve shortens a spike by sliding points along the rim, and a
    /// point that has slid is beside another piece of wall. And up to a share of one, a point is not
    /// left outside the two creases beside it, unless the trace had it there and it could not be
    /// brought in.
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

    /// <summary>
    /// The longest step backwards that is closed up, in mm; zero, the default, leaves every step as it
    /// is. Seen along the outer loop's own best-fit normal a line goes once round its centroid, and
    /// where it climbs steeply a sample can land a fraction of a millimetre behind the one before it.
    /// The two samples of such a step are moved apart along the line until the second is level with
    /// the first.
    ///
    /// <para>
    /// A surface swept outward from the line folds over on itself along the whole of such a step,
    /// however short it is, and the only other way to be rid of the fold is to look at the line from
    /// somewhere else: on one saved body a step of 0.4 mm moved the pull axis thirteen degrees. A
    /// step longer than this is the shape of the line - a horseshoe runs backwards for most of a turn
    /// - and is left alone.
    /// </para>
    /// </summary>
    public double BackwardStepMm { get; init; }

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

    /// <summary>Outside the wall by less than this, in mm, a point is in it.</summary>
    private const double WallSettledMm = 1e-4;

    /// <summary>
    /// How many times the way from a point outside its wall to the middle of that wall is halved to
    /// find where it comes inside: to a sixty-fourth of the way, a few hundredths of a millimetre.
    /// </summary>
    private const int Halvings = 6;

    /// <summary>
    /// How far along the rim from where it was traced a point is looked for, in mm. Further than any
    /// point has been seen to slide.
    /// </summary>
    private const double SlideMm = 3.0;

    /// <summary>Fairs every loop of a line against the rim wall each one runs in.</summary>
    public static PartingLine Fair(
        PartingLine line, IReadOnlyList<PartingBand> bands, PartingLineFairingOptions? options = null,
        ISurfaceProjector? projector = null)
    {
        if (line is null) return line!;

        options ??= PartingLineFairingOptions.Default;

        var faired = new List<IReadOnlyList<Vector3>>(line.Loops.Count);
        foreach (var loop in line.Loops)
            faired.Add(Fair(loop.ToArray(), Nearest(loop, bands), out _, options, projector));

        // The outer loop is the one a pull axis is read from and a surface is swept round.
        if (options.BackwardStepMm > 0.0 && faired.Count > 0)
            faired[0] = WithoutBackwardSteps(faired[0], options.BackwardStepMm, options.SurfaceToleranceMm > 0.0 ? null : projector, out _);

        return new PartingLine(faired);
    }

    /// <summary>How far past level the two ends of a closed step are put, in mm, so that they stay past it.</summary>
    private const double PastLevelMm = 0.05;

    /// <summary>How finely the place where a step backwards closes is looked for along the line, in mm.</summary>
    private const double CloseStepMm = 0.05;

    /// <summary>
    /// A closed loop with its short backward steps closed up - see
    /// <see cref="PartingLineFairingOptions.BackwardStepMm"/>. Backwards is round the loop's centroid
    /// as seen along its best-fit normal, against the way the loop as a whole goes.
    ///
    /// <para>
    /// A step is closed by moving its two samples apart along the line they are on - the first back
    /// the way it came, the second on - by the same distance, and no further than it takes for the
    /// second to be level with the first. The line between them is then one longer step that does not
    /// go backwards. The <see cref="SpacedWith"/> samples either side make room along the line they
    /// already draw - each step gives up length in proportion to what it has over the shortest a
    /// step may be - so that no step is left short, and nothing further off is touched.
    /// </para>
    ///
    /// <para>
    /// A step that will not close this way is left: one among others that go backwards, or one whose
    /// samples would have to go further than the room the samples beside them leave.
    /// </para>
    /// </summary>
    /// <param name="projector">Puts each moved sample back on the body, or null to leave it on the line it was moved along.</param>
    /// <param name="closed">How many steps were closed.</param>
    public static IReadOnlyList<Vector3> WithoutBackwardSteps(
        IReadOnlyList<Vector3> loop, double longestMm, ISurfaceProjector? projector, out int closed)
    {
        closed = 0;
        int n = loop.Count;
        if (n < 4 * (SpacedWith + 1) || longestMm <= 0.0) return loop;

        var normal = PartingAxisFit.FittedNormal(loop);
        if (normal == Vector3.Zero) return loop;

        var u = Math.Abs(normal.X) < 0.9 ? normal.Cross(Vector3.UnitX).Normalize() : normal.Cross(Vector3.UnitY).Normalize();
        var v = normal.Cross(u);

        var points = loop.ToArray();
        var centre = Vector3.Zero;
        double perimeter = 0.0;
        for (int i = 0; i < n; i++)
        {
            centre += points[i];
            perimeter += points[i].DistanceTo(points[(i + 1) % n]);
        }

        centre /= n;
        double shortest = ShortestStepShare * perimeter / n;

        double Bearing(Vector3 p) => Math.Atan2((p - centre).Dot(v), (p - centre).Dot(u));
        static double Wrap(double angle) => angle - (Math.Tau * Math.Round(angle / Math.Tau));

        double turning = 0.0;
        for (int i = 0; i < n; i++) turning += Wrap(Bearing(points[(i + 1) % n]) - Bearing(points[i]));
        double way = turning >= 0.0 ? 1.0 : -1.0;

        double Forward(Vector3 from, Vector3 to) => way * Wrap(Bearing(to) - Bearing(from));
        int At(int i) => ((i % n) + n) % n;

        const int reach = SpacedWith;
        var before = new Vector3[reach + 1];
        var after = new Vector3[reach + 1];
        var run = new Vector3[(2 * reach) + 2];

        for (int pass = 0; pass < 4; pass++)
        {
            bool any = false;
            for (int i = 0; i < n; i++)
            {
                int j = At(i + 1);
                double step = Forward(points[i], points[j]);
                if (step >= 0.0) continue;

                var arm = points[j] - centre;
                double radius = Math.Sqrt(Math.Pow(arm.Dot(u), 2.0) + Math.Pow(arm.Dot(v), 2.0));
                if (radius < 1e-6 || -step * radius > longestMm) continue;

                // The line either side of the step, each read away from it: before[0] is the step's
                // first sample and before[reach] the last sample left alone that way.
                for (int k = 0; k <= reach; k++)
                {
                    before[k] = points[At(i - k)];
                    after[k] = points[At(j + k)];
                }

                double room = Math.Min(Room(before, shortest), Room(after, shortest));
                double level = PastLevelMm / radius;

                bool done = false;
                for (double apart = CloseStepMm; apart <= room && !done; apart += CloseStepMm)
                {
                    // run: the samples from the one left alone before the step to the one left alone
                    // after it, in the loop's own order.
                    for (int k = 0; k < reach; k++)
                    {
                        run[reach - k] = OnTheBody(MovedAlong(before, apart, k, shortest));
                        run[reach + 1 + k] = OnTheBody(MovedAlong(after, apart, k, shortest));
                    }

                    run[0] = before[reach];
                    run[^1] = after[reach];

                    if (Forward(run[reach], run[reach + 1]) < level) continue;

                    done = true;
                    for (int k = 0; k + 1 < run.Length && done; k++) done = Forward(run[k], run[k + 1]) > 0.0;
                }

                if (!done) continue;

                for (int k = 0; k < reach; k++)
                {
                    points[At(i - k)] = run[reach - k];
                    points[At(j + k)] = run[reach + 1 + k];
                }

                closed++;
                any = true;
            }

            if (!any) break;
        }

        return closed == 0 ? loop : points;

        Vector3 OnTheBody(Vector3 point) => projector is null ? point : projector.Project(point);

        // How far the first sample of a stretch can be moved along it: what its steps have between
        // them over the shortest a step may be.
        static double Room(Vector3[] line, double shortest)
        {
            double room = 0.0;
            for (int k = 0; k + 1 < line.Length; k++) room += Math.Max(0.0, line[k].DistanceTo(line[k + 1]) - shortest);
            return room;
        }

        // Where sample k of a stretch goes when its first sample is moved `apart` along it and its
        // last stays: every step gives up length in proportion to what it has over the shortest.
        static Vector3 MovedAlong(Vector3[] line, double apart, int k, double shortest)
        {
            double room = Room(line, shortest);
            if (room <= 0.0) return line[k];

            double target = apart;
            for (int s = 0; s < k; s++)
            {
                double piece = line[s].DistanceTo(line[s + 1]);
                target += piece - (apart * Math.Max(0.0, piece - shortest) / room);
            }

            for (int s = 0; s + 1 < line.Length; s++)
            {
                double piece = line[s].DistanceTo(line[s + 1]);
                if (target <= piece || s + 2 == line.Length)
                    return piece < 1e-12 ? line[s] : line[s].LerpTo(line[s + 1], Math.Min(1.0, target / piece));

                target -= piece;
            }

            return line[^1];
        }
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

            return Within(i, point, tolerance);
        }

        // The share is of the wall as it was read at each traced point, and between two of those the
        // wall is taken to run evenly. Where it does not - a rim that necks to a third of its width in
        // two millimetres - a point inside its share can still be outside the creases, so those are
        // looked at themselves, and a point outside them is brought back toward the middle of the wall
        // until it is not. The middle is inside whatever the creases do, so this always ends, and
        // never by more than half the wall.
        Vector3 Within(int i, Vector3 point, double tolerance)
        {
            if (wall.Outside(i, point) <= WallSettledMm) return point;

            var middle = wall.Middle(i, point);
            if (projector is not null) middle = Place(middle, tolerance);
            if (wall.Outside(i, middle) > WallSettledMm) return point;

            double low = 0.0, high = 1.0;
            var kept = middle;
            for (int halving = 0; halving < Halvings; halving++)
            {
                double share = (low + high) * 0.5;
                var tried = point + ((middle - point) * share);
                if (projector is not null) tried = Place(tried, tolerance);

                if (wall.Outside(i, tried) <= WallSettledMm)
                {
                    high = share;
                    kept = tried;
                }
                else
                {
                    low = share;
                }
            }

            return kept;
        }

        var fair = Solve(loop, stiffness, (i, p, near) => Hold(i, p, near, fitTolerance), options.MaxIterations, out int iterations);

        // Put back to where the caller allows. With nothing allowed off the surface this is the fair
        // curve's nearest point on the facets. A line faired on the facets, and one that floats, are
        // already where they may be, and this changes nothing.
        var result = new Vector3[n];
        for (int i = 0; i < n; i++)
            result[i] = projector is null ? fair[i] : Place(fair[i], keptTolerance);

        // Handed on with no step much shorter than the rest. Where the line turns a corner of the body
        // the points gather - three of them in a millimetre on a loop spaced at one and a half - and a
        // surface built out from the line a sample at a time folds on edges that short. The stretch
        // they gathered in is walked again at equal steps, and each point of it put back on the skin
        // and inside the wall as before. The rest of the loop is not touched.
        foreach (int i in SpacedOut(result, spacing))
        {
            if (projector is not null) result[i] = Place(result[i], keptTolerance);
            result[i] = Within(i, result[i], keptTolerance);
        }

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
    /// The rim wall along a loop: at each traced point its middle, the direction across it and how far
    /// either side of the middle the line may go, and between two traced points all three taken to run
    /// evenly from one to the next.
    ///
    /// <para>
    /// A point is held to the wall where it is, which is not always where it was traced. A fair curve
    /// shortens a spike by sliding its points along the rim as well as across it, and on one rim of
    /// the saved bodies four points slid a millimetre or two from where the wall is five wide to where
    /// it necks to under two. Held to the wall they were traced in, they sat well inside that wall's
    /// bound and outside the wall they had arrived at.
    /// </para>
    /// </summary>
    private sealed class Wall
    {
        private readonly Vector3[] _middle;
        private readonly Vector3[] _across;
        private readonly double[] _reach;

        // What a point is found along: the loop as it was traced.
        private readonly Vector3[] _along;
        private readonly int _slide;

        private readonly Crease? _first;
        private readonly Crease? _second;
        private readonly double _believedMm;

        public int Bounded { get; }

        private Wall(
            Vector3[] middle, Vector3[] across, double[] reach, Vector3[]? along = null, int slide = 0,
            Crease? first = null, Crease? second = null, double believedMm = 0.0)
        {
            _middle = middle;
            _across = across;
            _reach = reach;
            _along = along ?? [];
            _slide = slide;
            _first = first;
            _second = second;
            _believedMm = believedMm;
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

            var first = new Crease(band.First.Points.ToArray(), loop, SlideMm);
            var second = new Crease(band.Second.Points.ToArray(), loop, SlideMm);

            var width = new double[n];
            for (int i = 0; i < n; i++)
            {
                var a = first.Closest(i, loop[i]);
                var b = second.Closest(i, loop[i]);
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

            int slide = Math.Min((int)Math.Ceiling(SlideMm / Math.Max(spacing, 1e-6)) + 1, (n - 1) / 2);
            // More than the whole wall asked for is leave to go outside it, and the creases are not
            // looked at again.
            return options.WallShare <= 1.0
                ? new Wall(middle, across, reach, loop, slide, first, second, median * BelievedWidthRatio)
                : new Wall(middle, across, reach, loop, slide);
        }

        /// <summary>
        /// Which two traced points <paramref name="point"/> is now between, and how far from the first
        /// to the second: the nearest place on the loop within the stretch point <paramref name="i"/>
        /// can have slid along.
        /// </summary>
        private (int From, int To, double Share) Beside(int i, Vector3 point)
        {
            int n = _reach.Length;
            if (_along.Length != n || _slide == 0) return (i, i, 0.0);

            int from = i, to = i;
            double share = 0.0, best = double.MaxValue;

            for (int k = -_slide; k < _slide; k++)
            {
                int a = (((i + k) % n) + n) % n;
                int b = (a + 1) % n;

                var ab = _along[b] - _along[a];
                double lengthSquared = ab.LengthSquared;
                double t = lengthSquared < 1e-12 ? 0.0 : Math.Clamp((point - _along[a]).Dot(ab) / lengthSquared, 0.0, 1.0);

                double squared = point.DistanceSquared(_along[a] + (ab * t));
                if (squared >= best) continue;

                best = squared;
                (from, to, share) = (a, b, t);
            }

            return (from, to, share);
        }

        /// <summary>The wall where <paramref name="point"/> is. False where it is not known there.</summary>
        private bool Read(int i, Vector3 point, out Vector3 middle, out Vector3 across, out double reach)
        {
            var (from, to, share) = Beside(i, point);

            middle = _middle[from].LerpTo(_middle[to], share);
            across = _across[from].LerpTo(_across[to], share);
            reach = _reach[from] + ((_reach[to] - _reach[from]) * share);

            double length = across.Length;
            if (!double.IsFinite(_reach[from]) || !double.IsFinite(_reach[to]) || length < 1e-9) return false;

            across /= length;
            return true;
        }

        /// <summary>The point brought back inside the wall's bound, along the direction across the wall.</summary>
        public Vector3 Hold(int i, Vector3 point)
        {
            if (!Read(i, point, out var middle, out var across, out double reach)) return point;

            double off = (point - middle).Dot(across);
            if (Math.Abs(off) <= reach) return point;

            return point - (across * (off - (Math.Sign(off) * reach)));
        }

        /// <summary>
        /// The middle of the wall where <paramref name="point"/> is: half way between the nearest
        /// points of the two creases, where those are looked at.
        /// </summary>
        public Vector3 Middle(int i, Vector3 point)
        {
            if (_first is not null && _second is not null)
                return (_first.Closest(i, point) + _second.Closest(i, point)) * 0.5;

            var (from, to, share) = Beside(i, point);
            return _middle[from].LerpTo(_middle[to], share);
        }

        /// <summary>
        /// How far outside the two creases beside it <paramref name="point"/> is, in mm along the
        /// chord between their nearest points: negative inside. Not outside at all where the creases
        /// are not looked at, or where the two nearest crease points are too far apart to be across
        /// one wall from each other.
        /// </summary>
        public double Outside(int i, Vector3 point)
        {
            if (_first is null || _second is null) return double.NegativeInfinity;

            var a = _first.Closest(i, point);
            var chord = _second.Closest(i, point) - a;

            double width = chord.Length;
            if (width > _believedMm || width < 1e-9) return double.NegativeInfinity;

            double along = (point - a).Dot(chord) / width;
            return Math.Max(-along, along - width);
        }

        public bool IsAtBound(int i, Vector3 point) =>
            Read(i, point, out var middle, out var across, out double reach) &&
            Math.Abs((point - middle).Dot(across)) >= reach - 0.02;
    }

    /// <summary>
    /// One crease of a rim wall, asked again and again for its nearest point to each point of a loop
    /// as that point moves. Every answer is the nearest point of the whole crease; the short lists are
    /// only how it is found without looking at all of it each time.
    /// </summary>
    private sealed class Crease
    {
        private readonly Vector3[] _points;
        private readonly Vector3[] _from;
        private readonly int[][] _near;
        private readonly int[] _all;
        private readonly double _slideSquared;

        /// <param name="closedLoop">The crease.</param>
        /// <param name="from">Where each point that will ask starts.</param>
        /// <param name="slideMm">How far from its start a point may be and still be answered from its short list.</param>
        public Crease(Vector3[] closedLoop, Vector3[] from, double slideMm)
        {
            _points = closedLoop;
            _from = from;
            _slideSquared = slideMm * slideMm;

            int m = closedLoop.Length;
            _all = Enumerable.Range(0, m).ToArray();
            _near = new int[from.Length][];

            // A point within slideMm of its start is no further from the crease than its start was
            // plus slideMm, so the segment nearest it is within that plus slideMm again of the start.
            var distance = new double[m];
            var kept = new List<int>();
            for (int i = 0; i < from.Length; i++)
            {
                double least = double.MaxValue;
                for (int s = 0; s < m; s++)
                {
                    distance[s] = Math.Sqrt(from[i].DistanceSquared(On(from[i], s)));
                    least = Math.Min(least, distance[s]);
                }

                double within = least + (2.0 * slideMm) + 1e-9;
                kept.Clear();
                for (int s = 0; s < m; s++)
                    if (distance[s] <= within) kept.Add(s);

                _near[i] = kept.ToArray();
            }
        }

        /// <summary>The crease's nearest point to <paramref name="from"/>, which is where point <paramref name="i"/> now is.</summary>
        public Vector3 Closest(int i, Vector3 from)
        {
            var segments = from.DistanceSquared(_from[i]) <= _slideSquared ? _near[i] : _all;

            var best = from;
            double bestSquared = double.MaxValue;
            foreach (int s in segments)
            {
                var on = On(from, s);
                double squared = from.DistanceSquared(on);
                if (squared >= bestSquared) continue;

                bestSquared = squared;
                best = on;
            }

            return best;
        }

        private Vector3 On(Vector3 from, int segment)
        {
            var a = _points[segment];
            var ab = _points[(segment + 1) % _points.Length] - a;

            double lengthSquared = ab.LengthSquared;
            double t = lengthSquared < 1e-12 ? 0.0 : Math.Clamp((from - a).Dot(ab) / lengthSquared, 0.0, 1.0);
            return a + (ab * t);
        }
    }

    // ---------------------------------------------------------------- helpers

    /// <summary>
    /// The shortest step a loop may be handed on with, as a share of its spacing. A stretch with a
    /// shorter one in it is spaced out again.
    /// </summary>
    private const double ShortestStepShare = 0.6;

    /// <summary>
    /// How many steps either side of a short one are spaced out with it: enough of the loop for the
    /// points that gathered to have somewhere to go.
    /// </summary>
    private const int SpacedWith = 3;

    /// <summary>
    /// Spaces out, in place, each stretch of the closed loop that has a step shorter than
    /// <see cref="ShortestStepShare"/> of <paramref name="spacing"/> in it: the points inside the
    /// stretch are put at equal steps along the line the stretch already draws, and its two ends stay
    /// where they are. Returns the points that were moved.
    /// </summary>
    private static List<int> SpacedOut(Vector3[] points, double spacing)
    {
        int n = points.Length;
        var moved = new List<int>();

        // The steps to be evened: each short one, and those either side of it.
        var marked = new bool[n];
        bool any = false;
        for (int i = 0; i < n; i++)
        {
            if (points[i].DistanceTo(points[(i + 1) % n]) >= ShortestStepShare * spacing) continue;

            any = true;
            for (int k = -SpacedWith; k <= SpacedWith; k++) marked[((i + k) % n + n) % n] = true;
        }

        if (!any) return moved;

        // A step that is not marked, to start the walk round from; with none, the whole loop is one
        // stretch with no ends to keep.
        int start = Array.IndexOf(marked, false);
        if (start < 0)
        {
            var even = Resample(points, n);
            for (int i = 0; i < n; i++)
            {
                points[i] = even[i];
                moved.Add(i);
            }

            return moved;
        }

        var before = (Vector3[])points.Clone();
        int at = 1;
        while (at <= n)
        {
            int first = (start + at) % n;
            if (!marked[first])
            {
                at++;
                continue;
            }

            // Steps first .. first + count - 1 are marked: points first .. first + count, ends kept.
            int count = 0;
            while (marked[(first + count) % n]) count++;

            var along = new double[count + 1];
            for (int k = 0; k < count; k++)
                along[k + 1] = along[k] + before[(first + k) % n].DistanceTo(before[(first + k + 1) % n]);

            int segment = 0;
            for (int k = 1; k < count; k++)
            {
                double target = along[count] * k / count;
                while (segment < count - 1 && along[segment + 1] < target) segment++;

                double length = along[segment + 1] - along[segment];
                double share = length < 1e-12 ? 0.0 : (target - along[segment]) / length;
                int index = (first + k) % n;
                points[index] = before[(first + segment) % n].LerpTo(before[(first + segment + 1) % n], share);
                moved.Add(index);
            }

            at += count;
        }

        return moved;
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
