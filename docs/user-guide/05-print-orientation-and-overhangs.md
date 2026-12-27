# Print Orientation & Overhangs

The **rotate** tab lets you orient the mesh and provides a visual aid to pinpoint potential overhang failure. Orientation matters because support structures printed inside a mould cavity are difficult to remove and can mar internal surface quality; physical printing and support generation happen later in your slicer.

---

## Overhang colouring

When the rotate tab is active, Fabolus colours the mesh by surface angle using a real-time gradient between two thresholds:

- **Warning angle** — default `45°` (yellow).
- **Critical angle** — default `65°` (red).

Surfaces shallower than the warning angle appear green (printable without support). Surfaces between the warning and critical thresholds appear yellow (moderate overhang), and surfaces steeper than the critical threshold appear red, pinpointing potential print failures and areas where supports will be required.

Both thresholds come from `RotationPreferences` and are adjustable via the range slider (kept at least 5° apart, within `30°`–`90°`).

![The bolus coloured by overhang angle in the rotate view](../images/screenshots/04-rotate-overhangs.png)

---

## Seeing through the mesh

Lower the **Mesh opacity** slider to see the bed grid, the axes, and the far side of the mesh through the near side while you line the model up. It only changes how the mesh is drawn, and carries on across rotations until you leave the tab. To start the tab at a different opacity, set **Mesh opacity** on the **Rotation** page of the preferences.

> [!NOTE]
> Overhang colours from the near and far sides of the mesh mix where they overlap, so a grey surface in front of a red one can look orange. Return the slider to `100%` before judging overhangs from their colour.

---

## Rotating the mesh

- Drag the X, Y, or Z rotation rings around the mesh in the viewport to turn it, or adjust the angle sliders for each axis.
- The overhang colouring updates live as you rotate, allowing you to find an orientation that minimizes downward-facing red faces.
- **Reset** clears all rotations and returns the mesh to its original imported orientation.

A rotation is recorded as a transform command in the mesh's history.

> [!WARNING]
> **Downstream Invalidation**: Changing or resetting the rotation clears changes applied in the **mould**, **decals**, and **cut / split** views. Ensure you are satisfied with the print orientation before configuring mould walls, air channels, or decals.

---

## Suggesting an orientation

**Suggest orientation** measures a few hundred ways up and lists the best three under the sliders, beside the bolus as it stands now. Nothing is turned until you apply one. The measurements take the mould to be printed the same way up as it is poured, as the overhang colouring and automatic channel placement already do.

The suggestions are ranked by four tests in a fixed order. Each test only chooses among what the one before it left, so a later one can never buy back an earlier one:

1. **No islands.** An island is a place where the mould would start printing in mid-air: where the top of the bolus has a hollow in it, the mould hangs down into that hollow, and the lowest point of what hangs down has only cavity beneath it. A support there would be sealed inside the cavity, so an orientation with an island is only offered when every orientation has one. A hollow less than `0.5 mm` deep is not counted.
2. **Least overhang.** The surface past the warning angle, counted in part up to the critical angle and in full beyond it. These are the thresholds the mesh is coloured by, so what is measured is what is yellow and red on screen.
3. **Fewest air pockets.** The high points of the cavity that would hold air as it fills, each of which wants an air channel. A pocket counts when it is at least as deep as the **Minimum pocket depth** preference, the same depth automatic channel placement works to.
4. **Smallest mould.** The block the bolus stands in: its outline on the bed carried up to its height.

Overhang and size are each given a little slack, so that a sliver less overhang does not cost another air channel or a mould half as big again. The same slack decides whether the bolus is worth turning at all: when the best way up found is not better than the way it stands by more than that, the table says so and offers only the alternatives.

The table has a row for the bolus as it stands (**Now**) and one for each suggestion, numbered best first:

| Column | Meaning |
| :--- | :--- |
| **ISL** | Islands. Shown in red when there are any. |
| Red dot | Critical overhang, in cm²: surface at or past the critical angle. |
| Yellow dot | Warning overhang, in cm²: surface between the warning and critical angles, which shades from yellow to red on the mesh. |
| **AIR** | Air pockets. |
| **CM³** | The block the bolus stands in. The mould is that plus its walls. |

- Click a row to see the bolus turned that way. Click **Now** to see it as it stands again. Hovering over a row spells its figures out.
- **Apply** turns the bolus the way the selected row stands. It is recorded as a rotation like any other, and **Reset** undoes it.
- The table is taken down when the bolus is rotated or an overhang threshold is changed, since its figures were measured before either. Press **Suggest orientation** again for a fresh one.
- Turning the bolus about the vertical is not suggested, because it changes none of the four.

> [!NOTE]
> A suggestion is a place to start, not a verdict. It knows nothing about which surface has to come out cleanest, where you would rather the pour hole went, or what your printer bridges well. Look at the preview before applying it.
