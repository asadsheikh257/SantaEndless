# Texture creation specification

Use the approved gameplay image for the overall winter color/coverage, the original texture for the exact layout, and the original mesh UVs for correctness. A map's source filename alone does not prove it is used; resolve consumers first.

## Universal requirements

- Actual output must be a material-ready texture asset. Do not crop snow from the full gameplay screenshot and use it as a complete atlas.
- Preserve original UV islands, shapes, coordinates, orientation and scale, plus intentional alpha/cutout regions. Do not invent new windows, swap islands or pack a new layout.
- Preserve or improve existing gutter edge colors within the existing padding footprint to avoid mip seams without moving the islands.
- Keep source detail that reads at gameplay distance. Snow coloration must have fine surface variation and cool creases rather than noise that flickers or large repeated footprints.
- Start at 1024x1024 for the six inspected texture samples. Verify other dimensions locally.
- Create new _Snow PNGs/material variants; originals and their GUIDs remain untouched.
- Generate only genuinely distinct required art. Share a completed map across matching consumers. Reuse unchanged correct resources.
- Inspect material channel requirements. Do not claim a color map is a validated normal/roughness set or add unused maps.
- If a generation tool drifts UV layout, reject/repair the output using supported source-aware texture/UV authoring and verify on the original mesh. Do not change model UVs to hide a mismatched generation.

## Family A: B001 building atlas

Source family: Assets/3D Runner Engine/Model/Building/Texture/Tx_modelB001*.png

Creation instruction:
Edit this original stylized building texture atlas into a winter Santa-town variant. Keep every pixel region/UV island in its exact layout and preserve alpha. Lighten existing wall regions to muted cream/cool slate; retain architectural shading and wood/stone. Paint snow/frost only into the appropriate top-edge/ledge/trim regions, leaving vertical facades detailed. Preserve the existing windows in the same positions with warm amber/yellow color. Use limited evergreen and brick-red trim only where existing trim islands occur. No new layout, labels, extra facade objects, 3D snow displacement or global white wash.

Variants: inspect all six B001 maps. Treat their distinct source color/layout as applicable; do not paint the first map and assign it indiscriminately to every different atlas.

## Family B: C1 roof/facade atlas

Source family: Assets/3D Runner Engine/Model/Building/Texture/Tx_modelC1-1.tga, -2.tga and -3.tga.

Creation instruction:
Retain the exact multi-part atlas arrangement. Roof islands receive broad soft white snow color over subtly visible roof-tile structure with pale blue creases; vertical wall and door islands remain distinct lighter building materials. Top ledges receive snow edge paint; window positions remain unchanged and warm. Replace painted spooky faces/witch/cat pictures within existing surface islands with simple frost, neutral wood/window details or restrained existing-style decoration. Preserve every island's UV footprint and gutter. Do not turn the whole atlas white, relocate roof pieces or add actual thick snow geometry.

Check separately: roof slopes/ridges, tiny spires, gables, repeated windows, door/brick islands, bridge-adjacent surfaces and far mip appearance.

## Family C: cobblestone floor and pavement

Source: Assets/3D Runner Engine/Model/Floor/Texture/Tx_modelFloor1-1.tga.

Creation instruction:
Keep the existing stone/pavement atlas sections and their boundaries. Create bright snow settled across the stone tops and joints, pale icy-blue packed areas and restrained gray-blue stone underneath. Maintain a readable cobblestone pattern at the existing scale. Preserve border/curb strips. No deep piles, shiny mirror ice, unrelated tire tracks, high-contrast black crack network or featureless solid white. Ensure repetition is unobtrusive where the original map repeats.

## Family D: worn road variants

Sources: Road(1).png, Road(2).png, RoadSpecial.png and Road Low Poly (1).png where actively used.

Creation instruction:
Preserve each source's road orientation, border strips, lane/edge information and UV structure. Cover its surface in coherent white/pale-blue packed snow with subtle worn texture and limited underlying road showing. Keep gameplay readability and edge separation. Do not assume a road atlas is fully seamless in every direction: identify the actual repeat edges first and preserve their continuity. Do not introduce new lane geometry, puddle reflections, giant footprints or arbitrary painted markings.

## Family E: fence/post atlas

Source: Assets/3D Runner Engine/Model/Floor/Texture/Tx_modelFence1-1.tga.

Creation instruction:
Keep rail/post/stone/wood islands in place. Paint restrained snow/frost on existing top and upper-face artwork; retain darker muted wood/stone on vertical areas for shape contrast. Match the roof/road snow hue. Preserve alpha if the actual source uses it. Do not generate new fence geometry or extra snow shell passes.

## Family F: bridge/tunnel/gate

Sources: active Tx_Tunnel*.png and actual shared building/stone materials found during the audit.

Creation instruction:
Preserve each distinct texture's source layout. Snow/lighten top-facing ledges and exposed stone while keeping the bridge arch and structural edges clear; use the same cool snow and warm-window family. Retain tunnel interior contrast and obstacle readability. Resolve whether the bridge uses a building atlas before generating a duplicate tunnel map.

## How to use image tools

Open the original source and approved gameplay reference first. Identify their roles clearly: source atlas = layout invariant; approved gameplay = winter appearance. Use the available image-generation skill for genuinely new raster art and the actual asset-authoring tools for required map conversion/packing/baking.

If the local Codex session lacks an image-generation tool, do not invent one. Prepare TEXTURE_REQUESTS.md containing each exact missing original source path/GUID, an exported UV/layout reference, output dimensions/channels and the applicable family instruction. Mark core missing artwork as BLOCKED. ChatGPT/art support can then supply it. A simple white tint is not an acceptable substitute for the approved snow artwork.
