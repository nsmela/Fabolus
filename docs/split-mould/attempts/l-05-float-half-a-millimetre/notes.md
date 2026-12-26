# l-05: the fair line allowed to float half a millimetre off the facets

l-02 with one number changed: `SurfaceToleranceMm = 0.5` (`FABOLUS_LINE_FAIRING="3,0.5,0.5"`).
The line may lie up to half a millimetre outside the body's facets, never inside them, and is
otherwise the same problem: stiff over 3 mm, the middle half of the wall. Moulds as saved, the loft
and the height field, laid against l-01 (the line as traced). **This is not the view's setting.** It
is recorded because it is the one thing found that takes out most of the turn a line on the
facets is left with, and whether a parting line may leave the body's surface at all is the owner's
to decide.

## Why

l-01 found that a smooth curve laid on these bodies turns 6 to 18 degrees RMS at 2 mm simply by
following the facets up and down, and l-02 confirmed it: on the body, fairing halves the steer and
barely touches the turn. The body is a mesh with edges about 2 mm long; the surface it stands for is
smoother than its facets. A line allowed to bridge the dips between facet edges, on the outside
only, does not have to follow them.

## What it did to the line

`PartingLineNoiseStudy.FairingSweep`, at 2 mm, with the tolerance at 0 (l-02), 0.3, 0.5 and 0.75 mm:

**turn RMS / steer RMS, degrees at 2 mm**

| body | loop | as traced | on the body | float 0.3 | 0.5 | 0.75 |
|---|---|---|---|---|---|---|
| chin | 0 | 13.3 / 8.8 | 11.8 / 5.3 | 10.2 / 5.0 | 9.5 / 5.0 | 9.1 / 4.9 |
| ear | 0 | 15.8 / 5.5 | 14.6 / 2.6 | 11.5 / 2.4 | 10.0 / 2.2 | 8.7 / 1.7 |
| eye | 0 | 16.2 / 11.0 | 14.1 / 7.7 | 12.7 / 7.6 | 12.3 / 7.6 | 12.0 / 7.6 |
| larynx_large | 0 | 15.1 / 7.4 | 14.0 / 4.3 | 11.6 / 3.9 | 10.7 / 3.7 | 10.0 / 3.6 |
| larynx_large | 1 | 23.8 / 20.0 | 17.1 / 10.7 | 15.7 / 10.7 | 15.2 / 10.7 | 15.0 / 10.8 |
| larynx_small | 0 | 16.1 / 10.9 | 13.1 / 6.5 | 10.8 / 6.6 | 10.3 / 6.4 | 10.0 / 6.1 |
| larynx_small | 1 | 20.7 / 14.3 | 16.2 / 7.6 | 13.6 / 6.7 | 12.5 / 6.5 | 11.9 / 6.5 |
| nose | 0 | 12.2 / 6.3 | 10.7 / 4.7 | 8.8 / 4.6 | 8.3 / 4.6 | 8.1 / 4.5 |
| scalp | 0 | 5.3 / 2.3 | 5.8 / 1.8 | 4.8 / 1.8 | 4.5 / 1.8 | 4.4 / 1.8 |
| standard | 0 | 10.0 / 4.7 | 9.2 / 2.6 | 6.4 / 2.5 | 5.6 / 2.5 | 5.2 / 2.5 |

**sharpest turn / sharpest steer, degrees**

| body | loop | as traced | on the body | float 0.3 | 0.5 | 0.75 |
|---|---|---|---|---|---|---|
| chin | 0 | 73.3 / 61.6 | 54.9 / 25.3 | 46.1 / 20.7 | 37.8 / 19.1 | 37.7 / 17.5 |
| ear | 0 | 68.9 / 25.4 | 68.5 / 11.0 | 52.4 / 9.2 | 51.7 / 10.4 | 46.6 / 8.6 |
| eye | 0 | 63.3 / 52.7 | 47.8 / 32.1 | 54.3 / 35.2 | 56.4 / 37.7 | 56.4 / 37.3 |
| larynx_large | 0 | 53.4 / 51.5 | 70.2 / 26.2 | 56.1 / 26.7 | 47.6 / 26.9 | 40.8 / 24.8 |
| larynx_large | 1 | 87.8 / 86.7 | 47.7 / 34.1 | 39.6 / 28.5 | 39.0 / 28.9 | 35.2 / 29.2 |
| larynx_small | 0 | 61.3 / 64.7 | 47.5 / 36.4 | 53.8 / 42.0 | 57.2 / 39.8 | 55.3 / 39.5 |
| larynx_small | 1 | 57.4 / 45.0 | 43.7 / 22.0 | 41.4 / 18.2 | 36.1 / 18.2 | 32.4 / 16.0 |
| nose | 0 | 27.9 / 17.9 | 26.8 / 15.8 | 21.8 / 15.5 | 19.6 / 15.7 | 19.2 / 15.5 |
| scalp | 0 | 34.5 / 11.7 | 46.2 / 5.7 | 36.0 / 5.6 | 30.2 / 5.6 | 29.4 / 5.6 |
| standard | 0 | 36.8 / 16.8 | 35.3 / 10.5 | 32.2 / 8.9 | 28.2 / 8.8 | 20.9 / 8.7 |

**moved from the traced line, mean / max mm; % of length outside the wall; points on the bound**

| body | loop | on the body | float 0.3 | 0.5 | 0.75 |
|---|---|---|---|---|---|
| chin | 0 | 0.131 / 1.089; 0.0; 2 | 0.182 / 1.012; 0.0; 2 | 0.210 / 1.023; 0.0; 2 | 0.231 / 1.169; 0.0; 2 |
| ear | 0 | 0.124 / 0.769; 0.0; 0 | 0.193 / 0.782; 0.0; 0 | 0.228 / 0.804; 0.0; 0 | 0.251 / 0.847; 0.0; 0 |
| eye | 0 | 0.175 / 1.095; 0.0; 4 | 0.230 / 1.093; 0.0; 6 | 0.272 / 1.091; 0.0; 6 | 0.297 / 1.091; 0.0; 6 |
| larynx_large | 0 | 0.161 / 1.674; 0.2; 10 | 0.207 / 1.605; 0.2; 6 | 0.235 / 1.549; 0.4; 7 | 0.265 / 1.471; 0.4; 8 |
| larynx_large | 1 | 0.177 / 0.734; 4.3; 3 | 0.220 / 0.736; 4.3; 3 | 0.252 / 0.741; 4.3; 3 | 0.294 / 0.765; 4.3; 3 |
| larynx_small | 0 | 0.250 / 1.874; 0.0; 7 | 0.300 / 1.795; 0.0; 7 | 0.332 / 1.762; 0.0; 9 | 0.356 / 1.745; 0.0; 9 |
| larynx_small | 1 | 0.323 / 1.106; 0.0; 1 | 0.347 / 1.064; 0.0; 1 | 0.394 / 1.125; 0.0; 2 | 0.429 / 1.197; 0.0; 2 |
| nose | 0 | 0.124 / 0.550; 0.0; 0 | 0.203 / 0.525; 0.0; 0 | 0.238 / 0.550; 0.0; 0 | 0.250 / 0.768; 0.0; 0 |
| scalp | 0 | 0.043 / 0.542; 0.0; 0 | 0.071 / 0.452; 0.0; 0 | 0.081 / 0.520; 0.0; 0 | 0.084 / 0.662; 0.0; 0 |
| standard | 0 | 0.117 / 0.485; 0.0; 0 | 0.186 / 0.525; 0.0; 0 | 0.207 / 0.600; 0.0; 0 | 0.214 / 0.736; 0.0; 0 |

The scorecard's own measures, as traced → float 0.5, and its line-noise table for 0, 0.3 and 0.5:

| body | loop | steer RMS ° | steer max ° | turn RMS ° | wobble RMS mm | sharp turns per 100 mm | zigzag ° per 100 mm | turned 30° max mm | turned 60° max mm |
|---|---|---|---|---|---|---|---|---|---|
| chin | 0 | 8.5 → 5.0 | 42.0 → 18.2 | 16.3 → 9.8 | 0.25 → 0.22 | 5.1 → 2.1 | 151 → 48 | 0.9 → 0.8 | 0.0 |
| ear | 0 | 6.0 → 1.9 | 41.7 → 5.5 | 18.2 → 10.1 | 0.25 → 0.20 | 6.5 → 2.3 | 310 → 126 | 0.8 → 0.3 | 0.8 → 0.4 |
| eye | 0 | 10.1 → 6.5 | 67.7 → 28.4 | 18.5 → 11.9 | 0.30 → 0.27 | 7.4 → 4.0 | 196 → 83 | 4.6 → 5.1 | 4.6 → 5.1 |
| larynx_large | 0 | 8.3 → 3.5 | 84.7 → 21.4 | 17.2 → 9.9 | 0.29 → 0.24 | 7.7 → 3.0 | 278 → 108 | 1.0 → 0.7 | 1.0 → 0.7 |
| larynx_large | 1 | 15.7 → 5.5 | 98.0 → 19.1 | 19.2 → 8.8 | 0.41 → 0.34 | 7.7 → 7.3 | 374 → 137 |  |  |
| larynx_small | 0 | 9.6 → 3.8 | 65.3 → 11.4 | 16.3 → 8.1 | 0.29 → 0.23 | 9.1 → 1.5 | 306 → 84 | 5.2 | 0.1 |
| larynx_small | 1 | 9.2 → 3.6 | 35.6 → 10.8 | 15.1 → 6.8 | 0.37 → 0.28 | 12.5 → 4.0 | 406 → 142 |  |  |
| nose | 0 | 6.8 → 4.7 | 20.2 → 15.2 | 15.1 → 8.9 | 0.25 → 0.21 | 7.1 → 0.6 | 171 → 44 | 0.3 → 0.2 | 0.3 → 0.2 |
| scalp | 0 | 2.6 → 2.1 | 14.9 → 6.3 | 6.8 → 5.1 | 0.12 → 0.11 | 0.8 → 0.6 | 41 → 8 | 0.0 | 0.0 |
| test_bolus_standard | 0 | 4.4 → 2.1 | 20.6 → 6.5 | 10.2 → 4.8 | 0.18 → 0.13 | 4.1 → 0.5 | 212 → 54 | 0.0 | 0.0 |

**wobble RMS mm**

| body | as traced | on the body (l-02) | float 0.3 | float 0.5 |
|---|---|---|---|---|---|---|---|
| chin | 0.247 | 0.236 | 0.223 | 0.218 | 0.230 | 0.199 | 0.197 |
| ear | 0.254 | 0.254 | 0.221 | 0.202 | 0.243 | 0.243 | 0.243 |
| eye | 0.302 | 0.286 | 0.276 | 0.270 | 0.270 | 0.230 | 0.230 |
| larynx_large | 0.303 | 0.283 | 0.262 | 0.253 | 0.271 | 0.256 | 0.252 |
| larynx_small | 0.318 | 0.276 | 0.256 | 0.247 | 0.255 | 0.244 | 0.242 |
| nose | 0.247 | 0.236 | 0.215 | 0.208 | 0.227 | 0.227 | 0.227 |
| scalp | 0.116 | 0.118 | 0.110 | 0.107 | 0.117 | 0.117 | 0.117 |
| test_bolus_standard | 0.184 | 0.167 | 0.137 | 0.127 | 0.157 | 0.157 | 0.157 |

**sharp turns per 100 mm**

| body | as traced | on the body (l-02) | float 0.3 | float 0.5 |
|---|---|---|---|---|---|---|---|
| chin | 5.1 | 3.8 | 2.8 | 2.1 | 2.1 | 2.9 | 2.5 |
| ear | 6.5 | 7.3 | 4.7 | 2.3 | 7.3 | 7.3 | 7.3 |
| eye | 7.4 | 5.2 | 4.0 | 4.0 | 4.7 | 3.5 | 3.5 |
| larynx_large | 7.7 | 6.2 | 4.1 | 3.5 | 6.2 | 5.4 | 4.9 |
| larynx_small | 10.2 | 8.2 | 3.7 | 2.3 | 7.2 | 7.1 | 6.9 |
| nose | 7.1 | 6.5 | 0.6 | 0.6 | 5.4 | 6.0 | 6.0 |
| scalp | 0.8 | 0.4 | 0.6 | 0.6 | 0.4 | 0.4 | 0.4 |
| test_bolus_standard | 4.1 | 3.1 | 0.7 | 0.5 | 3.2 | 3.2 | 3.2 |

**zigzag, degrees per 100 mm**

| body | as traced | on the body (l-02) | float 0.3 | float 0.5 |
|---|---|---|---|---|---|---|---|
| chin | 151 | 119 | 59 | 48 | 123 | 88 | 87 |
| ear | 310 | 278 | 170 | 126 | 274 | 274 | 274 |
| eye | 196 | 160 | 93 | 83 | 137 | 85 | 85 |
| larynx_large | 289 | 208 | 135 | 112 | 196 | 179 | 178 |
| larynx_small | 338 | 220 | 130 | 102 | 194 | 180 | 176 |
| nose | 171 | 131 | 63 | 44 | 133 | 133 | 133 |
| scalp | 41 | 34 | 8 | 8 | 30 | 30 | 30 |
| test_bolus_standard | 212 | 175 | 77 | 54 | 164 | 164 | 164 |

- **The turn in space falls by a quarter to nearly a half** where on the body it fell by a tenth
  (standard 10.0 → 5.6 degrees RMS at 2 mm, ear 15.8 → 10.0, chin 13.3 → 9.5; scalp, low already,
  5.3 → 4.5), and the zigzag to between a fifth and two fifths of the traced line's (nose 171 → 44,
  scalp 41 → 8, larynx_small 338 → 102).
- Sharp turns per 100 mm fall to under 1 on nose, scalp and the standard bolus and to 2 to 4 on the
  rest.
- The steer is l-02's, a little lower: floating does not move the line sideways.
- Most of the gain is had by 0.3 mm; 0.75 adds little.
- **The brief's five degrees is still not reached** except on scalp (4.5) and nearly on the standard
  bolus (5.6): the other six stay at 8 to 15.
- **The scorecard still calls the line noisy on the same six bodies**: its wobble is 0.20 to 0.27 mm
  RMS on them (0.34 on larynx_large's small rim) against a threshold of 0.2.
- The line is at most 0.5 mm outside the body and nowhere inside it
  (`ALineAllowedToFloat_IsNeverInsideTheBody_NorFurtherOutThanItWasAllowed`).

## What it did downstream

### The loft

| body | verdict | seal breached | ripple p99 ° | slope max ° | face roughness p99 mm | roughest patch mm | cavity edge wobble RMS mm | under 1 mm by the cut mm² | land p10 mm |
|---|---|---|---|---|---|---|---|---|---|
| chin | PASS | 0 | 25.6 → 14.5 | 89.9 → 79.0 | 0.10 → 0.11 | 0.17 → 0.12 | 0.28 → 0.29 | 1591 → 1824 | 2.8 → 2.7 |
| ear | PASS | 0 | 21.5 → 8.4 | 49.6 → 28.3 | 0.09 → 0.04 | 0.11 → 0.04 | 0.27 | 89 | 2.1 |
| eye | PASS | 0 | 50.3 → 22.0 | 72.8 → 51.6 | 0.11 → 0.07 | 0.10 → 0.08 | 0.35 → 0.32 | 216 → 224 | 2.4 → 2.2 |
| larynx_large | REFUSE (CutterCrossesItself) | 0 | 62.1 → 52.9 | 90.0 | - | - | - | - | - |
| larynx_small | PASS | 0 | 25.7 → 12.7 | 89.8 → 74.9 | 0.14 → 0.12 | 0.21 → 0.14 | 0.30 | 412 → 385 | 3.1 → 2.9 |
| nose | PASS | 0 | 20.4 → 14.1 | 44.2 → 42.6 | 0.07 → 0.05 | 0.05 → 0.04 | 0.24 → 0.23 | 20 → 40 | 1.9 → 1.7 |
| scalp | PASS | 0 | 7.2 → 5.5 | 50.2 → 49.4 | 0.03 → 0.05 | 0.11 → 0.09 | 0.16 → 0.14 | 1409 → 1460 | 2.9 |
| test_bolus_standard | PASS | 0 | 11.5 → 5.2 | 36.1 → 24.1 | 0.03 → 0.02 | 0.03 → 0.04 | 0.16 → 0.15 | 93 → 84 | 3.1 → 2.9 |

### The height field

| body | verdict | seal breached | ripple p99 ° | slope max ° | face roughness p99 mm | roughest patch mm | cavity edge wobble RMS mm | under 1 mm by the cut mm² | land p10 mm |
|---|---|---|---|---|---|---|---|---|---|
| chin | PASS | n/a | 28.8 → 25.5 | 73.2 → 72.0 | 0.15 → 0.14 | 0.17 → 0.19 | 0.26 | 2084 → 2213 | 3.4 → 3.3 |
| ear | PASS | n/a | 24.0 → 18.1 | 48.8 → 44.0 | 0.10 → 0.07 | 0.16 → 0.13 | 0.27 | 93 → 96 | 2.2 → 2.1 |
| eye | PASS | n/a | 22.1 → 22.3 | 68.3 → 64.0 | 0.13 → 0.12 | 0.16 → 0.17 | 0.32 → 0.31 | 243 → 257 | 2.4 → 2.2 |
| larynx_large | PASS | n/a | 34.7 → 31.1 | 87.6 | 0.17 → 0.16 | 0.32 → 0.29 | 0.34 → 0.33 | 1815 → 1872 | 3.1 → 3.0 |
| larynx_small | PASS | n/a | 30.7 → 30.0 | 77.5 → 76.8 | 0.17 → 0.16 | 0.28 → 0.19 | 0.30 → 0.27 | 392 → 394 | 3.0 → 2.9 |
| nose | PASS | n/a | 26.2 → 12.9 | 51.6 → 43.6 | 0.11 → 0.07 | 0.15 → 0.07 | 0.24 → 0.23 | 45 → 35 | 2.0 → 1.8 |
| scalp | PASS | n/a | 21.0 → 20.8 | 70.8 → 70.4 | 0.12 | 0.15 → 0.13 | 0.13 | 750 → 760 | 2.8 → 2.7 |
| test_bolus_standard | PASS | n/a | 10.7 → 8.7 | 42.1 → 31.5 | 0.04 | 0.10 → 0.09 | 0.16 → 0.14 | 75 → 68 | 3.2 → 3.0 |

### The halves the loft makes

| body | thinnest section, % of longest side | tipping angle ° | sharpest exit edge over 1 mm ° | longest stretch of exit edge under 45° mm | holes in the mating face | cavity edge zigzag ° per 100 mm | cavity edge off the line, mean mm | face bend ° per 10 mm |
|---|---|---|---|---|---|---|---|---|
| chin | 1.1 → 0.9 | 26.9 | 12.6 → 13.4 | 109.9 → 108.5 | 0 | 318 → 244 | 0.33 → 0.29 | 11.1 → 10.9 |
| ear | 2.4 | 7.4 | 29.2 → 30.6 | 31.1 → 32.0 | 0 | 355 → 324 | 0.10 → 0.27 | 3.0 → 2.9 |
| eye | 2.7 → 2.5 | 9.0 → 9.2 | 38.5 → 42.2 | 8.7 → 10.7 | 0 | 260 → 164 | 0.20 → 0.26 | 13.8 → 13.2 |
| larynx_large | - | - | - | - | - | - | - | - |
| larynx_small | 2.5 | 16.7 | 16.7 → 19.3 | 20.9 → 27.2 | 0 | 400 → 314 | 0.60 → 0.69 | 11.7 |
| nose | 3.4 → 3.5 | 2.1 → 1.8 | 42.1 → 42.5 | 3.5 → 3.9 | 0 | 200 → 99 | 0.09 → 0.24 | 12.8 → 11.2 |
| scalp | 1.3 | 14.4 | 47.9 → 48.7 | 0.0 | 0 | 188 → 175 | 0.16 → 0.14 | 5.3 → 5.5 |
| test_bolus_standard | 1.6 | 3.8 → 3.7 | 36.0 → 40.1 | 6.1 → 4.5 | 0 | 274 → 144 | 0.07 → 0.17 | 5.4 → 4.2 |

### The halves the height field makes

| body | thinnest section, % of longest side | tipping angle ° | sharpest exit edge over 1 mm ° | longest stretch of exit edge under 45° mm | holes in the mating face | cavity edge zigzag ° per 100 mm | cavity edge off the line, mean mm | face bend ° per 10 mm |
|---|---|---|---|---|---|---|---|---|
| chin | 0.8 → 0.7 | 26.9 → 27.0 | 1.4 → 5.1 | 112.0 → 112.1 | 2 → 0 | 215 → 221 | 0.25 → 0.33 | 13.7 |
| ear | 2.4 | 7.4 | 30.5 | 41.6 → 42.0 | 0 | 341 → 340 | 0.13 → 0.29 | 3.6 |
| eye | 2.0 → 2.1 | 5.8 → 6.1 | 21.3 → 21.8 | 11.2 → 12.0 | 0 | 180 → 172 | 0.21 → 0.28 | 14.3 → 13.8 |
| larynx_large | 1.0 | 32.6 | 18.7 | 48.6 → 50.2 | 0 | 388 → 391 | 0.85 → 0.88 | 17.2 → 16.9 |
| larynx_small | 2.4 → 2.3 | 16.6 → 16.7 | 20.0 → 20.2 | 14.2 → 15.0 | 0 | 297 → 257 | 0.37 → 0.41 | 13.5 → 13.6 |
| nose | 3.4 | 2.6 → 2.8 | 44.3 → 44.5 | 1.6 → 1.2 | 0 | 124 → 116 | 0.20 → 0.32 | 13.5 → 12.7 |
| scalp | 1.3 | 13.9 | 9.0 → 8.8 | 6.7 → 6.6 | 1 | 107 → 112 | 0.19 → 0.22 | 8.5 |
| test_bolus_standard | 1.6 | 2.9 | 44.0 → 43.9 | 10.7 → 10.6 | 0 | 170 → 152 | 0.09 → 0.17 | 4.2 → 3.9 |

**The gates hold**: the loft parts the same seven and refuses larynx_large as before, the height
field parts all eight, no loft's seal is breached. Over the quality columns the scorecard counts 122
cells better and 52 worse (l-02: 115 and 30). The loft's ripple p99 is lower than l-02's on every
body (chin 24.5 → 14.5, ear 12.0 → 8.4).

What it costs, from the quality columns:

- chin Loft: 6 better, 8 worse: thinnest section, % of the half's longest side: 1.08 → 0.9; thinnest section mm: 1.02 → 0.86; % of line with land under 2 mm: 1.4 → 2.4; face p99 mm: 0.1 → 0.11; under 1 mm by the cut mm²: 1591 → 1824; under 2 mm by the cut mm²: 2842 → 3251; under 45° mm, both halves: 149 → 158; off flat face − line mm: -1.6 → -1.46
- chin Field: 10 better, 5 worse: thinnest section, % of the half's longest side: 0.85 → 0.74; thinnest section mm: 0.8 → 0.7; % of line with land under 2 mm: 0 → 0.7; roughest patch mm: 0.17 → 0.19; under 1 mm by the cut mm²: 2084 → 2213
- ear Loft: 6 better, 3 worse: land median mm: 4.38 → 4.15; % of line with land under 2 mm: 6.9 → 8.2; off the traced max mm: 0.49 → 0.78
- ear Field: 5 better, 2 worse: % of line with land under 2 mm: 6.5 → 8.2; off the traced max mm: 0.5 → 0.75
- eye Loft: 12 better, 3 worse: land p10 mm: 2.37 → 2.19; % of line with land under 2 mm: 5.1 → 6.9; thin end ÷ thick end: 0.86 → 0.68
- eye Field: 7 better, 5 worse: land p10 mm: 2.39 → 2.2; % of line with land under 2 mm: 4.6 → 6.9; roughest patch mm: 0.16 → 0.17; under 1 mm by the cut mm²: 243 → 257; under 2 mm by the cut mm²: 506 → 535
- larynx_large Loft: 3 better, 0 worse
- larynx_large Field: 9 better, 0 worse
- larynx_small Loft: 9 better, 3 worse: land p10 mm: 3.08 → 2.91; lip under 30° % of edge: 2.8 → 4.4; under 2 mm by the cut mm²: 701 → 739
- larynx_small Field: 8 better, 2 worse: lip under 30° % of edge: 5.6 → 6.4; under 2 mm by the cut mm²: 1154 → 1247
- nose Loft: 6 better, 8 worse: tips at °: 2.1 → 1.8; land p10 mm: 1.91 → 1.74; land median mm: 2.53 → 2.4; % of line with land under 2 mm: 23.7 → 29.8; off the traced max mm: 0.25 → 0.78; under 1 mm by the cut mm²: 20.5 → 39.5; under 2 mm by the cut mm²: 72.3 → 94; under 45° mm, both halves: 3.5 → 4.5
- nose Field: 10 better, 3 worse: land p10 mm: 2.02 → 1.77; % of line with land under 2 mm: 8.3 → 17.9; off the traced max mm: 0.64 → 0.73
- scalp Loft: 6 better, 2 worse: face p99 mm: 0.03 → 0.05; under 2 mm by the cut mm²: 2099 → 2215
- scalp Field: 6 better, 1 worse: lip under 30° % of edge: 1.3 → 1.7
- test_bolus_standard Loft: 9 better, 4 worse: land p10 mm: 3.13 → 2.94; % of line with land under 2 mm: 1.2 → 1.9; off the traced max mm: 0.23 → 0.67; roughest patch mm: 0.03 → 0.04
- test_bolus_standard Field: 10 better, 3 worse: land p10 mm: 3.17 → 3; % of line with land under 2 mm: 1 → 1.2; off the traced max mm: 0.43 → 0.57

The pattern in that list is one thing: **the land is narrower by about 0.2 mm all the way round**
(p10 2.37 → 2.19 on eye, 1.91 → 1.74 on nose, 3.13 → 2.94 on the standard bolus), because the line
now stands that far out from the body into a wall that is 2 mm wide, and more of the line has under
2 mm of land (nose 24% → 30% on the loft, 8% → 18% on the height field). chin's thinnest section
falls from 1.02 to 0.86 mm. At the thicker wall of l-03 a fifth of a millimetre of land is nothing;
this run was not repeated there.

The line also no longer lies on the body, which other code may count on. The one place found is the
line editor, which seeds its handles from the line: `BeginPartingLineEdit` now puts any point that
is off the body back onto it before seeding (`AFloatingLine_IsPutOnTheBodyAsItIsTakenIntoTheEditor`),
so a floating line taken into the editor becomes an on-body line there.

## What the pictures show

- **`chin-`, `ear-`, `test_bolus_standard-fairing.jpg`** (traced orange, floating blue): in the
  close-ups from along the wall the blue line runs straight over the dips between facet edges,
  where the orange one and l-02's follow each facet down and up. From onto the wall the two lie
  together, and in the whole views they cannot be told apart.
- `nose-flange.jpg` beside l-01's and l-02's: the loft's face down the axis has almost no streaks
  left and its edge at the line is a clean curve; the cut halves look the same as before. The
  other bodies' sheets were not compared one by one.

## Kept

As an option (`SurfaceToleranceMm`, zero by default and zero in the view), not switched on. It does
the most for the measured noise of anything tried and passes every gate, and it changes what the
parting line is: a curve near the body in place of a curve on it. That, and the fifth of a
millimetre of land, are for the owner to weigh.
