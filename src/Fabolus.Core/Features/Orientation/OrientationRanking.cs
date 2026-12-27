namespace Fabolus.Core.Features.Orientation;

/// <summary>
/// Chooses between scored orientations by what matters most first, rather than by adding the
/// scores up.
/// </summary>
/// <remarks>
/// <para>The order is: no islands; then the least overhang; then the fewest air pockets; then the
/// smallest mould. Each test only chooses among what the one before it left, so no amount of the
/// fourth can buy back the first. A weighted sum cannot promise that: some bolus always turns up
/// where a very slim mould outweighs an island.</para>
///
/// <para>Overhang and size are the two tests with slack in them. Overhang is measured in square
/// millimetres, and held to the exact minimum it would settle every choice on its own: a flat
/// bolus gets leant over at whatever odd angle shaves the last few square millimetres off, in a
/// mould three times the size, and air pockets and size are left nothing to decide. So
/// orientations within <see cref="Slack"/> of the least overhang count as equally good. Size is
/// given a few percent for the same reason: without it, a mould a tenth of a cubic centimetre
/// smaller would be chosen over one with a third of the overhang.</para>
///
/// <para>Whatever is still level after all four is settled by overhang again, exactly this time.</para>
///
/// <para>The orientation the bolus is already in is held to a different question: not whether it
/// is the best, but whether the best is worth turning it for (<see cref="IsWorthTurningFor"/>).
/// The slack is the measure of a difference too small to matter, and a bolus is not turned for
/// one. Without that, asking again straight after taking a suggestion offers the same orientation
/// a few degrees off, and again after that.</para>
/// </remarks>
internal static class OrientationRanking
{
    /// <summary>
    /// How much more overhang than the best an orientation may have and still be weighed on what
    /// comes next: <paramref name="band"/> of the gap between the least and the most overhang any
    /// direction has.
    /// </summary>
    /// <remarks>
    /// A share of that gap rather than of the least itself. The least can be next to nothing -
    /// a plate stood at the right lean - and a share of next to nothing is no slack at all,
    /// whereas the gap is how much the choice of orientation can change, which is the scale a
    /// difference is worth judging on.
    /// </remarks>
    public static double Slack(IReadOnlyList<OrientationScore> scores, double band)
    {
        if (scores.Count == 0)
            return 0;

        var least = scores.Min(score => score.OverhangSeverity);
        var most = scores.Max(score => score.OverhangSeverity);
        return band * (most - least);
    }

    /// <summary>The best of <paramref name="pool"/>, as an index into <paramref name="scores"/>; -1 from an empty pool.</summary>
    public static int Best(
        IReadOnlyList<OrientationScore> scores, IReadOnlyCollection<int> pool, double overhangSlack, double sizeBand)
    {
        if (pool.Count == 0)
            return -1;

        // Fewest rather than none, so a bolus with no island-free direction still gets an answer;
        // the caller can see from the score that it is not a clean one.
        var fewestIslands = pool.Min(i => scores[i].Islands);
        var remaining = pool.Where(i => scores[i].Islands == fewestIslands).ToList();

        var leastOverhang = remaining.Min(i => scores[i].OverhangSeverity);
        var allowed = leastOverhang + overhangSlack;
        remaining = remaining.Where(i => scores[i].OverhangSeverity <= allowed).ToList();

        var fewestPockets = remaining.Min(i => scores[i].AirPockets);
        remaining = remaining.Where(i => scores[i].AirPockets == fewestPockets).ToList();

        var smallest = remaining.Min(i => scores[i].BlockVolume);
        var roomy = smallest * (1 + sizeBand);
        remaining = remaining.Where(i => scores[i].BlockVolume <= roomy).ToList();

        // The index settles a dead heat, so the same mesh always gets the same answer.
        return remaining
            .OrderBy(i => scores[i].OverhangSeverity)
            .ThenBy(i => scores[i].BlockVolume)
            .ThenBy(i => i)
            .First();
    }

    /// <summary>
    /// Whether <paramref name="candidate"/> is better than the orientation the bolus is in by more
    /// than the slack, on the first of the four tests that tells the two apart.
    /// </summary>
    /// <remarks>
    /// The two are compared with each other and nothing else. Held to the same sieve as
    /// everything else, the standing orientation can be dropped for being a shade over 5% bigger
    /// than some third one, which then loses to a candidate barely different from where the
    /// bolus already is - and the bolus would be turned three degrees for a little more overhang.
    /// </remarks>
    public static bool IsWorthTurningFor(
        OrientationScore candidate, OrientationScore standing, double overhangSlack, double sizeBand)
    {
        if (candidate.Islands != standing.Islands)
            return candidate.Islands < standing.Islands;

        var lessOverhang = standing.OverhangSeverity - candidate.OverhangSeverity;
        if (Math.Abs(lessOverhang) > overhangSlack)
            return lessOverhang > 0;

        if (candidate.AirPockets != standing.AirPockets)
            return candidate.AirPockets < standing.AirPockets;

        return standing.BlockVolume > candidate.BlockVolume * (1 + sizeBand);
    }

    /// <summary>
    /// Up to <paramref name="count"/> orientations, best first, no two within
    /// <paramref name="separationDegrees"/> of each other. Each is the best of what is left once
    /// everything near the earlier choices has been set aside.
    /// </summary>
    /// <remarks>
    /// The alternatives stop where they would have more islands than the best: that rule is the
    /// mandatory one, and an orientation that breaks it is not a second choice.
    /// </remarks>
    /// <param name="standing">
    /// The orientation the bolus is in, which is the first choice unless the best is worth
    /// turning it for. -1 for none.
    /// </param>
    public static IReadOnlyList<int> Pick(
        IReadOnlyList<OrientationScore> scores,
        IReadOnlyList<Vector3> directions,
        int count,
        double separationDegrees,
        double overhangBand,
        double sizeBand,
        int standing = -1)
    {
        // Worked out over every direction, once, so each choice is held to the same slack however
        // few directions are left to choose it from.
        var slack = Slack(scores, overhangBand);

        var closest = Math.Cos(separationDegrees * Math.PI / 180.0);
        var pool = Enumerable.Range(0, scores.Count).ToList();
        var picks = new List<int>();

        while (picks.Count < count)
        {
            var best = Best(scores, pool, slack, sizeBand);
            if (best < 0)
                break;

            // Only the first choice: the alternatives are other ways up to look at, and the
            // bolus as it stands is shown beside them whatever they are.
            if (picks.Count == 0
                && standing >= 0
                && best != standing
                && !IsWorthTurningFor(scores[best], scores[standing], slack, sizeBand))
            {
                best = standing;
            }

            if (picks.Count > 0 && scores[best].Islands > scores[picks[0]].Islands)
                break;

            picks.Add(best);
            pool.RemoveAll(i => directions[i].Dot(directions[best]) > closest);
        }

        return picks;
    }
}
