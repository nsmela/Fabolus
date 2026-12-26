# A fixture's saved mould against a replay of its own history

Each fixture's history (smooth, turn, mould) replayed unchanged, and the two things it passes through laid
against the mould the fixture was saved with. Distances are in millimetres: median / 90th percentile /
99th percentile / greatest. The control is the same thing laid against the replayed mould, where only the
mouths of the channels keep it off. A step is named when its ninetieth percentile against the saved mould is
over 0.05 mm and over twice the control's. The shell is built round the body, so where the body is
named the shell is off the saved walls as a matter of course and the mould step cannot be told from it.

| body | history | the replayed body off the saved mould's cavity | control: off the replayed mould's | the shell the mould step builds, off the saved mould's outer walls | control: off the replayed mould's | shell beyond the saved mould (+) or inside it (-), median mm | share of the shell over 0.05 mm off the saved mould | the two part at |
|---|---|---|---|---|---|---|---|---|
| chin | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.068 / 0.213 / 0.437 / 2.1 | 0 / 0 / 0 / 2.196 | 0.146 / 0.486 / 0.779 / 2.927 | 0 / 0 / 0 / 2.921 | 0.138 | 89.1% | the body (smooth or turn); the mould step cannot be told from it |
| ear | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.079 / 0.277 / 0.511 / 1.715 | 0 / 0 / 0.141 / 1.715 | 0.161 / 0.443 / 0.563 / 1.758 | 0 / 0 / 0 / 1.742 | 0.161 | 75.2% | the body (smooth or turn); the mould step cannot be told from it |
| eye | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.104 / 0.375 / 0.677 / 2.287 | 0 / 0 / 0.532 / 2.287 | 0.268 / 0.692 / 1.955 / 2.763 | 0 / 0 / 0 / 2.748 | 0.268 | 90.8% | the body (smooth or turn); the mould step cannot be told from it |
| larynx_large | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.021 / 0.119 / 0.344 / 1.289 | 0 / 0 / 0 / 1.289 | 0.171 / 0.616 / 1.056 / 1.777 | 0 / 0 / 0 / 1.777 | -0.076 | 78.1% | the body (smooth or turn); the mould step cannot be told from it |
| larynx_small | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.08 / 0.279 / 0.53 / 1.699 | 0 / 0 / 0 / 1.699 | 0.194 / 0.452 / 0.521 / 2.721 | 0 / 0 / 0 / 2.721 | 0.174 | 84.6% | the body (smooth or turn); the mould step cannot be told from it |
| nose | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.105 / 0.292 / 0.504 / 1.49 | 0 / 0 / 0 / 1.551 | 0.18 / 0.859 / 1.24 / 2.796 | 0 / 0 / 0 / 2.793 | 0.179 | 88.8% | the body (smooth or turn); the mould step cannot be told from it |
| scalp | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.022 / 0.144 / 0.353 / 1.576 | 0 / 0 / 0 / 1.579 | 0.047 / 0.309 / 0.782 / 2.644 | 0 / 0 / 0 / 2.485 | 0.044 | 48.8% | the body (smooth or turn); the mould step cannot be told from it |
| test_bolus_standard | SmoothSettings, RotateCommand, ConcaveMouldDefinition | 0.033 / 0.124 / 0.292 / 2.109 | 0 / 0 / 0 / 2.115 | 0.06 / 0.291 / 0.653 / 2.598 | 0 / 0 / 0 / 2.596 | 0.052 | 55.3% | the body (smooth or turn); the mould step cannot be told from it |
