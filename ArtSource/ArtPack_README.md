# Robo Convoy — Art Pack v0.2

Copy the Assets folder into a Unity 2D project. PNGs are separate reusable sprites. References are mockups, not runtime UI. SourceAtlases are original generated sheets.

## Unity import
Sprite (2D and UI), Single for individual PNGs; Multiple, grid 256×256 for Convoy/Atlases. Suggested PPU 256, mesh Full Rect for direction frames, bilinear, alpha is transparency, mipmaps off for UI. Use UI Image sliced mode after configuring borders manually. Text is TextMeshPro.

## Limitations
AI-generated angle sequences are candidates, not a validated 360-degree turntable; verify ordering, facing and pivots in Unity. Some small sprites are low resolution and some VFX crops require cleanup; terrain patches are not verified seamless. Turret directions include the base and are not separately layered. All six current screen references are portrait; some show optional mechanics or different turret designs not required by the test. Do not implement those extra mechanics for the test. No Unity runtime testing was performed. Progress fills/track and the new separate controls/icons are programmatically drawn reusable elements.

## Art Bible
Cartoon Desert 2D; fixed elevated orthographic camera; chunky rounded shapes, dark navy outlines (#263044), cel shading, red enemy bodies, yellow weak point, blue turret, cyan reactor, warm orange sandstone. Maintain geometry and light direction across all direction frames. Generate isolated PNG sprites on transparent background, no text or labels, no ground shadows, no panels in gameplay sprite sheets. Use References/Approved_Portrait_Concept.webp and Robot_Master.png as visual references. For new moving assets, request a 4×4 grid of the same object at 22.5-degree steps, fixed camera and consistent pivot; verify every frame. UI artwork must remain textless, with icons separate from buttons whenever possible.

## Portrait UI
1080×1920 reference canvas, safe area, portrait only. Use independent controls, TMP labels, and runtime layout. Screen references are not UI sprites.

## Asset verification
Manifest reports actual PNG dimensions and alpha range. Alpha presence does not guarantee clean edges. Generated sheets and direction order require visual QA.
