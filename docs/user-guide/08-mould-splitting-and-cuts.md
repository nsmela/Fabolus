# Cut & Split (Experimental)

> [!NOTE]
> **Experimental Feature**: Cut and Split are experimental. Each is its own tab, gated behind a preference that is off by default: **Cut view** (`cut_view_enabled`) and **Split view (for moulds)** (`split_view_enabled`). Turn them on in Preferences to add them to the tool navigation. See [Configuration & Preferences](../reference/configuration-and-preferences.md).

Two tools divide geometry into pieces:

- **Cut** divides a mesh along a flat plane into two halves. It works on meshes that are not moulds.
- **Parting Split** divides a generated **mould** into pieces along a parting line traced on the body inside it. It is useful when a mould will be printed in a rigid plastic and needs to come apart to release the cast part; with a dissolvable mould it is not needed.

---

## Cutting a mesh with a plane

1. With a mesh active, position the cutting plane using its X/Y/Z offset and pitch/yaw controls. **Reset Plane** places the plane at the mesh centre.
2. Click **Apply Cut**. Fabolus splits the mesh into two halves along the plane — the half on the side the plane normal points to is the "top".
3. Both halves are added to the workspace, named `{Original Name} (Top)` and `{Original Name} (Bottom)`, and the view returns to the mesh list.

Each half is re-evaluated for topology and statistics, so you can check them in the Info Panel.

The **Show on** preference (`cut_view_scope`) decides which meshes offer the Cut tab. A mesh counts as a mould when it carries a generated mould, whatever it is named. The plane cut is not applied to moulds: on a mould, the tab points you to Parting Split instead.

---

## Splitting a mould along a parting line

Parting Split works on the mould shell, so generate a mould first (see [Sacrificial Mould Design](07-sacrificial-mould-design.md)). On a mesh without a mould, the tab asks you to generate one. The split runs in three steps, moved between with **Back** and **Next**.

### Step 1 of 3: Pull Direction

The body inside the mould is shaded by which half each face pulls away from, and the parting line is drawn over it.

- **Body assessment** and **Approach** summarise the body's shape, its contours and rims, and how the line is being traced. The approach is highlighted when the body would be better served by a different one.
- **Adjust the line**: drag a handle to move the line along the rim wall (it cannot leave the wall). Point at a section and a green marker shows where a click would divide it in two, adding a handle.
- **Free geodesic** lets sections take the shortest path across the whole body instead of across the rim wall. It is smoother, but on a tightly curved rim it can cut the corner onto the shell.
- **Remove selected handle**, **Smooth line** (press again for more) and **Reset line edits** tidy the line. **Reset Direction** starts the step again.

The line as you leave it is the line the mould is split along, and it is saved with the split. It is tied to the body it was adjusted on: if the bolus is smoothed, moved or re-moulded afterwards, the saved line no longer lies on it, and Fabolus asks you to set the line again rather than splitting along a line that has come off the surface. Leaving the tab and coming back to the same mould keeps your adjustments; opening a different mould starts from its own line.

### Step 2 of 3: Parting Mesh

Fabolus builds the parting mesh — the thin surface that will cut the mould — and shows it inside a see-through mould. It should pass cleanly through the mould on every side. Green is its outer face and red the inner; red where you expect green means a flipped or self-intersecting surface. If the body has internal holes, the panel says how many, and an additional parting mesh is generated for each.

- **Cutter Thickness** (0.1–5.0 mm) sets how thick the cut is.
- **Parting Mesh** chooses the surface the halves meet on. Changing it clears the mesh; press **Back** then **Next** to rebuild it.
    - **Loft to the mould** lofts out to a ring on the mould. It passes exactly through the parting line and is the one to start with.
    - **Height field** has one height over every point, seen along the parting axis, so it cannot fold over itself and the halves cannot hook each other. Use it when the loft is refused, as on a larynx mould. It meets the body on the parting line, to within a tenth or two of a millimetre, and further off where the line crosses over itself. Where the body's skin lies nearly flat across the line, the face leaves the line on a short slope, which shows as a narrow bevel round the cavity.
    - **Follow the body's normals** marches out along the body's surface, so the mating face carries the body's shape out to the mould wall.
    - **Halfway between the skins** parts the mould where it is equally far from both sides of the body. It is much steeper, takes several seconds to build, and its halves often lock when pulled apart. The halves meet with no gap, so **Cutter Thickness** does not apply.

### Step 3 of 3: Split Result

Pressing **Next** cuts the mould and checks the result before showing it. Fabolus refuses a split, and says why, when:

- the cut left the mould in one piece, in more than two, or with one "half" only a crumb;
- thin slivers of mould were left between the halves and could not be cleared;
- a half is not a closed solid, or the halves and the cut do not add up to the mould;
- the mould was changed away from the parting, which would include the cavity the bolus is cast in;
- the parting mesh folds through itself, is not a clean closed solid, or its inner edge comes out of the body.

When that happens, go **Back** and move the parting line where the message points, or choose a different parting mesh. **Height field** is the one to try first: it parts bodies the loft cannot.

A split can also be accepted with a **Check before printing** note. It appears when the surface the halves meet on doubles back over itself, or when the halves overlap if slid apart along the parting axis. Either means the halves may lock together on the cast: the mould can still be printed, but may have to be worked or cut off, so it suits a material that can be dissolved or cut away. The same note is shown again when the split is applied.

Review the positive (blue) and negative (orange) halves, and choose how they are exported:

- **Separate files (one per half)**: an STL (or other mesh-only) export writes each half to its own file, lettered beside the name you choose: `name_A.stl` and `name_B.stl`. The file you named is not written, and Fabolus lists the files it wrote. A 3MF project is always one file.
- **Single file (halves joined)**: the halves are written together in one file.

Click **Apply Split** to add the result to the workspace as one mesh, `{Mould Name} (Cut)`, and open the mesh list. The halves only become separate files when you export it. The split is kept in the mesh's history, so a project saved as 3MF reopens with the split rebuilt.

> [!WARNING]
> Check each piece before printing: open it in the mesh list and confirm in the Info Panel that it is watertight. On some bodies no parting mesh passes the check, and Fabolus reports why rather than producing pieces. A project saved with an earlier version reopens with the split it was saved with, unchecked.
