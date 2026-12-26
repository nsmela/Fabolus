# Sacrificial Mould Design

The **mould** tab builds a mould shell around the bolus and, on **Generate Mould**, subtracts the bolus cavity and the placed air channels from it. The result is a mould that is later printed and cast in silicone outside Fabolus.

---

## Mould shape

Choose one of three shapes (default `Concave`):

- **Convex** — footprint is the convex hull of the bolus (a box-like shell with straight outer walls).
- **Concave** — footprint follows the bolus's top-down silhouette, trimming empty corners.
- **Contoured** — an offset shell that follows the bolus contour.

---

## Mould settings

| Control | Default | Range | What it does |
| :--- | :--- | :--- | :--- |
| **Wall Thickness** | Sized from the bolus | `0.5`–`40 mm` | Thickness of the mould's outer walls. Should be at least as thick as your printer's shell thickness (typically shell lines × line thickness). |
| **Base Height** | Sized from the bolus | `2`–`40 mm` | Height of the solid base below the cavity, and of the cover above it. |
| **Trough Depth** | `0.0 mm` | `0`–`20 mm` | Depth of a reservoir recessed into the top face (`0` = none). |
| **Trough Offset** | `2.5 mm` | `0.5`–`15 mm` | Margin used when shaping the trough. |
| **Trough Shape** | `Footprint` | — | `Footprint` (basin across the top, inset from the wall) or `Channels` (basin only where the channels surface). |

Defaults and ranges come from `MouldPreferences`; the tab seeds these from your saved preferences.

### Starting wall and base

A new mould opens with its wall and base already sized from the bolus: **15 mm plus 1.5% of the bolus's longest side**, the same figure for both. The longest side is the longest edge of the bolus's bounding box as it stands in the mould tab, so after any rotation.

| Longest side of the bolus | Starting wall and base |
| :--- | :--- |
| `50 mm` | `15.75 mm` |
| `100 mm` | `16.50 mm` |
| `150 mm` | `17.25 mm` |
| `200 mm` | `18.00 mm` |
| `250 mm` | `18.75 mm` |

This is only where the sliders start. Move them to give a mould any wall and base in their range; what you set is what the mould is generated with. A mould that is already generated, or one you left part-way through setting up with channels placed, reopens with its own wall and base, and so does a saved project.

To start every new mould from a fixed wall and base instead, turn off **Size walls from the body** on the **Mould** page of the preferences. New moulds then start from the **Wall thickness** and **Base height** set there (`2.5 mm` and `5.0 mm` unless changed).

The wall adds to the mould on every side: a bolus 200 mm long becomes a mould 236 mm long. Fabolus does not check the mould against the print bed, so compare the mould's **Dimensions** in the info panel with your printer's bed.

> [!TIP]
> **Sizing Wall Thickness**: The wall thickness should be at least as thick as your 3D printer's shell thickness—usually calculated as the number of shell lines (perimeters) multiplied by the line thickness (extrusion width). A solid shell ensures watertight mould walls and avoids leakage during silicone casting.

As you change the shape or settings, a semi-transparent preview shows the mould around the bolus so you can confirm coverage before generating.

![The generated mould around the bolus, with its volume and dimensions](../images/screenshots/06-mould.png)

---

## Generating and clearing the mould

- **Generate Mould** subtracts the bolus cavity and all placed air channels from the shell, producing the solid mould.
- **Clear Mould** removes the generated mould and returns to the bolus, so you can change settings or channels and generate again.

The mould is recorded as a command in the mesh's history (priority after the transform stage), so changing an earlier step such as rotation invalidates a previously generated mould.
