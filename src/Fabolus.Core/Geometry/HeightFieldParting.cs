using BasicResults;
using System.Collections.Immutable;
using GeometryEngine.Core.Geometry;

namespace Fabolus.Core.Geometry;

/// <summary>What the height-field parting surface is asked for - see <see cref="HeightFieldParting"/>.</summary>
public sealed record HeightFieldOptions
{
    /// <summary>Spacing of the grid the surface is solved and meshed on, in mm.</summary>
    public double CellMm { get; init; } = 1.0;

    /// <summary>
    /// The slope, in degrees off level, past which steepness is charged heavily. Below it the surface
    /// is a plain membrane; a climb that would go past it is spread out over more of the face instead,
    /// as far as what the surface is held to allows. 90 and above charges nothing.
    /// </summary>
    public double MaxSlopeDeg { get; init; } = 90.0;

    /// <summary>
    /// Whether the surface is held to the parting line and inside the body's two skins however steep
    /// that makes it. Off, the hold is limited to the pull of a bend at <see cref="MaxSlopeDeg"/>, so
    /// where holding on would be steeper the surface lets go and cuts across the body there: the halves
    /// then part off the line that was traced.
    /// </summary>
    public bool HoldLine { get; init; } = true;

    /// <summary>
    /// How far above or below the parting line's height at the nearest point of the line a node beside
    /// it may sit, in mm; null for no closer than the range of heights the line has within a cell of
    /// the node, which is the loosest the hold gets.
    ///
    /// <para>
    /// Null lets the surface round off what the line does within a cell - its jitter, and the corners
    /// of a climb - so the mating face is a little flatter and the body is parted a little off the
    /// line. Zero holds the surface to the line itself: the body is parted on it, and the face beside
    /// it is exactly as steep as the line.
    /// </para>
    /// </summary>
    public double? LineToleranceMm { get; init; }

    /// <summary>
    /// How far inside the body the surface keeps from the skin it runs under or over, in mm, wherever
    /// the body is thick enough to allow it. What stops the surface lying along a flat face.
    /// </summary>
    public double InsideMm { get; init; } = 0.5;

    /// <summary>
    /// Whether the parting line is part of the surface's own mesh: its points vertices and its segments
    /// edges, at the heights it was traced at.
    ///
    /// <para>
    /// Off, the surface is the grid alone, and all a grid can say about a line that runs between its
    /// nodes is that the nodes beside it lie within the heights the line has near them. The edge the
    /// mating face meets the cavity by is then wherever the grid's facets happen to cross the body's
    /// skin: beside the line, in steps a cell long. On, that edge is the line. Where two stretches of the
    /// line pass over one another no surface with one height at a point can carry both, and those
    /// stretches are left to the grid as before - see <see cref="HeightFieldSeam"/>.
    /// </para>
    /// </summary>
    public bool OnLine { get; init; }

    /// <summary>
    /// The most, in degrees from level, that the surface may be tilted where it leaves the line. Zero
    /// asks for no tilt, whatever the skin does. Only read with <see cref="OnLine"/>.
    ///
    /// <para>
    /// A face that leaves the line the way it runs, beside a skin that lies nearly level across the
    /// line, leaves the half on that side a feather edge against its cavity. The surface is asked to
    /// leave the line at the slope that makes that edge seventy-five degrees: fifteen short of square
    /// to the skin, since such an edge is as sound as a square one and every degree of tilt is height
    /// one half gives up beside the line. Where the plane the surface runs along has that slope
    /// already, or more, nothing is asked; where the skin would take more than this, it is met as far
    /// as this and no further.
    /// </para>
    ///
    /// <para>
    /// And it is asked only where there is mould to tilt into. Along a stretch of the line with less
    /// than four millimetres of the mould round it - to the mould's edge across the axis, to its top
    /// or to its bottom along the axis - nothing is asked, and from there to ten it is asked in part
    /// (<see cref="HeightFieldSeam.LeastRoomMm"/>). A mould with a wall of two millimetres is cut as
    /// it is with no slope asked.
    /// </para>
    /// </summary>
    public double LaunchDeg { get; init; }

    /// <summary>How far from the line, in mm, the tilt of <see cref="LaunchDeg"/> is eased back into the open surface.</summary>
    public double LaunchReachMm { get; init; }

    /// <summary>
    /// The length, in mm, over which what the surface rose or fell by beside the line is given back
    /// past <see cref="LaunchReachMm"/>, or zero to keep it.
    ///
    /// <para>
    /// A surface tilted beside the line and then left to itself keeps the height it gained all the way
    /// to the mould's outside: the tilt is paid for by one half's thin end, and it moves the face at
    /// every channel it used to pass through the middle of. With this set the surface is the one it
    /// would have been with no slope asked, tilted beside the line and held to itself from there on by
    /// a spring that lets the difference die away over this length. Away from the line nothing has
    /// moved.
    /// </para>
    /// </summary>
    public double LaunchBackMm { get; init; }

    /// <summary>
    /// Whether the surface is shaped by the mould it cuts, so that it meets the mould's outer faces
    /// square. Off, the surface is one membrane over the whole grid, and the grid is the box round the
    /// mould's footprint: where nothing holds it the surface lies level across the axis, it goes on
    /// being pulled by whatever it is joined to after it has come out through one of the mould's
    /// faces, and it arrives at each face at whatever slope that leaves it.
    ///
    /// <para>
    /// That is the wrong surface wherever the body stands tilted in its mould, which is whenever the
    /// axis is not square to the direction the mould's outline was carried along to make the block.
    /// Level across the axis, the mating face cuts the block on the slant. It meets the block's two
    /// flat ends at the angle of the tilt and not square, each half runs out to a thin end at one end
    /// of the block, and a thicker wall only makes the thin end longer.
    /// </para>
    ///
    /// <para>
    /// On, two things change. A link between two nodes where the surface is outside the mould weighs
    /// almost nothing, as a link inside the body does, so the mould's own face is the edge of the
    /// membrane and nothing past it has a say. And where nothing holds it the surface no longer lies
    /// level across the axis: it runs along the block (<see cref="HeightFieldParting.RunOf"/>), which
    /// is level sideways and at the angle of the tilt endways. A surface that runs along the block
    /// meets both flat ends square, and is no nearer a side wall at one end of the block than at the
    /// other, so the thin end of each half keeps the wall it started with. The line is still held
    /// where it was; between the line and the mould's faces it is still the membrane, so the turn from
    /// the line's own lie to the block's is the gentlest there is; and how far out the faces are does
    /// not change what the surface does on the way to them.
    /// </para>
    ///
    /// <para>
    /// A mould that is not an outline carried along one direction has no such run, and for it this
    /// only makes the mould's faces the edge of the membrane.
    /// </para>
    /// </summary>
    public bool LeaveSquare { get; init; }

    /// <summary>
    /// Whether, past the ends of the body, the surface runs straight along the block the mould was cut
    /// from. Only read with <see cref="LeaveSquare"/>, and only for a mould that is such a block.
    ///
    /// <para>
    /// Between the body and an end of the block the membrane is free to turn, and where the line
    /// stands at one height under one side of the body and at another under the other it spends that
    /// room levelling the two: the face leans across the block on its way to the end, and comes out
    /// through the end nearer one wall than it left the body. The half on that side is thinner at the
    /// end of the block than it is beside the cavity, by the lean times the distance.
    /// </para>
    ///
    /// <para>
    /// On, a node past the end of the body - further along the block than any of the body is - is
    /// tied along the block and hardly at all across it. Each row is then a string hung from where
    /// the body ends: the face keeps, all the way to the end of the block, the height it has there,
    /// and what was a lean is a turn taken beside the body where the line takes it. Beside the body,
    /// and between two parts of it, nothing changes.
    /// </para>
    ///
    /// <para>
    /// The grid's rows have to run along the block for there to be such a tie to make, and they do
    /// whenever the parting axis has no lean sideways of the block; within ten degrees counts. A block
    /// that lies further askew of the grid is left the membrane it was.
    /// </para>
    /// </summary>
    public bool StraightPastEnds { get; init; }

    public static HeightFieldOptions Default { get; } = new();
}

/// <summary>
/// A parting surface as heights over a regular grid across the axis: node (i, j) sits at
/// <c>U0 + i * Cell</c>, <c>V0 + j * Cell</c> in the plane and <c>Heights[j * Nu + i]</c> along the axis.
/// </summary>
public sealed class HeightFieldGrid
{
    public required Vector3 Axis { get; init; }
    public required Vector3 U { get; init; }
    public required Vector3 V { get; init; }
    public required double U0 { get; init; }
    public required double V0 { get; init; }
    public required double Cell { get; init; }
    public required int Nu { get; init; }
    public required int Nv { get; init; }
    public required double[] Heights { get; init; }

    /// <summary>
    /// The triangles the surface is really made of, when they are not the grid's own two a cell - see
    /// <see cref="HeightFieldOptions.OnLine"/>. Null for the plain grid.
    /// </summary>
    public HeightFieldMesh? Mesh { get; init; }

    /// <summary>
    /// How much of the parting line, in mm across the axis, the surface has as edges of its own mesh,
    /// and how much line there is. Both zero unless the surface was solved with
    /// <see cref="HeightFieldOptions.OnLine"/>; not recovered by <see cref="HeightFieldParting.Read"/>.
    /// </summary>
    public double LineCarriedMm { get; init; }

    public double LineLengthMm { get; init; }

    public Vector3 Point(int i, int j, double height) =>
        (U * (U0 + (i * Cell))) + (V * (V0 + (j * Cell))) + (Axis * height);

    public Vector3 World(double u, double v, double height) => (U * u) + (V * v) + (Axis * height);

    /// <summary>
    /// The surface's height over a point of the plane, on the triangles it is meshed with: each cell is
    /// split along the diagonal from its (i, j) corner to its (i+1, j+1) corner.
    /// </summary>
    public double HeightAt(double u, double v)
    {
        double fi = (u - U0) / Cell, fj = (v - V0) / Cell;
        int i = Math.Clamp((int)Math.Floor(fi), 0, Nu - 2);
        int j = Math.Clamp((int)Math.Floor(fj), 0, Nv - 2);
        double s = Math.Clamp(fi - i, 0.0, 1.0), t = Math.Clamp(fj - j, 0.0, 1.0);

        double a = Heights[(j * Nu) + i], b = Heights[(j * Nu) + i + 1];
        double c = Heights[((j + 1) * Nu) + i + 1], d = Heights[((j + 1) * Nu) + i];
        return s >= t
            ? a + (s * (b - a)) + (t * (c - b))
            : a + (s * (c - d)) + (t * (d - a));
    }
}

/// <summary>
/// A height-field surface that is not the plain grid: the grid's nodes first, in the grid's order, then
/// whatever points were added, and the triangles over all of them, each anticlockwise seen from up the
/// axis. A node the line passes within a hair of may have been moved onto it, so a node's place is read
/// from here and not worked out from its row and column.
/// </summary>
public sealed class HeightFieldMesh
{
    public required double[] U { get; init; }
    public required double[] V { get; init; }
    public required double[] H { get; init; }
    public required int[] Triangles { get; init; }
}

/// <summary>
/// What a height-field surface has to stay between, a grid node at a time: under <see cref="Top"/> and
/// over <see cref="Bottom"/>, each taken over everything within a cell of the node so that it holds for
/// the facets between nodes too. Positive infinity in <see cref="Top"/> and negative infinity in
/// <see cref="Bottom"/> where there is no limit.
///
/// <para>
/// Where a node's ceiling is below its floor the two cannot both be met, and the surface is taken
/// anywhere between them: that is how a parting line is expressed, as a ceiling and a floor at the
/// same height, and it is also what an overhang looks like. Any source of limits will do. The one here
/// reads them off the body's two skins and the line (<see cref="HeightFieldParting.LimitsFromLine"/>).
/// </para>
/// </summary>
public sealed class HeightFieldLimits
{
    public required double[] Top { get; init; }
    public required double[] Bottom { get; init; }

    /// <summary>
    /// Limits that take the place of <see cref="Top"/> and <see cref="Bottom"/> on the finest grid
    /// alone, or null to use those there too. The coarser grids the solve starts from always use
    /// <see cref="Top"/> and <see cref="Bottom"/>, which have the line laid into them and so say where
    /// it is to a grid too coarse to be told any other way.
    /// </summary>
    public double[]? FinestTop { get; init; }

    /// <summary>See <see cref="FinestTop"/>.</summary>
    public double[]? FinestBottom { get; init; }

    /// <summary>
    /// The slope the surface is asked to have at each node, as its rise per mm along U and along V, or
    /// null to ask for none. Asked, not required: the surface is the one whose slope differs least from
    /// this everywhere, which where nothing is asked is the membrane.
    /// </summary>
    public double[]? LeanU { get; init; }

    /// <summary>See <see cref="LeanU"/>.</summary>
    public double[]? LeanV { get; init; }

    /// <summary>
    /// How much of a slope is asked at each node, from nought where none is to one where
    /// <see cref="LeanU"/> and <see cref="LeanV"/> are asked in full, or null where they are asked in
    /// full everywhere. A surface that runs at a slope of its own (<see cref="RunU"/>) keeps that slope
    /// where nothing is asked, and gives it up only as far as something is.
    /// </summary>
    public double[]? LeanShare { get; init; }

    /// <summary>
    /// How hard each node is held to the height it has with no slope asked, as the weight of a spring
    /// to that height beside the node's springs to its neighbours, which weigh one; or null to hold
    /// none. Nought beside the line, where the slope is asked. See <see cref="HeightFieldOptions.LaunchBackMm"/>.
    /// </summary>
    public double[]? Back { get; init; }

    /// <summary>
    /// Where the line cuts the grid: four entries a node, for the links to its neighbours at lower U,
    /// higher U, lower V and higher V, each the fraction of a cell from the node to where the line
    /// crosses that link, or zero where it does not. Null when the line is not in the surface.
    ///
    /// <para>
    /// A link the line crosses does not join the two nodes. Each of them is joined to the line instead,
    /// at the height in <see cref="CutHeight"/> and that much closer, so the surface on either side is
    /// solved up to the line itself and not up to the nearest row of nodes.
    /// </para>
    /// </summary>
    public double[]? CutLength { get; init; }

    /// <summary>The line's height where it crosses each link - see <see cref="CutLength"/>.</summary>
    public double[]? CutHeight { get; init; }

    /// <summary>
    /// The mould's own lowest height over each node, positive infinity where it does not stand over
    /// the node at all, or null to take no account of the mould. With <see cref="MouldHigh"/> it says
    /// where the surface is outside the mould: there it cuts nothing, and a link between two such
    /// nodes is given next to no weight. See <see cref="HeightFieldOptions.LeaveSquare"/>.
    /// </summary>
    public double[]? MouldLow { get; init; }

    /// <summary>The mould's highest height over each node, negative infinity where there is none - see <see cref="MouldLow"/>.</summary>
    public double[]? MouldHigh { get; init; }

    /// <summary>
    /// The nodes past the ends of the body, when the block the mould was cut from runs along the
    /// grid's U: a link along V between two of them weighs next to nothing, so each row of them along
    /// U keeps the height it leaves the body at. Null when the block does not run along U, or when
    /// nothing is asked - see <see cref="HeightFieldOptions.StraightPastEnds"/>.
    /// </summary>
    public bool[]? PastAlongU { get; init; }

    /// <summary>The same where the block runs along V, and the links that weigh next to nothing are those along U - see <see cref="PastAlongU"/>.</summary>
    public bool[]? PastAlongV { get; init; }

    /// <summary>
    /// The slope the surface runs at wherever nothing bends it, as its rise per mm along U; with
    /// <see cref="RunV"/>, which is the same along V. Zero and zero is a surface that lies level across
    /// the axis where it is free, which is the membrane as it always was. Anything else is the same
    /// membrane measured from a plane at that slope: free, it lies along that plane, and it comes up
    /// to every edge it has at that slope.
    /// </summary>
    public double RunU { get; init; }

    /// <summary>See <see cref="RunU"/>.</summary>
    public double RunV { get; init; }
}

/// <summary>
/// The parting surface as a height field over the plane across the axis: one height at every point of
/// the mould's footprint, so the two halves it divides the mould into can always be slid apart along
/// the axis. See <c>PartingMeshSweep.HeightField</c>.
///
/// <para>
/// Every other sweep builds a flange outward from the line and then has to be checked for the three
/// ways it can lock the halves together: a face turned past vertical, the flange lying over itself,
/// and halves that overlap when pulled. A height field cannot do any of them. The half above the
/// surface and the half below it are separated by a graph, and sliding one along the axis only moves
/// it further from the other.
/// </para>
///
/// <para>
/// The surface is found, not swept. The parting line divides the body's surface into two skins, the
/// one the upper half is cast against and the one the lower half is. Over every grid node the surface
/// has to stay under the first and over the second, which inside the body's footprint keeps it inside
/// the body and at the rim brings it through the line. Everywhere those leave it free - the whole of
/// the mating face - it is the membrane stretched between them: the surface of least slope energy,
/// which has no ripple of its own to add.
/// </para>
///
/// <para>
/// Where the line climbs steeply the surface has to climb with it, and that is the one thing a height
/// field cannot flatten without leaving the line. Two options say what is done about it.
/// <see cref="HeightFieldOptions.MaxSlopeDeg"/> charges slope past a limit heavily, which spreads a
/// climb over more of the face but cannot remove one the line itself makes. Turning
/// <see cref="HeightFieldOptions.HoldLine"/> off is the trade made explicit: the pull holding the
/// surface to the line and the skins is limited to what a bend at that slope exerts, so the surface
/// lets go where holding on would be steeper and cuts across the body there instead.
/// </para>
/// </summary>
public static class HeightFieldParting
{
    public static readonly Error LineDoesNotDivideBody = new("Geometry.HeightFieldLineDoesNotDivideBody",
        "The parting line does not divide the body's surface into two skins, so there is no upper and lower " +
        "side for a parting surface to run between. Trace a line that closes round the body.");

    public static readonly Error NotAHeightFieldSurface = new("Geometry.NotAHeightFieldSurface",
        "The parting surface is not the grid the height-field sweep builds, so it cannot be cut with as one. " +
        "Rebuild the parting mesh with the height-field sweep.");

    /// <summary>What an edge between two nodes inside the body weighs against one on the mating face.</summary>
    private const double CavityWeight = 1e-3;

    /// <summary>How much more a slope past the limit is charged than one under it.</summary>
    private const double OverLimitStiffness = 50.0;

    /// <summary>The most nodes the grid is allowed; past it the cell is enlarged rather than the solve refused.</summary>
    private const int MaxNodes = 600_000;

    /// <summary>The coarsest grid the solve starts on, in cells of the finest. A power of two.</summary>
    private const int CoarsestStride = 16;

    internal const byte None = 0, Top = 1, Bottom = 2;

    public static (Vector3 U, Vector3 V) Frame(Vector3 axis)
    {
        var seed = Math.Abs(axis.Dot(Vector3.UnitY)) < 0.9 ? Vector3.UnitY : Vector3.UnitX;
        var u = seed.Cross(axis).Normalize();
        return (u, axis.Cross(u));
    }

    /// <summary>The surface as a mesh - see <see cref="Solve"/> and <see cref="Surface"/>.</summary>
    public static Result<IMesh> Build(
        IGeometryEngine engine, PartingLine line, IMesh body, IMesh? mould, Vector3 axis, HeightFieldOptions options)
    {
        var grid = Solve(engine, line, body, mould, axis, options);
        return grid.IsFailure ? grid.Error : Surface(engine, grid.Value);
    }

    /// <summary>
    /// Solves the surface's heights over a grid covering the mould's footprint - the body's, when there
    /// is no mould - between the limits the parting line and the body's two skins set.
    /// </summary>
    /// <param name="axis">The axis the surface is a height field over. Taken as given, never fitted here.</param>
    public static Result<HeightFieldGrid> Solve(
        IGeometryEngine engine, PartingLine line, IMesh body, IMesh? mould, Vector3 axis, HeightFieldOptions options)
    {
        if (body is null || body.IsEmpty) return MeshErrors.NullSource;
        if (line is null || !line.IsValid) return MeshErrors.InvalidPartingLine;
        if (axis.LengthSquared < 1e-18) return MeshErrors.InvalidPullDirection;

        var layout = Layout(body, mould, axis, options.CellMm);
        var skins = Skins(engine, body, line, layout.Axis);
        if (skins.IsFailure) return skins.Error;

        double start = line.Loops.SelectMany(l => l).Average(p => p.Dot(layout.Axis));
        bool square = options.LeaveSquare && mould is { IsEmpty: false };

        // The block the mould was cut from, and the slope the surface runs at along it: wanted before
        // the line is laid in, since a slope asked at the line is asked against that one.
        var over = square ? MouldOver.Of(mould!, layout) : null;
        var carried = over is null ? null : CarriedAlong(mould!, layout.Axis, Outside(layout, over.Low, over.High, over.LowFace, over.HighFace));
        var run = carried is { } block ? RunOf(block, layout.Axis) : Vector3.Zero;

        var limits = LimitsOf(layout, body, line, skins.Value, options.LineToleranceMm, out var cells);
        var seam = options.OnLine
            ? HeightFieldSeam.Prepare(line, body, skins.Value, layout, options, run.Dot(layout.U), run.Dot(layout.V))
            : null;
        if (seam is not null)
        {
            var room = over is null
                ? null
                : new HeightFieldSeam.MouldRoom(
                    FromTheEdge(layout.Nu, layout.Nv, over.Low, over.High, HeightFieldSeam.FullRoomMm / layout.Cell), over.Low, over.High);
            limits = seam.Hold(limits, cells, room);
        }

        if (over is not null) limits = WithMould(limits, layout, over, carried, run, options.StraightPastEnds);

        var solved = Solve(layout, limits, options, start);

        return seam is null ? solved : seam.Mesh(solved);
    }

    /// <summary>
    /// The grid the surface is solved on, with every height at zero: over everything the tools have to
    /// cut and a little past it, padded to a whole number of the coarsest cells the solve starts from.
    /// </summary>
    public static HeightFieldGrid Layout(IMesh body, IMesh? mould, Vector3 axis, double cellMm)
    {
        axis = axis.Normalize();
        var (u, v) = Frame(axis);

        bool hasMould = mould is { IsEmpty: false };
        double cell = Math.Max(cellMm, 0.05);
        double minU = double.MaxValue, maxU = double.MinValue, minV = double.MaxValue, maxV = double.MinValue;
        foreach (var p in (hasMould ? mould! : body).Vertices)
        {
            double pu = p.Dot(u), pv = p.Dot(v);
            minU = Math.Min(minU, pu); maxU = Math.Max(maxU, pu);
            minV = Math.Min(minV, pv); maxV = Math.Max(maxV, pv);
        }

        double margin = Math.Max(3.0 * cell, hasMould ? 3.0 : 10.0);
        double spanU = maxU - minU + (2.0 * margin), spanV = maxV - minV + (2.0 * margin);
        cell = Math.Max(cell, Math.Sqrt(spanU * spanV / MaxNodes));

        // Padded to a whole number of the coarsest cells, so every level of the solve is the one above
        // it with every other node dropped.
        int cellsU = RoundUp((int)Math.Ceiling(spanU / cell), CoarsestStride);
        int cellsV = RoundUp((int)Math.Ceiling(spanV / cell), CoarsestStride);

        return new HeightFieldGrid
        {
            Axis = axis, U = u, V = v, Cell = cell, Nu = cellsU + 1, Nv = cellsV + 1,
            U0 = (0.5 * (minU + maxU)) - (0.5 * cellsU * cell),
            V0 = (0.5 * (minV + maxV)) - (0.5 * cellsV * cell),
            Heights = new double[(cellsU + 1) * (cellsV + 1)],
        };
    }

    /// <summary>
    /// The limits the parting line sets: the body's surface divided into two skins along it, the upper
    /// one a ceiling and the lower one a floor - see <see cref="HeightFieldLimits"/>.
    /// </summary>
    /// <param name="lineToleranceMm">See <see cref="HeightFieldOptions.LineToleranceMm"/>.</param>
    public static Result<HeightFieldLimits> LimitsFromLine(
        IGeometryEngine engine, HeightFieldGrid layout, IMesh body, PartingLine line, double? lineToleranceMm = null)
    {
        var skins = Skins(engine, body, line, layout.Axis);
        return skins.IsFailure ? skins.Error : LimitsOf(layout, body, line, skins.Value, lineToleranceMm, out _);
    }

    private static HeightFieldLimits LimitsOf(
        HeightFieldGrid layout, IMesh body, PartingLine line, byte[] skins, double? lineToleranceMm, out SkinCells cells)
    {
        var (top, bottom) = Limits(
            body, line, skins, layout.U, layout.V, layout.Axis, layout.U0, layout.V0, layout.Cell, layout.Nu, layout.Nv,
            out cells);
        if (lineToleranceMm is { } tolerance)
            HoldToLine(
                line, layout.U, layout.V, layout.Axis, layout.U0, layout.V0, layout.Cell, layout.Nu, layout.Nv,
                Math.Max(tolerance, 0.0), top, bottom);

        return new HeightFieldLimits { Top = top, Bottom = bottom };
    }

    /// <summary>
    /// Solves the surface between limits supplied by the caller, on the grid <paramref name="layout"/>
    /// describes. This is the solver with nothing of the body or the line in it, so the limits can come
    /// from anywhere that knows which side of the surface a part of the body belongs on.
    /// </summary>
    /// <param name="start">The height the solve starts from, which is what it stays at wherever nothing limits it.</param>
    public static HeightFieldGrid Solve(
        HeightFieldGrid layout, HeightFieldLimits limits, HeightFieldOptions options, double start)
    {
        double slope = options.MaxSlopeDeg >= 89.999
            ? double.PositiveInfinity
            : Math.Tan(Math.Max(options.MaxSlopeDeg, 1.0) * Math.PI / 180.0);

        // A surface that runs at a slope is the level one solved from a plane at that slope: every
        // height that goes in has the plane taken off it, and the answer has it put back.
        bool runs = limits.RunU != 0.0 || limits.RunV != 0.0;
        var asked = runs ? FromThePlane(limits, layout) : limits;
        double inside = Math.Max(options.InsideMm, 0.0);
        double[] heights;
        bool none = asked.LeanShare is { } share && !share.Any(part => part > 0.0);
        if (!none && asked.Back is { } back && asked.LeanU is not null && asked.LeanV is not null)
        {
            // A slope asked and its rise to be given back: the surface as it is with none asked, and
            // then that surface tilted beside the line and held to itself everywhere else.
            var settled = Cascade(layout.Nu, layout.Nv, Unasked(asked), layout.Cell, slope, options.HoldLine, inside, start);
            heights = Tilted(layout.Nu, layout.Nv, asked, settled, back, layout.Cell, slope, options.HoldLine, inside);
        }
        else
        {
            // Nothing asked anywhere, as when the mould's edge is too near the line all the way round,
            // is the surface with no slope asked.
            heights = Cascade(layout.Nu, layout.Nv, none ? Unasked(asked) : asked, layout.Cell, slope, options.HoldLine, inside, start);
        }

        if (runs)
            for (int j = 0; j < layout.Nv; j++)
                for (int i = 0; i < layout.Nu; i++)
                    heights[(j * layout.Nu) + i] += PlaneAt(limits, layout, i, j);

        return new HeightFieldGrid
        {
            Axis = layout.Axis, U = layout.U, V = layout.V, U0 = layout.U0, V0 = layout.V0,
            Cell = layout.Cell, Nu = layout.Nu, Nv = layout.Nv, Heights = heights,
        };
    }

    /// <summary>The limits with no slope asked at the line, and so with the nodes beside the line read as the grid reads them.</summary>
    private static HeightFieldLimits Unasked(HeightFieldLimits limits) => new()
    {
        Top = limits.Top, Bottom = limits.Bottom,
        CutLength = limits.CutLength, CutHeight = limits.CutHeight,
        MouldLow = limits.MouldLow, MouldHigh = limits.MouldHigh, RunU = limits.RunU, RunV = limits.RunV,
        PastAlongU = limits.PastAlongU, PastAlongV = limits.PastAlongV,
    };

    /// <summary>
    /// The sweeps <see cref="Tilted"/> is given. What a slope asked beside the line changes dies away
    /// within a few lengths of <see cref="HeightFieldOptions.LaunchBackMm"/>, and a sweep carries a
    /// change a cell: on the measured moulds the halves are the same after forty sweeps, after a
    /// hundred and after eight hundred, and eight hundred take as long as the solve before them.
    /// </summary>
    private const int TiltSweeps = 100;

    /// <summary>
    /// A settled surface with a slope asked of it beside the line: solved again on the finest grid from
    /// where it lies, every node held to the height it had by a spring of the weight
    /// <paramref name="back"/> gives it. The difference the slope makes dies away from the line over a
    /// few cells, so there is nothing for a coarser grid to do and little for this one.
    /// </summary>
    private static double[] Tilted(
        int nu, int nv, HeightFieldLimits limits, double[] settled, double[] back, double cell, double slope, bool held, double inside)
    {
        var level = Coarsen(nu, nv, limits, 1, inside);
        for (int n = 0; n < level.H.Length; n++)
            level.H[n] = Math.Clamp(settled[n], level.Low[n], level.High[n]);

        level.Anchor = settled;
        level.AnchorWeight = back;
        Relax(level, cell, slope, held, TiltSweeps);
        return level.H;
    }

    /// <summary>The height of the plane a surface runs along (<see cref="HeightFieldLimits.RunU"/>) at a place on the grid, measured in cells; nought at the grid's middle.</summary>
    private static double PlaneAt(HeightFieldLimits limits, HeightFieldGrid layout, double i, double j) =>
        layout.Cell * ((limits.RunU * (i - (0.5 * (layout.Nu - 1)))) + (limits.RunV * (j - (0.5 * (layout.Nv - 1)))));

    /// <summary>The limits as heights over the plane the surface runs along, and the slopes asked as slopes against it.</summary>
    private static HeightFieldLimits FromThePlane(HeightFieldLimits limits, HeightFieldGrid layout)
    {
        int nu = layout.Nu, nv = layout.Nv;
        double[]? Heights(double[]? over)
        {
            if (over is null) return null;

            var moved = new double[over.Length];
            for (int j = 0; j < nv; j++)
                for (int i = 0; i < nu; i++)
                    moved[(j * nu) + i] = over[(j * nu) + i] - PlaneAt(limits, layout, i, j);
            return moved;
        }

        // A slope asked in part is asked against the plane in the same part: where none is asked the
        // surface keeps the plane's own, and is not asked to lie level instead.
        double[]? share = limits.LeanShare;
        double[]? Slopes(double[]? asked, double run)
        {
            if (asked is null) return null;

            var moved = (double[])asked.Clone();
            for (int n = 0; n < moved.Length; n++) moved[n] -= (share is null ? 1.0 : share[n]) * run;
            return moved;
        }

        // Where the line crosses a link it is at its own place, that fraction of a cell from the node.
        double[]? cut = null;
        if (limits.CutHeight is { } cutHeight && limits.CutLength is { } cutLength)
        {
            cut = new double[cutHeight.Length];
            for (int j = 0; j < nv; j++)
                for (int i = 0; i < nu; i++)
                {
                    int c = 4 * ((j * nu) + i);
                    cut[c] = cutHeight[c] - PlaneAt(limits, layout, i - cutLength[c], j);
                    cut[c + 1] = cutHeight[c + 1] - PlaneAt(limits, layout, i + cutLength[c + 1], j);
                    cut[c + 2] = cutHeight[c + 2] - PlaneAt(limits, layout, i, j - cutLength[c + 2]);
                    cut[c + 3] = cutHeight[c + 3] - PlaneAt(limits, layout, i, j + cutLength[c + 3]);
                }
        }

        return new HeightFieldLimits
        {
            Top = Heights(limits.Top)!, Bottom = Heights(limits.Bottom)!,
            FinestTop = Heights(limits.FinestTop), FinestBottom = Heights(limits.FinestBottom),
            LeanU = Slopes(limits.LeanU, limits.RunU), LeanV = Slopes(limits.LeanV, limits.RunV),
            LeanShare = limits.LeanShare, Back = limits.Back,
            CutLength = limits.CutLength, CutHeight = cut,
            MouldLow = Heights(limits.MouldLow), MouldHigh = Heights(limits.MouldHigh),
            PastAlongU = limits.PastAlongU, PastAlongV = limits.PastAlongV,
        };
    }

    /// <summary>
    /// The mould's outside as the axis sees it from either end: the face on top over each node and the
    /// face underneath, each with the number of nodes it is that for. The faces of the cavity are
    /// never either.
    /// </summary>
    private static Dictionary<int, double> Outside(HeightFieldGrid layout, double[] low, double[] high, int[] lowFace, int[] highFace)
    {
        var seen = new Dictionary<int, double>();
        for (int n = 0; n < layout.Nu * layout.Nv; n++)
        {
            if (low[n] > high[n]) continue;

            seen[highFace[n]] = seen.GetValueOrDefault(highFace[n]) + 1.0;
            seen[lowFace[n]] = seen.GetValueOrDefault(lowFace[n]) + 1.0;
        }

        return seen;
    }

    /// <summary>The direction a mould was carried along to make it, as a surface over the grid's axis finds it - see the overload that is given the mould's outside.</summary>
    internal static Vector3? CarriedAlong(IMesh mould, HeightFieldGrid layout)
    {
        var over = MouldOver.Of(mould, layout);
        return CarriedAlong(mould, layout.Axis, Outside(layout, over.Low, over.High, over.LowFace, over.HighFace));
    }

    /// <summary>
    /// The mould as the grid sees it along the axis: over each node its lowest and highest heights,
    /// and the face each belongs to. A node with none of the mould over it has its lowest above its
    /// highest.
    /// </summary>
    private sealed record MouldOver(double[] Low, double[] High, int[] LowFace, int[] HighFace)
    {
        public static MouldOver Of(IMesh mould, HeightFieldGrid layout)
        {
            int count = layout.Nu * layout.Nv;
            var high = new double[count];
            var low = new double[count];
            var highFace = new int[count];
            var lowFace = new int[count];
            Array.Fill(high, double.NegativeInfinity);
            Array.Fill(low, double.PositiveInfinity);
            HeightFieldSeam.OverNodes(mould, layout, (face, node, z) =>
            {
                if (z > high[node]) { high[node] = z; highFace[node] = face; }
                if (z < low[node]) { low[node] = z; lowFace[node] = face; }
            });

            return new MouldOver(low, high, lowFace, highFace);
        }
    }

    /// <summary>
    /// The direction a mould was carried along to make it, when it was made that way: every outer face
    /// of such a mould either lies across that direction, as its two flat ends do, or along it, as its
    /// walls do. Null for a mould that is not such a block. Of several directions that would do, as a
    /// box has three, the one that asks least of a surface over <paramref name="axis"/>.
    /// </summary>
    /// <param name="seen">How much of the mould's outside each face is, by the face: the faces of the cavity are not in it.</param>
    internal static Vector3? CarriedAlong(IMesh mould, Vector3 axis, IReadOnlyDictionary<int, double> seen)
    {
        var vs = mould.Vertices;
        var ts = mould.Triangles;
        var outer = new List<(Vector3 Normal, double Weight)>(seen.Count);
        var byDirection = new Dictionary<(int, int, int), (Vector3 Sum, double Weight)>();
        double total = 0.0;
        foreach (var (f, weight) in seen)
        {
            Vector3 a = vs[ts[3 * f]], b = vs[ts[(3 * f) + 1]], c = vs[ts[(3 * f) + 2]];
            var cross = (b - a).Cross(c - a);
            double length = cross.Length;
            if (length < 1e-12 || weight <= 0.0) continue;

            // One side of every direction, so that the two ends of a block count as one.
            var n = cross / length;
            if (n.X < -1e-6 || (Math.Abs(n.X) <= 1e-6 && (n.Y < -1e-6 || (Math.Abs(n.Y) <= 1e-6 && n.Z < 0.0)))) n *= -1.0;

            outer.Add((n, weight));
            total += weight;

            var key = ((int)Math.Round(n.X * 100.0), (int)Math.Round(n.Y * 100.0), (int)Math.Round(n.Z * 100.0));
            byDirection.TryGetValue(key, out var bin);
            byDirection[key] = (bin.Sum + (n * weight), bin.Weight + weight);
        }

        Vector3? best = null;
        double least = double.PositiveInfinity;
        foreach (var bin in byDirection.Values)
        {
            if (bin.Sum.Length < 1e-12) continue;

            var d = bin.Sum.Normalize();
            double across = 0.0, along = 0.0;
            foreach (var (normal, weight) in outer)
            {
                double dot = Math.Abs(normal.Dot(d));
                if (dot > BlockAcross) across += weight;
                else if (dot < BlockAlong) along += weight;
            }

            if (across <= 0.0 || across + along < BlockShare * total) continue;

            double asked = RunOf(d, axis).Length;
            if (asked < least) (best, least) = (d, asked);
        }

        return best;
    }

    /// <summary>A face lies across a block's direction when its normal is this nearly along it, and along it when its normal is this nearly across; a block is a mould this much of which does one or the other.</summary>
    private const double BlockAcross = 0.9998, BlockAlong = 0.02, BlockShare = 0.98;

    /// <summary>
    /// The slope at which a surface over <paramref name="axis"/> meets every face of a block carried
    /// along <paramref name="carried"/> as nearly square as one slope can, as a vector across the axis
    /// whose length is the rise per mm. Where the axis lies more across the block than along it, that
    /// is the surface that runs along the block: square to both ends, and never nearer a wall for
    /// going further. Where the axis lies more along the block, it is the surface that lies across it:
    /// square to every wall. Either way it is the lesser of the two slopes, and none at all when the
    /// axis is square to the block or along it.
    /// </summary>
    internal static Vector3 RunOf(Vector3 carried, Vector3 axis)
    {
        axis = axis.Normalize();
        double along = carried.Dot(axis);
        var across = carried - (axis * along);
        double length = across.Length;
        if (length < 1e-9 || Math.Abs(along) < 1e-9) return Vector3.Zero;

        return Math.Abs(along) <= length ? across * (along / (length * length)) : across * (-1.0 / along);
    }

    /// <summary>
    /// The limits with the mould in them: where it starts and ends over each node, and the slope the
    /// surface runs at where nothing bends it, which is the lie of the block the mould was cut from
    /// (<see cref="RunOf"/>). See <see cref="HeightFieldOptions.LeaveSquare"/>.
    /// </summary>
    private static HeightFieldLimits WithMould(
        HeightFieldLimits limits, HeightFieldGrid layout, MouldOver over, Vector3? block, Vector3 run, bool straight)
    {
        double[] high = over.High, low = over.Low;
        bool[]? pastAlongU = null, pastAlongV = null;
        if (block is { } carried)
        {
            // The block as the grid sees it, where the axis lies more across it than along it: that is
            // when the surface runs along the block at all.
            double along = carried.Dot(layout.Axis);
            var flat = carried - (layout.Axis * along);
            if (straight && flat.Length >= Math.Abs(along) && flat.Length > 1e-9)
            {
                if (Math.Abs(flat.Dot(layout.U)) >= BlockOnGrid * flat.Length) pastAlongU = PastTheEnds(limits, layout, true);
                else if (Math.Abs(flat.Dot(layout.V)) >= BlockOnGrid * flat.Length) pastAlongV = PastTheEnds(limits, layout, false);
            }
        }

        return new HeightFieldLimits
        {
            Top = limits.Top, Bottom = limits.Bottom, FinestTop = limits.FinestTop, FinestBottom = limits.FinestBottom,
            LeanU = limits.LeanU, LeanV = limits.LeanV, LeanShare = limits.LeanShare, Back = limits.Back,
            CutLength = limits.CutLength, CutHeight = limits.CutHeight,
            PastAlongU = pastAlongU, PastAlongV = pastAlongV,
            MouldLow = low, MouldHigh = high, RunU = run.Dot(layout.U), RunV = run.Dot(layout.V),
        };
    }

    /// <summary>
    /// How far each node is from the nearest node with none of the mould over it, in cells across the
    /// grid, counted no further than <paramref name="most"/>.
    /// </summary>
    internal static double[] FromTheEdge(int nu, int nv, double[] low, double[] high, double most)
    {
        const double diagonal = 1.4142135623730951;
        var away = new double[nu * nv];
        for (int n = 0; n < away.Length; n++) away[n] = low[n] > high[n] ? 0.0 : most;

        void Nearer(int n, int i, int j, double step)
        {
            if (i < 0 || j < 0 || i >= nu || j >= nv) return;
            double by = away[(j * nu) + i] + step;
            if (by < away[n]) away[n] = by;
        }

        for (int j = 0; j < nv; j++)
            for (int i = 0; i < nu; i++)
            {
                int n = (j * nu) + i;
                if (away[n] <= 0.0) continue;
                Nearer(n, i - 1, j, 1.0);
                Nearer(n, i, j - 1, 1.0);
                Nearer(n, i - 1, j - 1, diagonal);
                Nearer(n, i + 1, j - 1, diagonal);
            }

        for (int j = nv - 1; j >= 0; j--)
            for (int i = nu - 1; i >= 0; i--)
            {
                int n = (j * nu) + i;
                if (away[n] <= 0.0) continue;
                Nearer(n, i + 1, j, 1.0);
                Nearer(n, i, j + 1, 1.0);
                Nearer(n, i + 1, j + 1, diagonal);
                Nearer(n, i - 1, j + 1, diagonal);
            }

        return away;
    }

    /// <summary>A block runs along a row of the grid when it is this nearly along it: the cosine of ten degrees.</summary>
    private const double BlockOnGrid = 0.9848;

    /// <summary>What a link across the block weighs between two nodes past the ends of the body, against one along it.</summary>
    private const double PastAcrossWeight = 0.03;

    /// <summary>
    /// The nodes past the ends of the body: those further along the block, either way, than any node
    /// with any of the body over or under it. Rows of the grid that pass beside the body are past its
    /// ends where the rows through it are.
    /// </summary>
    internal static bool[] PastTheEnds(HeightFieldLimits limits, HeightFieldGrid layout, bool alongU)
    {
        int nu = layout.Nu, nv = layout.Nv;
        int rows = alongU ? nv : nu, steps = alongU ? nu : nv;
        int first = int.MaxValue, last = -1;
        for (int r = 0; r < rows; r++)
            for (int k = 0; k < steps; k++)
            {
                int n = alongU ? (r * nu) + k : (k * nu) + r;
                if (double.IsPositiveInfinity(limits.Top[n]) && double.IsNegativeInfinity(limits.Bottom[n])) continue;

                first = Math.Min(first, k);
                last = Math.Max(last, k);
            }

        var past = new bool[nu * nv];
        if (last < 0) return past;

        for (int r = 0; r < rows; r++)
            for (int k = 0; k < steps; k++)
                if (k < first || k > last)
                    past[alongU ? (r * nu) + k : (k * nu) + r] = true;

        return past;
    }

    private static int RoundUp(int value, int multiple) => ((Math.Max(value, 1) + multiple - 1) / multiple) * multiple;

    // ==================================================================== the two skins

    /// <summary>
    /// Which skin each face of the body belongs to: the one the upper half is cast against, the one the
    /// lower half is, or neither.
    ///
    /// <para>
    /// The faces the line runs over are a barrier, joined from one point's face to the next by the
    /// shortest chain across shared edges, and the rest are flooded into components across edges. The
    /// two largest by area are the skins, and the one facing more along the axis is the upper. This is
    /// the division <see cref="SkinBisector"/> makes, for the same reason: it needs nothing of the line
    /// but that it closes, where telling the sides apart by height or by facing needs the line to be
    /// the body's silhouette, which a line traced from its rim wall is not.
    /// </para>
    ///
    /// <para>
    /// Barrier faces and any small island the line cuts off belong to neither. The line itself says
    /// where the surface passes between the skins there.
    /// </para>
    /// </summary>
    private static Result<byte[]> Skins(IGeometryEngine engine, IMesh body, PartingLine line, Vector3 axis)
    {
        var vs = body.Vertices;
        var ts = body.Triangles;
        int faces = ts.Length / 3;

        var edgeFaces = new Dictionary<(int, int), List<int>>(ts.Length);
        for (int f = 0; f < faces; f++)
            for (int k = 0; k < 3; k++)
            {
                var key = Edge(ts[(3 * f) + k], ts[(3 * f) + ((k + 1) % 3)]);
                if (!edgeFaces.TryGetValue(key, out var list)) edgeFaces[key] = list = new List<int>(2);
                list.Add(f);
            }

        var centre = new Vector3[faces];
        var area = new double[faces];
        var facing = new double[faces];
        for (int f = 0; f < faces; f++)
        {
            Vector3 a = vs[ts[3 * f]], b = vs[ts[(3 * f) + 1]], c = vs[ts[(3 * f) + 2]];
            centre[f] = (a + b + c) / 3.0;
            var cross = (b - a).Cross(c - a);
            area[f] = 0.5 * cross.Length;
            facing[f] = 0.5 * cross.Dot(axis);
        }

        var index = engine.Spatial.IndexFor(body);
        if (index.IsFailure) return index.Error;

        var barrier = new bool[faces];
        foreach (var loop in line.Loops)
        {
            var at = new int[loop.Count];
            for (int i = 0; i < loop.Count; i++)
            {
                var hit = index.Value.ClosestPoint(loop[i]);
                at[i] = hit.HasValue && hit.Value.Triangle >= 0 && hit.Value.Triangle < faces ? hit.Value.Triangle : -1;
            }

            for (int i = 0; i < loop.Count; i++)
            {
                int from = at[i], to = at[(i + 1) % loop.Count];
                if (from < 0 || to < 0) continue;

                barrier[from] = barrier[to] = true;
                if (from != to)
                    Chain(from, to, (3.0 * loop[i].DistanceTo(loop[(i + 1) % loop.Count])) + 5.0);
            }
        }

        var label = new int[faces];
        Array.Fill(label, -1);
        var areas = new List<double>();
        var facings = new List<double>();
        var stack = new Stack<int>();
        for (int seed = 0; seed < faces; seed++)
        {
            if (barrier[seed] || label[seed] >= 0) continue;

            int id = areas.Count;
            double total = 0.0, faced = 0.0;
            label[seed] = id;
            stack.Push(seed);
            while (stack.Count > 0)
            {
                int f = stack.Pop();
                total += area[f];
                faced += facing[f];
                foreach (int g in Neighbours(f))
                {
                    if (barrier[g] || label[g] >= 0) continue;
                    label[g] = id;
                    stack.Push(g);
                }
            }

            areas.Add(total);
            facings.Add(faced);
        }

        if (areas.Count < 2) return LineDoesNotDivideBody;

        var order = Enumerable.Range(0, areas.Count).OrderByDescending(i => areas[i]).ToList();
        int first = order[0], second = order[1];

        // A line that leaves the second skin a sliver has not divided the body; it has nicked it.
        if (areas[second] < 0.05 * areas[first]) return LineDoesNotDivideBody;

        int upper = facings[first] / areas[first] >= facings[second] / areas[second] ? first : second;
        int lower = upper == first ? second : first;

        var skin = new byte[faces];
        for (int f = 0; f < faces; f++)
            skin[f] = label[f] == upper ? Top : label[f] == lower ? Bottom : None;
        return skin;

        IEnumerable<int> Neighbours(int f)
        {
            for (int k = 0; k < 3; k++)
                foreach (int g in edgeFaces[Edge(ts[(3 * f) + k], ts[(3 * f) + ((k + 1) % 3)])])
                    if (g != f) yield return g;
        }

        void Chain(int from, int to, double reach)
        {
            var cost = new Dictionary<int, double> { [from] = 0.0 };
            var back = new Dictionary<int, int>();
            var queue = new PriorityQueue<int, double>();
            queue.Enqueue(from, 0.0);
            while (queue.TryDequeue(out int f, out double d))
            {
                if (f == to) break;
                if (d > cost[f] || d > reach) continue;
                foreach (int g in Neighbours(f))
                {
                    double next = d + centre[f].DistanceTo(centre[g]);
                    if (cost.TryGetValue(g, out double seen) && seen <= next) continue;
                    cost[g] = next;
                    back[g] = f;
                    queue.Enqueue(g, next);
                }
            }

            for (int f = to; back.ContainsKey(f); f = back[f]) barrier[f] = true;
        }
    }

    private static (int, int) Edge(int a, int b) => a < b ? (a, b) : (b, a);

    // ==================================================================== what the surface must stay between

    /// <summary>
    /// For every node, the lowest the upper skin comes and the highest the lower skin reaches anywhere
    /// within a cell of it - infinite where there is none.
    ///
    /// <para>
    /// Taken over the node's whole neighbourhood rather than straight above and below it, which is what
    /// makes the limit hold for the surface and not only for its nodes: a facet of the mesh lies between
    /// the heights of its corners, and each corner was kept clear of everything over the facet.
    /// </para>
    ///
    /// <para>
    /// The line is laid in as both skins at once, so where it passes the two limits meet at its height
    /// and the surface goes through it. How closely is <see cref="HoldToLine"/>'s to say.
    /// </para>
    /// </summary>
    private static (double[] Top, double[] Bottom) Limits(
        IMesh body, PartingLine line, byte[] skin, Vector3 u, Vector3 v, Vector3 axis,
        double u0, double v0, double cell, int nu, int nv, out SkinCells cells)
    {
        int cu = nu - 1, cv = nv - 1;
        var cellTop = new double[cu * cv];
        var cellBottom = new double[cu * cv];
        Array.Fill(cellTop, double.PositiveInfinity);
        Array.Fill(cellBottom, double.NegativeInfinity);

        var vs = body.Vertices;
        var ts = body.Triangles;
        Span<double> polygon = stackalloc double[3 * MaxCorners];
        Span<double> scratch = stackalloc double[3 * MaxCorners];
        Span<double> pu = stackalloc double[3], pv = stackalloc double[3], pz = stackalloc double[3];

        for (int f = 0; f < skin.Length; f++)
        {
            if (skin[f] == None) continue;

            for (int k = 0; k < 3; k++)
            {
                var p = vs[ts[(3 * f) + k]];
                pu[k] = p.Dot(u); pv[k] = p.Dot(v); pz[k] = p.Dot(axis);
            }

            int i0 = Math.Clamp((int)Math.Floor((Math.Min(pu[0], Math.Min(pu[1], pu[2])) - u0) / cell), 0, cu - 1);
            int i1 = Math.Clamp((int)Math.Floor((Math.Max(pu[0], Math.Max(pu[1], pu[2])) - u0) / cell), 0, cu - 1);
            int j0 = Math.Clamp((int)Math.Floor((Math.Min(pv[0], Math.Min(pv[1], pv[2])) - v0) / cell), 0, cv - 1);
            int j1 = Math.Clamp((int)Math.Floor((Math.Max(pv[0], Math.Max(pv[1], pv[2])) - v0) / cell), 0, cv - 1);

            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        polygon[3 * k] = pu[k]; polygon[(3 * k) + 1] = pv[k]; polygon[(3 * k) + 2] = pz[k];
                    }

                    double left = u0 + (i * cell), low = v0 + (j * cell);
                    int corners = 3;
                    corners = Clip(polygon, corners, scratch, 1.0, 0.0, -left);
                    corners = Clip(scratch, corners, polygon, -1.0, 0.0, left + cell);
                    corners = Clip(polygon, corners, scratch, 0.0, 1.0, -low);
                    corners = Clip(scratch, corners, polygon, 0.0, -1.0, low + cell);
                    if (corners == 0) continue;

                    double least = double.PositiveInfinity, most = double.NegativeInfinity;
                    for (int k = 0; k < corners; k++)
                    {
                        least = Math.Min(least, polygon[(3 * k) + 2]);
                        most = Math.Max(most, polygon[(3 * k) + 2]);
                    }

                    int c = (j * cu) + i;
                    if (skin[f] == Top) cellTop[c] = Math.Min(cellTop[c], least);
                    else cellBottom[c] = Math.Max(cellBottom[c], most);
                }
        }

        // The skins as they are, before the line is laid into them.
        cells = new SkinCells((double[])cellTop.Clone(), (double[])cellBottom.Clone());

        foreach (var loop in line.Loops)
            for (int k = 0; k < loop.Count; k++)
            {
                Vector3 p = loop[k], q = loop[(k + 1) % loop.Count];
                int steps = Math.Max(1, (int)Math.Ceiling(p.DistanceTo(q) / (0.25 * cell)));
                for (int s = 0; s <= steps; s++)
                {
                    var at = p.LerpTo(q, (double)s / steps);
                    int i = (int)Math.Floor((at.Dot(u) - u0) / cell), j = (int)Math.Floor((at.Dot(v) - v0) / cell);
                    if (i < 0 || j < 0 || i >= cu || j >= cv) continue;

                    double z = at.Dot(axis);
                    int c = (j * cu) + i;
                    cellTop[c] = Math.Min(cellTop[c], z);
                    cellBottom[c] = Math.Max(cellBottom[c], z);
                }
            }

        var top = new double[nu * nv];
        var bottom = new double[nu * nv];
        for (int j = 0; j < nv; j++)
            for (int i = 0; i < nu; i++)
            {
                double least = double.PositiveInfinity, most = double.NegativeInfinity;
                for (int dj = -1; dj <= 0; dj++)
                    for (int di = -1; di <= 0; di++)
                    {
                        int ci = i + di, cj = j + dj;
                        if (ci < 0 || cj < 0 || ci >= cu || cj >= cv) continue;
                        least = Math.Min(least, cellTop[(cj * cu) + ci]);
                        most = Math.Max(most, cellBottom[(cj * cu) + ci]);
                    }

                top[(j * nu) + i] = least;
                bottom[(j * nu) + i] = most;
            }

        return (top, bottom);
    }

    /// <summary>
    /// The lowest the upper skin comes and the highest the lower skin reaches within each cell of the
    /// grid, one entry a cell and one fewer cells than nodes each way; infinite where there is none.
    /// </summary>
    internal sealed record SkinCells(double[] Top, double[] Bottom);

    /// <summary>How far apart along the line, in cells of its footprint, two stretches are before they count as two.</summary>
    private const double OneStretchCells = 4.0;

    /// <summary>
    /// Holds every corner of a cell the line crosses to within <paramref name="tolerance"/> of the
    /// line's height at the point of it nearest that corner, seen along the axis.
    ///
    /// <para>
    /// Laid into the cells, the line only says the surface passes somewhere between the lowest and the
    /// highest it comes within a cell of a node, and where it climbs that is a wide range: the surface
    /// is free to meet the body's skin a fraction of a millimetre off the line anywhere, and more where
    /// the line is steep. Held to the nearest point, a facet whose corners all take their height from
    /// the same stretch of line passes through it to within what the line curves over one cell, and
    /// crosses it level.
    /// </para>
    ///
    /// <para>
    /// Where two separate stretches of line pass within a cell of one node - the line seen along the
    /// axis crossing itself, or two loops one over the other - no single height is on both, and the
    /// node is left free between them as before.
    /// </para>
    /// </summary>
    private static void HoldToLine(
        PartingLine line, Vector3 u, Vector3 v, Vector3 axis, double u0, double v0, double cell, int nu, int nv,
        double tolerance, double[] top, double[] bottom)
    {
        int count = nu * nv;
        var nearest = new double[count];
        Array.Fill(nearest, double.PositiveInfinity);
        var along = new double[count];
        var loopOf = new int[count];
        var low = new double[count];
        var high = new double[count];

        // Twice over the line: first for the nearest point of it to every node, then for whatever
        // other stretch of it passes the node as well.
        for (int pass = 0; pass < 2; pass++)
            for (int l = 0; l < line.Loops.Count; l++)
            {
                var loop = line.Loops[l];
                double round = 0.0;
                for (int k = 0; k < loop.Count; k++)
                {
                    var step = loop[(k + 1) % loop.Count] - loop[k];
                    round += Math.Sqrt((step.Dot(u) * step.Dot(u)) + (step.Dot(v) * step.Dot(v)));
                }

                double travelled = 0.0;
                for (int k = 0; k < loop.Count; k++)
                {
                    Vector3 p = loop[k], q = loop[(k + 1) % loop.Count];
                    double pu = p.Dot(u), pv = p.Dot(v), pz = p.Dot(axis);
                    double du = q.Dot(u) - pu, dv = q.Dot(v) - pv, dz = q.Dot(axis) - pz;
                    double planar = Math.Sqrt((du * du) + (dv * dv));

                    int steps = Math.Max(1, (int)Math.Ceiling(p.DistanceTo(q) / (0.25 * cell)));
                    int lastI = int.MinValue, lastJ = int.MinValue;
                    for (int s = 0; s <= steps; s++)
                    {
                        double f = (double)s / steps;
                        int i = (int)Math.Floor((pu + (f * du) - u0) / cell), j = (int)Math.Floor((pv + (f * dv) - v0) / cell);
                        if (i == lastI && j == lastJ) continue;
                        lastI = i; lastJ = j;
                        if (i < 0 || j < 0 || i >= nu - 1 || j >= nv - 1) continue;

                        for (int corner = 0; corner < 4; corner++)
                        {
                            int ni = i + (corner & 1), nj = j + (corner >> 1);
                            double au = u0 + (ni * cell) - pu, av = v0 + (nj * cell) - pv;
                            double t = planar < 1e-12 ? 0.0 : Math.Clamp(((au * du) + (av * dv)) / (planar * planar), 0.0, 1.0);
                            double offU = au - (t * du), offV = av - (t * dv);
                            double distance = (offU * offU) + (offV * offV);
                            double z = pz + (t * dz), at = travelled + (t * planar);

                            int n = (nj * nu) + ni;
                            if (pass == 0)
                            {
                                if (distance >= nearest[n]) continue;
                                nearest[n] = distance;
                                along[n] = at;
                                loopOf[n] = l;
                                low[n] = high[n] = z;
                            }
                            else
                            {
                                double apart = Math.Abs(at - along[n]);
                                if (loopOf[n] == l && Math.Min(apart, round - apart) <= OneStretchCells * cell) continue;
                                low[n] = Math.Min(low[n], z);
                                high[n] = Math.Max(high[n], z);
                            }
                        }
                    }

                    travelled += planar;
                }
            }

        for (int n = 0; n < count; n++)
        {
            if (double.IsPositiveInfinity(nearest[n])) continue;

            // Never looser than the range the cells already allow, which the nearest point is inside.
            double loosest = Math.Min(top[n], low[n]), highest = Math.Max(bottom[n], high[n]);
            top[n] = Math.Max(loosest, low[n] - tolerance);
            bottom[n] = Math.Min(highest, high[n] + tolerance);
        }
    }

    /// <summary>The most corners a triangle clipped to a triangle or a square can have, with room to spare.</summary>
    private const int MaxCorners = 12;

    /// <summary>
    /// The part of a polygon of (u, v, height) corners where <c>a*u + b*v + c</c> is not negative.
    /// Returns the number of corners written to <paramref name="to"/>.
    /// </summary>
    private static int Clip(ReadOnlySpan<double> from, int corners, Span<double> to, double a, double b, double c)
    {
        int written = 0;
        for (int k = 0; k < corners; k++)
        {
            int n = (k + 1) % corners;
            double pu = from[3 * k], pv = from[(3 * k) + 1], pz = from[(3 * k) + 2];
            double qu = from[3 * n], qv = from[(3 * n) + 1], qz = from[(3 * n) + 2];
            double dp = (a * pu) + (b * pv) + c, dq = (a * qu) + (b * qv) + c;

            if (dp >= 0.0 && written < MaxCorners)
            {
                to[3 * written] = pu; to[(3 * written) + 1] = pv; to[(3 * written) + 2] = pz;
                written++;
            }

            if ((dp >= 0.0) != (dq >= 0.0) && written < MaxCorners)
            {
                double t = dp / (dp - dq);
                to[3 * written] = pu + (t * (qu - pu));
                to[(3 * written) + 1] = pv + (t * (qv - pv));
                to[(3 * written) + 2] = pz + (t * (qz - pz));
                written++;
            }
        }

        return written < 3 ? 0 : written;
    }

    /// <summary>
    /// The heights a node may take, from the two limits over it. Inside a thick body that is the body
    /// less a margin off each skin; inside a thin one, its middle; where the skins cross over - the
    /// upper one lower than the lower one, as at the line and under an overhang - anywhere between them,
    /// since every height there is on the wrong side of one skin by the same total.
    /// </summary>
    internal static (double Low, double High) Allowed(double top, double bottom, double inside)
    {
        bool under = !double.IsPositiveInfinity(top), over = !double.IsNegativeInfinity(bottom);
        if (under && over)
        {
            if (top - bottom >= 2.0 * inside) return (bottom + inside, top - inside);
            if (top >= bottom) return (0.5 * (top + bottom), 0.5 * (top + bottom));
            return (top, bottom);
        }

        if (under) return (double.NegativeInfinity, top - inside);
        if (over) return (bottom + inside, double.PositiveInfinity);
        return (double.NegativeInfinity, double.PositiveInfinity);
    }

    // ==================================================================== the solve

    private sealed class Level
    {
        public required int Nu { get; init; }
        public required int Nv { get; init; }
        public required double[] Top { get; init; }
        public required double[] Bottom { get; init; }
        public required double[] Low { get; init; }
        public required double[] High { get; init; }
        public required double[] H { get; init; }
        public double[]? LeanU { get; init; }
        public double[]? LeanV { get; init; }
        public double[]? CutLength { get; init; }
        public double[]? CutHeight { get; init; }
        public double[]? MouldLow { get; init; }
        public double[]? MouldHigh { get; init; }
        public bool[]? PastAlongU { get; init; }
        public bool[]? PastAlongV { get; init; }

        /// <summary>The height each node is held to by a spring of its own, and the spring's weight; null to hold none.</summary>
        public double[]? Anchor { get; set; }
        public double[]? AnchorWeight { get; set; }
    }

    /// <summary>
    /// Solves coarse to fine: each level starts from the one above it, so the broad shape of the
    /// surface is settled on a grid small enough to settle it quickly and the fine grid only has to
    /// add detail.
    /// </summary>
    private static double[] Cascade(
        int nu, int nv, HeightFieldLimits limits, double cell, double slope, bool held, double inside, double start)
    {
        int stride = CoarsestStride;
        while (stride > 1 && ((nu - 1) / stride < 4 || (nv - 1) / stride < 4)) stride /= 2;

        Level? previous = null;
        for (; stride >= 1; stride /= 2)
        {
            var level = Coarsen(nu, nv, limits, stride, inside);
            if (previous is null) Array.Fill(level.H, start);
            else Prolong(previous, level);

            for (int n = 0; n < level.H.Length; n++)
                level.H[n] = Math.Clamp(level.H[n], level.Low[n], level.High[n]);

            Relax(level, cell * stride, slope, held, stride == 1 ? 800 : 3000);
            previous = level;
        }

        return previous!.H;
    }

    private static Level Coarsen(int nu, int nv, HeightFieldLimits limits, int stride, double inside)
    {
        double[] top = stride == 1 ? limits.FinestTop ?? limits.Top : limits.Top;
        double[] bottom = stride == 1 ? limits.FinestBottom ?? limits.Bottom : limits.Bottom;
        int cu = ((nu - 1) / stride) + 1, cv = ((nv - 1) / stride) + 1;

        // The slope asked for reaches a few millimetres from the line, and where the line cuts a link
        // is a matter of fractions of a cell: only the finest grid can see either. The coarser ones
        // have the line as the limits lay it in, which is near enough to start from.
        var level = new Level
        {
            Nu = cu, Nv = cv,
            Top = new double[cu * cv], Bottom = new double[cu * cv],
            Low = new double[cu * cv], High = new double[cu * cv], H = new double[cu * cv],
            LeanU = stride == 1 ? limits.LeanU : null,
            LeanV = stride == 1 ? limits.LeanV : null,
            CutLength = stride == 1 ? limits.CutLength : null,
            CutHeight = stride == 1 ? limits.CutHeight : null,
            MouldLow = limits.MouldLow is null ? null : new double[cu * cv],
            MouldHigh = limits.MouldHigh is null ? null : new double[cu * cv],
            PastAlongU = limits.PastAlongU is null ? null : new bool[cu * cv],
            PastAlongV = limits.PastAlongV is null ? null : new bool[cu * cv],
        };

        int back = (stride / 2) - 1 + (stride == 1 ? 1 : 0), ahead = stride / 2;
        for (int cj = 0; cj < cv; cj++)
            for (int ci = 0; ci < cu; ci++)
            {
                double least = double.PositiveInfinity, most = double.NegativeInfinity;
                for (int j = Math.Max(0, (cj * stride) - back); j <= Math.Min(nv - 1, (cj * stride) + ahead); j++)
                    for (int i = Math.Max(0, (ci * stride) - back); i <= Math.Min(nu - 1, (ci * stride) + ahead); i++)
                    {
                        least = Math.Min(least, top[(j * nu) + i]);
                        most = Math.Max(most, bottom[(j * nu) + i]);
                    }

                int n = (cj * cu) + ci;
                if (level.MouldLow is not null && level.MouldHigh is not null)
                {
                    int fine = (cj * stride * nu) + (ci * stride);
                    level.MouldLow[n] = limits.MouldLow![fine];
                    level.MouldHigh[n] = limits.MouldHigh![fine];
                }

                if (level.PastAlongU is not null) level.PastAlongU[n] = limits.PastAlongU![(cj * stride * nu) + (ci * stride)];
                if (level.PastAlongV is not null) level.PastAlongV[n] = limits.PastAlongV![(cj * stride * nu) + (ci * stride)];

                level.Top[n] = least;
                level.Bottom[n] = most;
                (level.Low[n], level.High[n]) = Allowed(least, most, inside);
            }

        return level;
    }

    private static void Prolong(Level coarse, Level fine)
    {
        for (int j = 0; j < fine.Nv; j++)
            for (int i = 0; i < fine.Nu; i++)
            {
                int ci = Math.Min(i / 2, coarse.Nu - 1), cj = Math.Min(j / 2, coarse.Nv - 1);
                int ni = Math.Min(ci + (i & 1), coarse.Nu - 1), nj = Math.Min(cj + (j & 1), coarse.Nv - 1);
                fine.H[(j * fine.Nu) + i] = 0.25 * (
                    coarse.H[(cj * coarse.Nu) + ci] + coarse.H[(cj * coarse.Nu) + ni] +
                    coarse.H[(nj * coarse.Nu) + ci] + coarse.H[(nj * coarse.Nu) + ni]);
            }
    }

    /// <summary>
    /// Settles one level: each node in turn is moved to the height that costs least given its
    /// neighbours, back and forth across the grid until nothing moves.
    ///
    /// <para>
    /// What a node pays is a spring to each neighbour, far stiffer past the slope limit when there is
    /// one, and a charge for every millimetre it sits outside its allowed heights. Held, that charge
    /// is unbounded, so the node never leaves them. Not held, it is the pull of a bend at the slope
    /// limit, so a node lets go when holding on would take more than that.
    /// </para>
    ///
    /// <para>
    /// An edge between two nodes inside the body weighs almost nothing. The surface there is cut away
    /// with the cavity, so it should have no say in where the mating face goes.
    /// </para>
    /// </summary>
    private static void Relax(Level level, double spacing, double slope, bool held, int maxSweeps)
    {
        int nu = level.Nu, nv = level.Nv;
        double[] h = level.H, low = level.Low, high = level.High;
        double[]? gu = level.LeanU, gv = level.LeanV;
        double[]? cutLength = level.CutLength, cutHeight = level.CutHeight;
        double half = 0.5 * spacing;
        bool limited = !double.IsPositiveInfinity(slope);
        double reach = limited ? slope * spacing : double.PositiveInfinity;
        double hold = held ? double.PositiveInfinity : reach;

        var inBody = new bool[h.Length];
        double[]? mouldLow = level.MouldLow, mouldHigh = level.MouldHigh;
        var outside = mouldLow is not null && mouldHigh is not null ? new bool[h.Length] : null;

        // Past the ends of the body a link across the block weighs next to nothing: which links those
        // are depends on which way the block runs on the grid.
        bool[]? thinU = level.PastAlongV, thinV = level.PastAlongU;
        double[]? anchor = level.Anchor, anchorWeight = level.AnchorWeight;
        Span<double> hk = stackalloc double[5];
        Span<double> wk = stackalloc double[5];
        const double over = 1.6, still = 1e-4;
        bool relaxing = true;

        for (int sweep = 0; sweep < maxSweeps; sweep++)
        {
            if (sweep % 8 == 0)
                for (int n = 0; n < h.Length; n++)
                {
                    inBody[n] = level.Top[n] > level.Bottom[n] && !double.IsInfinity(level.Top[n]) && !double.IsInfinity(level.Bottom[n])
                        && h[n] >= level.Bottom[n] && h[n] <= level.Top[n];

                    // Outside the mould the surface cuts nothing, and has no say either.
                    if (outside is not null) outside[n] = h[n] > mouldHigh![n] || h[n] < mouldLow![n];
                }

            double moved = 0.0;
            bool forward = (sweep & 1) == 0;
            for (int jj = 0; jj < nv; jj++)
            {
                int j = forward ? jj : nv - 1 - jj;
                for (int ii = 0; ii < nu; ii++)
                {
                    int i = forward ? ii : nu - 1 - ii;
                    int n = (j * nu) + i, count = 0;
                    bool inside = inBody[n], away = outside is not null && outside[n];

                    double acrossU = thinU is not null && thinU[n] ? PastAcrossWeight : 1.0, acrossV = thinV is not null && thinV[n] ? PastAcrossWeight : 1.0;
                    if (i > 0) { hk[count] = h[n - 1]; wk[count++] = (inside && inBody[n - 1]) || (away && outside![n - 1]) ? CavityWeight : acrossU < 1.0 && thinU![n - 1] ? acrossU : 1.0; }
                    if (i < nu - 1) { hk[count] = h[n + 1]; wk[count++] = (inside && inBody[n + 1]) || (away && outside![n + 1]) ? CavityWeight : acrossU < 1.0 && thinU![n + 1] ? acrossU : 1.0; }
                    if (j > 0) { hk[count] = h[n - nu]; wk[count++] = (inside && inBody[n - nu]) || (away && outside![n - nu]) ? CavityWeight : acrossV < 1.0 && thinV![n - nu] ? acrossV : 1.0; }
                    if (j < nv - 1) { hk[count] = h[n + nu]; wk[count++] = (inside && inBody[n + nu]) || (away && outside![n + nu]) ? CavityWeight : acrossV < 1.0 && thinV![n + nu] ? acrossV : 1.0; }

                    // A slope asked for moves where each spring rests: at the neighbour's height plus
                    // the rise the slope makes between the two, and not at the neighbour's height.
                    if (gu is not null && gv is not null)
                    {
                        int k = 0;
                        if (i > 0) hk[k++] += half * (gu[n] + gu[n - 1]);
                        if (i < nu - 1) hk[k++] -= half * (gu[n] + gu[n + 1]);
                        if (j > 0) hk[k++] += half * (gv[n] + gv[n - nu]);
                        if (j < nv - 1) hk[k] -= half * (gv[n] + gv[n + nu]);
                    }

                    // A link the line crosses ends at the line: a shorter spring, and so a stiffer
                    // one, to the line's own height there.
                    if (cutLength is not null && cutHeight is not null)
                    {
                        int k = 0, c = 4 * n;
                        if (i > 0) { if (cutLength[c] > 0.0) { hk[k] = cutHeight[c] + (gu is null ? 0.0 : gu[n] * cutLength[c] * spacing); wk[k] = 1.0 / cutLength[c]; } k++; }
                        if (i < nu - 1) { if (cutLength[c + 1] > 0.0) { hk[k] = cutHeight[c + 1] - (gu is null ? 0.0 : gu[n] * cutLength[c + 1] * spacing); wk[k] = 1.0 / cutLength[c + 1]; } k++; }
                        if (j > 0) { if (cutLength[c + 2] > 0.0) { hk[k] = cutHeight[c + 2] + (gv is null ? 0.0 : gv[n] * cutLength[c + 2] * spacing); wk[k] = 1.0 / cutLength[c + 2]; } k++; }
                        if (j < nv - 1 && cutLength[c + 3] > 0.0) { hk[k] = cutHeight[c + 3] - (gv is null ? 0.0 : gv[n] * cutLength[c + 3] * spacing); wk[k] = 1.0 / cutLength[c + 3]; }
                    }

                    // And a spring of the node's own, to the height it had before anything was asked.
                    if (anchor is not null && anchorWeight is not null && anchorWeight[n] > 0.0)
                    {
                        hk[count] = anchor[n];
                        wk[count++] = anchorWeight[n];
                    }

                    double best = Cheapest(hk, wk, count, low[n], high[n], hold, reach);
                    double next = best;
                    if (relaxing && best > low[n] && best < high[n])
                    {
                        next = h[n] + (over * (best - h[n]));
                        if (next <= low[n] || next >= high[n]) next = best;
                    }

                    moved = Math.Max(moved, Math.Abs(next - h[n]));
                    h[n] = next;
                }
            }

            if (moved >= still) continue;
            if (!relaxing) break;
            relaxing = false;
        }
    }

    /// <summary>The height that costs a node least: its springs, and the charge for leaving [low, high].</summary>
    private static double Cheapest(
        ReadOnlySpan<double> hk, ReadOnlySpan<double> wk, int count, double low, double high, double hold, double reach)
    {
        double free = Balance(hk, wk, count, 0.0, reach);
        if (free > high)
            return double.IsPositiveInfinity(hold) ? high : Math.Max(high, Balance(hk, wk, count, -hold, reach));
        if (free < low)
            return double.IsPositiveInfinity(hold) ? low : Math.Min(low, Balance(hk, wk, count, hold, reach));
        return free;
    }

    /// <summary>
    /// The height at which the springs to the neighbours pull with a net <paramref name="force"/>. Each
    /// spring pulls in proportion to the difference in height, and <see cref="OverLimitStiffness"/>
    /// times harder for the part of it past <paramref name="reach"/>. The pull only grows with height,
    /// so there is one answer and it is bracketed from the first step.
    /// </summary>
    private static double Balance(ReadOnlySpan<double> hk, ReadOnlySpan<double> wk, int count, double force, double reach)
    {
        double weight = 0.0, mean = 0.0, least = double.PositiveInfinity, most = double.NegativeInfinity;
        for (int k = 0; k < count; k++)
        {
            weight += wk[k];
            mean += wk[k] * hk[k];
            least = Math.Min(least, hk[k]);
            most = Math.Max(most, hk[k]);
        }

        mean /= weight;
        double h = mean + (force / weight);
        if (double.IsPositiveInfinity(reach)) return h;

        double a = least + Math.Min(0.0, force / weight), b = most + Math.Max(0.0, force / weight);
        h = Math.Clamp(h, a, b);
        for (int step = 0; step < 40; step++)
        {
            double pull = 0.0, stiffness = 0.0;
            for (int k = 0; k < count; k++)
            {
                double d = h - hk[k];
                pull += wk[k] * d;
                stiffness += wk[k];
                if (d > reach) { pull += wk[k] * OverLimitStiffness * (d - reach); stiffness += wk[k] * OverLimitStiffness; }
                else if (d < -reach) { pull += wk[k] * OverLimitStiffness * (d + reach); stiffness += wk[k] * OverLimitStiffness; }
            }

            double miss = pull - force;
            if (Math.Abs(miss) < 1e-10 * (1.0 + Math.Abs(force))) break;
            if (miss > 0.0) b = h; else a = h;

            double next = h - (miss / stiffness);
            if (!(next > a && next < b)) next = 0.5 * (a + b);
            if (Math.Abs(next - h) < 1e-9) { h = next; break; }
            h = next;
        }

        return h;
    }

    // ==================================================================== meshes

    /// <summary>
    /// The surface as a mesh: one vertex a node, row by row, and two triangles a cell facing along the
    /// axis - or, for a surface with the line in it, the nodes row by row, then the line's points, and
    /// the triangles over both. <see cref="Read"/> depends on the nodes coming first to recover the grid.
    /// </summary>
    public static Result<IMesh> Surface(IGeometryEngine engine, HeightFieldGrid grid)
    {
        var vertices = ImmutableArray.CreateBuilder<Vector3>(grid.Nu * grid.Nv);
        var triangles = ImmutableArray.CreateBuilder<int>(6 * (grid.Nu - 1) * (grid.Nv - 1));
        Sheet(grid, 0.0, null, true, vertices, triangles);
        return engine.CreateMesh(vertices.ToImmutable(), triangles.ToImmutable(), MeshMetadata.Named("height-field parting surface"));
    }

    /// <summary>The grid a mesh from <see cref="Surface"/> was built from, and its triangles when they are not the grid's own.</summary>
    public static Result<HeightFieldGrid> Read(IMesh surface, Vector3 axis)
    {
        if (surface is null || surface.IsEmpty) return MeshErrors.NullSource;
        if (axis.LengthSquared < 1e-18) return MeshErrors.InvalidPullDirection;

        axis = axis.Normalize();
        var (u, v) = Frame(axis);
        var vs = surface.Vertices;
        var ts = surface.Triangles;
        if (vs.Length < 4) return NotAHeightFieldSurface;

        double cell = (vs[1] - vs[0]).Dot(u);
        if (!(cell > 1e-6)) return NotAHeightFieldSurface;

        // The first row and the first column are the footprint's edge, which nothing is ever added to
        // or moved on: they give the grid's size whatever follows the nodes.
        double u0 = vs[0].Dot(u), v0 = vs[0].Dot(v);
        int nu = 1;
        while (nu < vs.Length && Math.Abs((vs[nu] - vs[0]).Dot(v)) < 0.5 * cell) nu++;
        if (nu < 2) return NotAHeightFieldSurface;

        int nv = 1;
        while (nv * nu < vs.Length
            && Math.Abs(vs[nv * nu].Dot(u) - u0) < 0.25 * cell
            && Math.Abs(vs[nv * nu].Dot(v) - (v0 + (nv * cell))) < 0.25 * cell) nv++;
        if (nv < 2 || nv * nu > vs.Length) return NotAHeightFieldSurface;

        int nodes = nu * nv;
        bool plain = vs.Length == nodes && ts.Length == 6 * (nu - 1) * (nv - 1);
        double off = plain ? (1e-6 * (1.0 + cell)) + (1e-9 * Math.Max(Math.Abs(u0), Math.Abs(v0))) : 0.5 * cell;

        var heights = new double[nodes];
        for (int j = 0; j < nv; j++)
            for (int i = 0; i < nu; i++)
            {
                var p = vs[(j * nu) + i];
                if (Math.Abs(p.Dot(u) - (u0 + (i * cell))) > off || Math.Abs(p.Dot(v) - (v0 + (j * cell))) > off)
                    return NotAHeightFieldSurface;
                heights[(j * nu) + i] = p.Dot(axis);
            }

        HeightFieldMesh? mesh = null;
        if (!plain)
        {
            mesh = new HeightFieldMesh
            {
                U = new double[vs.Length], V = new double[vs.Length], H = new double[vs.Length], Triangles = [.. ts],
            };
            for (int k = 0; k < vs.Length; k++)
            {
                mesh.U[k] = vs[k].Dot(u); mesh.V[k] = vs[k].Dot(v); mesh.H[k] = vs[k].Dot(axis);
            }

            // One height over every point is what the tools and the checks rest on: no facet may be
            // turned over or stood on edge.
            for (int t = 0; t + 2 < ts.Length; t += 3)
            {
                int a = ts[t], b = ts[t + 1], c = ts[t + 2];
                if (((mesh.U[b] - mesh.U[a]) * (mesh.V[c] - mesh.V[a])) - ((mesh.V[b] - mesh.V[a]) * (mesh.U[c] - mesh.U[a])) <= 0.0)
                    return NotAHeightFieldSurface;
            }
        }

        return new HeightFieldGrid
        {
            Axis = axis, U = u, V = v, U0 = u0, V0 = v0, Cell = cell, Nu = nu, Nv = nv, Heights = heights, Mesh = mesh,
        };
    }

    /// <summary>
    /// The kerf: the solid between the surface moved half of <paramref name="gapMm"/> up the axis and
    /// the surface moved half of it down. It is what the cut takes out of the mould, and the two faces
    /// of it are the two tools' faces, so it is the cutter the split's checks are asked of.
    ///
    /// <para>
    /// Two copies of a height field moved apart along its own axis cannot meet, however steep it is,
    /// so this has no crossing to repair. Thickening along the surface's normals, which is what the
    /// other sweeps' cutters are, crosses itself wherever the surface bends more tightly than the
    /// cutter is thick.
    /// </para>
    /// </summary>
    public static Result<IMesh> Slab(IGeometryEngine engine, IMesh surface, Vector3 axis, double gapMm)
    {
        var grid = Read(surface, axis);
        if (grid.IsFailure) return grid.Error;
        if (!(gapMm > 0.0)) return MeshErrors.InvalidMesh;

        return Solid(engine, grid.Value, 0.5 * gapMm, null, -0.5 * gapMm, null, "height-field kerf");
    }

    /// <summary>
    /// The two tools the mould is cut with: everything under the surface down to
    /// <paramref name="floor"/>, and everything over it up to <paramref name="ceiling"/>, each stopping
    /// half of <paramref name="gapMm"/> short of the surface. What the mould shares with the first is
    /// the lower half and with the second the upper.
    /// </summary>
    public static Result<(IMesh Below, IMesh Above)> Tools(
        IGeometryEngine engine, IMesh surface, Vector3 axis, double gapMm, double floor, double ceiling)
    {
        var read = Read(surface, axis);
        if (read.IsFailure) return read.Error;
        if (!(gapMm > 0.0)) return MeshErrors.InvalidMesh;

        var grid = read.Value;
        double[] all = grid.Mesh?.H ?? grid.Heights;
        floor = Math.Min(floor, all.Min() - gapMm - 1.0);
        ceiling = Math.Max(ceiling, all.Max() + gapMm + 1.0);

        var below = Solid(engine, grid, -0.5 * gapMm, null, 0.0, floor, "height-field lower tool");
        if (below.IsFailure) return below.Error;

        var above = Solid(engine, grid, 0.0, ceiling, 0.5 * gapMm, null, "height-field upper tool");
        if (above.IsFailure) return above.Error;

        return (below.Value, above.Value);
    }

    /// <summary>
    /// A closed solid over the grid's footprint between two sheets, each either the surface moved along
    /// the axis or one level. A level sheet is a fan from its centre, which the footprint being a
    /// rectangle makes safe; the walls are one upright quad per edge of the footprint, which a height
    /// field's edge always allows.
    /// </summary>
    private static Result<IMesh> Solid(
        IGeometryEngine engine, HeightFieldGrid grid, double topShift, double? topLevel, double bottomShift, double? bottomLevel, string name)
    {
        var vertices = ImmutableArray.CreateBuilder<Vector3>();
        var triangles = ImmutableArray.CreateBuilder<int>();

        int[] upper = Sheet(grid, topShift, topLevel, true, vertices, triangles);
        int[] lower = Sheet(grid, bottomShift, bottomLevel, false, vertices, triangles);

        for (int k = 0; k < upper.Length; k++)
        {
            int n = (k + 1) % upper.Length;
            triangles.Add(upper[k]); triangles.Add(lower[k]); triangles.Add(lower[n]);
            triangles.Add(upper[k]); triangles.Add(lower[n]); triangles.Add(upper[n]);
        }

        return engine.CreateMesh(vertices.ToImmutable(), triangles.ToImmutable(), MeshMetadata.Named(name));
    }

    /// <summary>
    /// Adds one sheet - the surface moved <paramref name="shift"/> along the axis, or everything at
    /// <paramref name="level"/> when one is given - and returns its vertices round the footprint's edge,
    /// anticlockwise seen from up the axis.
    /// </summary>
    private static int[] Sheet(
        HeightFieldGrid grid, double shift, double? level, bool facingUp,
        ImmutableArray<Vector3>.Builder vertices, ImmutableArray<int>.Builder triangles)
    {
        int nu = grid.Nu, nv = grid.Nv;
        var ring = new List<(int I, int J)>((2 * (nu - 1)) + (2 * (nv - 1)));
        for (int i = 0; i < nu - 1; i++) ring.Add((i, 0));
        for (int j = 0; j < nv - 1; j++) ring.Add((nu - 1, j));
        for (int i = nu - 1; i > 0; i--) ring.Add((i, nv - 1));
        for (int j = nv - 1; j > 0; j--) ring.Add((0, j));

        int first = vertices.Count;
        var edge = new int[ring.Count];

        if (level is null && grid.Mesh is { } mesh)
        {
            for (int k = 0; k < mesh.H.Length; k++)
                vertices.Add(grid.World(mesh.U[k], mesh.V[k], mesh.H[k] + shift));

            for (int t = 0; t + 2 < mesh.Triangles.Length; t += 3)
            {
                triangles.Add(first + mesh.Triangles[t]);
                triangles.Add(first + mesh.Triangles[facingUp ? t + 1 : t + 2]);
                triangles.Add(first + mesh.Triangles[facingUp ? t + 2 : t + 1]);
            }

            for (int k = 0; k < ring.Count; k++) edge[k] = first + (ring[k].J * nu) + ring[k].I;
            return edge;
        }

        if (level is null)
        {
            for (int j = 0; j < nv; j++)
                for (int i = 0; i < nu; i++)
                    vertices.Add(grid.Point(i, j, grid.Heights[(j * nu) + i] + shift));

            for (int j = 0; j < nv - 1; j++)
                for (int i = 0; i < nu - 1; i++)
                {
                    int a = first + (j * nu) + i, b = a + 1, c = a + nu + 1, d = a + nu;
                    if (facingUp)
                    {
                        triangles.Add(a); triangles.Add(b); triangles.Add(c);
                        triangles.Add(a); triangles.Add(c); triangles.Add(d);
                    }
                    else
                    {
                        triangles.Add(a); triangles.Add(c); triangles.Add(b);
                        triangles.Add(a); triangles.Add(d); triangles.Add(c);
                    }
                }

            for (int k = 0; k < ring.Count; k++) edge[k] = first + (ring[k].J * nu) + ring[k].I;
            return edge;
        }

        for (int k = 0; k < ring.Count; k++)
        {
            vertices.Add(grid.Point(ring[k].I, ring[k].J, level.Value));
            edge[k] = first + k;
        }

        int centre = vertices.Count;
        vertices.Add(grid.World(grid.U0 + (0.5 * (nu - 1) * grid.Cell), grid.V0 + (0.5 * (nv - 1) * grid.Cell), level.Value));
        for (int k = 0; k < ring.Count; k++)
        {
            int n = (k + 1) % ring.Count;
            triangles.Add(centre);
            triangles.Add(facingUp ? edge[k] : edge[n]);
            triangles.Add(facingUp ? edge[n] : edge[k]);
        }

        return edge;
    }

    // ==================================================================== where it really parts

    /// <summary>
    /// Where the surface meets the body's skin: the parting line as it will be cast, which is the traced
    /// line only where the surface was held to it. As loose segments, one for each facet of the surface a
    /// face of the body passes through.
    /// </summary>
    public static IReadOnlyList<(Vector3 P, Vector3 Q)> RealisedLine(HeightFieldGrid grid, IMesh body)
    {
        if (grid.Mesh is not null) return RealisedLineOfMesh(grid, grid.Mesh, body);

        var segments = new List<(Vector3 P, Vector3 Q)>();
        var vs = body.Vertices;
        var ts = body.Triangles;
        int cu = grid.Nu - 1, cv = grid.Nv - 1;
        double cell = grid.Cell;

        Span<double> polygon = stackalloc double[3 * MaxCorners];
        Span<double> scratch = stackalloc double[3 * MaxCorners];
        Span<double> pu = stackalloc double[3], pv = stackalloc double[3], pz = stackalloc double[3];
        Span<double> cross = stackalloc double[6];

        for (int f = 0; f + 2 < ts.Length; f += 3)
        {
            for (int k = 0; k < 3; k++)
            {
                var p = vs[ts[f + k]];
                pu[k] = p.Dot(grid.U); pv[k] = p.Dot(grid.V); pz[k] = p.Dot(grid.Axis);
            }

            int i0 = Math.Clamp((int)Math.Floor((Math.Min(pu[0], Math.Min(pu[1], pu[2])) - grid.U0) / cell), 0, cu - 1);
            int i1 = Math.Clamp((int)Math.Floor((Math.Max(pu[0], Math.Max(pu[1], pu[2])) - grid.U0) / cell), 0, cu - 1);
            int j0 = Math.Clamp((int)Math.Floor((Math.Min(pv[0], Math.Min(pv[1], pv[2])) - grid.V0) / cell), 0, cv - 1);
            int j1 = Math.Clamp((int)Math.Floor((Math.Max(pv[0], Math.Max(pv[1], pv[2])) - grid.V0) / cell), 0, cv - 1);

            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    double left = grid.U0 + (i * cell), low = grid.V0 + (j * cell);
                    double a = grid.Heights[(j * grid.Nu) + i], b = grid.Heights[(j * grid.Nu) + i + 1];
                    double c = grid.Heights[((j + 1) * grid.Nu) + i + 1], d = grid.Heights[((j + 1) * grid.Nu) + i];

                    for (int half = 0; half < 2; half++)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            polygon[3 * k] = pu[k]; polygon[(3 * k) + 1] = pv[k]; polygon[(3 * k) + 2] = pz[k];
                        }

                        // The facet's footprint: below the cell's diagonal, or above it.
                        int corners = 3;
                        if (half == 0)
                        {
                            corners = Clip(polygon, corners, scratch, 0.0, 1.0, -low);
                            corners = Clip(scratch, corners, polygon, -1.0, 0.0, left + cell);
                            corners = Clip(polygon, corners, scratch, 1.0, -1.0, low - left);
                        }
                        else
                        {
                            corners = Clip(polygon, corners, scratch, 1.0, 0.0, -left);
                            corners = Clip(scratch, corners, polygon, 0.0, -1.0, low + cell);
                            corners = Clip(polygon, corners, scratch, -1.0, 1.0, left - low);
                        }

                        if (corners == 0) continue;

                        // Over one facet both the face and the surface are flat, so the height between
                        // them is linear and where it is zero is a straight line across the polygon.
                        int found = 0;
                        for (int k = 0; k < corners && found < 2; k++)
                        {
                            int n = (k + 1) % corners;
                            double gk = Gap(scratch, k), gn = Gap(scratch, n);
                            if ((gk >= 0.0) == (gn >= 0.0)) continue;

                            double t = gk / (gk - gn);
                            cross[3 * found] = scratch[3 * k] + (t * (scratch[3 * n] - scratch[3 * k]));
                            cross[(3 * found) + 1] = scratch[(3 * k) + 1] + (t * (scratch[(3 * n) + 1] - scratch[(3 * k) + 1]));
                            cross[(3 * found) + 2] = scratch[(3 * k) + 2] + (t * (scratch[(3 * n) + 2] - scratch[(3 * k) + 2]));
                            found++;
                        }

                        if (found < 2) continue;

                        var p0 = grid.World(cross[0], cross[1], cross[2]);
                        var p1 = grid.World(cross[3], cross[4], cross[5]);
                        if (p0.DistanceSquared(p1) > 1e-18) segments.Add((p0, p1));

                        double Gap(ReadOnlySpan<double> corner, int k)
                        {
                            double s = (corner[3 * k] - left) / cell, t = (corner[(3 * k) + 1] - low) / cell;
                            double height = half == 0
                                ? a + (s * (b - a)) + (t * (c - b))
                                : a + (s * (c - d)) + (t * (d - a));
                            return corner[(3 * k) + 2] - height;
                        }
                    }
                }
        }

        return segments;
    }

    /// <summary>
    /// <see cref="RealisedLine"/> for a surface that is not the plain grid: the same crossing of each
    /// face of the body with each facet over it, with the facets found by the cells they lie over.
    /// </summary>
    private static List<(Vector3 P, Vector3 Q)> RealisedLineOfMesh(HeightFieldGrid grid, HeightFieldMesh mesh, IMesh body)
    {
        var segments = new List<(Vector3 P, Vector3 Q)>();
        int cu = grid.Nu - 1, cv = grid.Nv - 1;
        double cell = grid.Cell;
        int facets = mesh.Triangles.Length / 3;

        // Which facets lie over each cell, as one run of a single array per cell: counted, then filled.
        var count = new int[(cu * cv) + 1];
        int[] over = [];
        int[] next = [];
        for (int pass = 0; pass < 2; pass++)
        {
            for (int t = 0; t < facets; t++)
            {
                int a = mesh.Triangles[3 * t], b = mesh.Triangles[(3 * t) + 1], c = mesh.Triangles[(3 * t) + 2];
                int i0 = Math.Clamp((int)Math.Floor((Math.Min(mesh.U[a], Math.Min(mesh.U[b], mesh.U[c])) - grid.U0) / cell), 0, cu - 1);
                int i1 = Math.Clamp((int)Math.Floor((Math.Max(mesh.U[a], Math.Max(mesh.U[b], mesh.U[c])) - grid.U0) / cell), 0, cu - 1);
                int j0 = Math.Clamp((int)Math.Floor((Math.Min(mesh.V[a], Math.Min(mesh.V[b], mesh.V[c])) - grid.V0) / cell), 0, cv - 1);
                int j1 = Math.Clamp((int)Math.Floor((Math.Max(mesh.V[a], Math.Max(mesh.V[b], mesh.V[c])) - grid.V0) / cell), 0, cv - 1);
                for (int j = j0; j <= j1; j++)
                    for (int i = i0; i <= i1; i++)
                    {
                        if (pass == 0) count[(j * cu) + i + 1]++;
                        else over[next[(j * cu) + i]++] = t;
                    }
            }

            if (pass == 1) break;
            for (int c = 0; c < cu * cv; c++) count[c + 1] += count[c];
            over = new int[count[^1]];
            next = (int[])count.Clone();
        }

        var vs = body.Vertices;
        var ts = body.Triangles;
        var seen = new int[facets];
        Array.Fill(seen, -1);
        Span<double> polygon = stackalloc double[3 * MaxCorners];
        Span<double> scratch = stackalloc double[3 * MaxCorners];
        Span<double> pu = stackalloc double[3], pv = stackalloc double[3], pz = stackalloc double[3];
        Span<double> cross = stackalloc double[6];

        for (int f = 0; f + 2 < ts.Length; f += 3)
        {
            for (int k = 0; k < 3; k++)
            {
                var p = vs[ts[f + k]];
                pu[k] = p.Dot(grid.U); pv[k] = p.Dot(grid.V); pz[k] = p.Dot(grid.Axis);
            }

            int i0 = Math.Clamp((int)Math.Floor((Math.Min(pu[0], Math.Min(pu[1], pu[2])) - grid.U0) / cell), 0, cu - 1);
            int i1 = Math.Clamp((int)Math.Floor((Math.Max(pu[0], Math.Max(pu[1], pu[2])) - grid.U0) / cell), 0, cu - 1);
            int j0 = Math.Clamp((int)Math.Floor((Math.Min(pv[0], Math.Min(pv[1], pv[2])) - grid.V0) / cell), 0, cv - 1);
            int j1 = Math.Clamp((int)Math.Floor((Math.Max(pv[0], Math.Max(pv[1], pv[2])) - grid.V0) / cell), 0, cv - 1);

            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                    for (int at = count[(j * cu) + i]; at < count[(j * cu) + i + 1]; at++)
                    {
                        int t = over[at];
                        if (seen[t] == f) continue;
                        seen[t] = f;

                        int a = mesh.Triangles[3 * t], b = mesh.Triangles[(3 * t) + 1], c = mesh.Triangles[(3 * t) + 2];
                        double au = mesh.U[a], av = mesh.V[a], bu = mesh.U[b], bv = mesh.V[b], cu2 = mesh.U[c], cv2 = mesh.V[c];
                        double area = ((bu - au) * (cv2 - av)) - ((bv - av) * (cu2 - au));
                        if (!(area > 0.0)) continue;

                        for (int k = 0; k < 3; k++)
                        {
                            polygon[3 * k] = pu[k]; polygon[(3 * k) + 1] = pv[k]; polygon[(3 * k) + 2] = pz[k];
                        }

                        // Inside each of the facet's three edges in turn.
                        int corners = 3;
                        corners = Clip(polygon, corners, scratch, av - bv, bu - au, (au * bv) - (bu * av));
                        corners = Clip(scratch, corners, polygon, bv - cv2, cu2 - bu, (bu * cv2) - (cu2 * bv));
                        corners = Clip(polygon, corners, scratch, cv2 - av, au - cu2, (cu2 * av) - (au * cv2));
                        if (corners == 0) continue;

                        // The facet's plane as a height over (u, v).
                        double su = (((mesh.H[b] - mesh.H[a]) * (cv2 - av)) - ((mesh.H[c] - mesh.H[a]) * (bv - av))) / area;
                        double sv = (((mesh.H[c] - mesh.H[a]) * (bu - au)) - ((mesh.H[b] - mesh.H[a]) * (cu2 - au))) / area;
                        double ha = mesh.H[a];

                        int found = 0;
                        for (int k = 0; k < corners && found < 2; k++)
                        {
                            int n = (k + 1) % corners;
                            double gk = scratch[(3 * k) + 2] - (ha + (su * (scratch[3 * k] - au)) + (sv * (scratch[(3 * k) + 1] - av)));
                            double gn = scratch[(3 * n) + 2] - (ha + (su * (scratch[3 * n] - au)) + (sv * (scratch[(3 * n) + 1] - av)));
                            if ((gk >= 0.0) == (gn >= 0.0)) continue;

                            double s = gk / (gk - gn);
                            cross[3 * found] = scratch[3 * k] + (s * (scratch[3 * n] - scratch[3 * k]));
                            cross[(3 * found) + 1] = scratch[(3 * k) + 1] + (s * (scratch[(3 * n) + 1] - scratch[(3 * k) + 1]));
                            cross[(3 * found) + 2] = scratch[(3 * k) + 2] + (s * (scratch[(3 * n) + 2] - scratch[(3 * k) + 2]));
                            found++;
                        }

                        if (found < 2) continue;

                        var p0 = grid.World(cross[0], cross[1], cross[2]);
                        var p1 = grid.World(cross[3], cross[4], cross[5]);
                        if (p0.DistanceSquared(p1) > 1e-18) segments.Add((p0, p1));
                    }
        }

        return segments;
    }
}
