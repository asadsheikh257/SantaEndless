# Approved design record

The owner approved the Snow theme in this conversation and requested clear instructions for Codex to implement it. This package records that approval; the implementation has not been performed by ChatGPT.

Authoritative visual: References/Approved_Snow_Gameplay.png
Dimensions: 941 x 1672 pixels, RGB.
SHA-256: 3030b0dd8d82bcd72d4e1954b861e87dbcd77831adc432c1531097a018a93b0a
Origin: generated concept edit of the actual game's LightOn capture from revision 10cdff1ca725fba838f5588f3e55b9a6f878174f.
Original game capture: https://github.com/asadsheikh257/SantaEndless/blob/10cdff1ca725fba838f5588f3e55b9a6f878174f/docs/ChaserDirectionalLightAB/Evidence/Screenshots/LightOn.png

## What the approval covers

| Part | Required visual treatment |
| --- | --- |
| Main road | White and pale icy-blue packed snow across the existing cobblestones; restrained gray/blue underlying detail, readable surface scale, no blank-white plane. |
| Pavements | Snow settled into stone joints and on top surfaces; retain road-edge separation. |
| Roofs and bridge tops | Broad white snow coloration over existing roof/ledge islands with gentle cool shading and retained structure. |
| Fences and posts | Visible pale snow/frost on top/rail/post surface art, with recognizable wood/stone below. |
| Buildings | Lighter cream/slate/blue and muted evergreen surfaces, restrained brick-red trim and warm amber windows. Preserve facade and roof UV geometry. |
| Sky | Cool winter lavender-blue atmosphere using the existing sky/cloud setup; no new volumetric/cloud geometry or lights. |
| Readability | Santa stays red, coins stay gold and obstacles remain recognizable against the lighter world. |

Palette guide for environment artwork: snow #F2F6FA; packed snow #D2E1EC; shaded snow #8BA6BF; wall cream #E6DED1; evergreen #34584D; window amber #FFC86A. Judge these on actual material surfaces under the preserved game lighting; do not demand literal screenshot RGB equality under every shadow.

The image is an art reference rather than pixel-exact engine ground truth. Match its approved surface appearance while preserving the actual game. Do not change HUD, Santa/chaser, camera, lane/collision geometry or gameplay to mimic differences introduced by the concept image. The approval is for the environment style, not for changing those systems.

## Explicit boundaries

The first pass uses textures/material variants. Preserve meshes, curved-world behavior, original resources, performance settings and owner local edits. Three-dimensional snowcaps, snowfall, new lights, new trees/gifts and replacing obstacle silhouettes require a separate specific decision.

Painted scary motifs on building atlas islands may be replaced with frost/window art. Existing gravestone/monster obstacle models remain; they were visible in the approved concept. A texture cannot silently turn those meshes into different props.

Use real Unity evidence. An actual visual mismatch cannot be cleared by renaming an image, showing the concept again, postprocessing a screenshot or reporting only a clean compile.

No final texture images are supplied in this package. Codex must author/import the new winter textures from the existing source artwork and validate their UVs in Unity. If a required tool or map cannot be produced, return a precise asset request and explicit incomplete status.
