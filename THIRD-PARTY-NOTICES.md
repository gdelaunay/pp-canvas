# Third-party notices

Components redistributed with Pp.Canvas. Dependencies used only to build or test the project are not listed.

## microsoft/fluentui

https://github.com/microsoft/fluentui — `reference/hue-snapping.json` (from `packages/react-components/theme-designer/src/colors/hueMap.ts`) and `src/Typing/BrandPalette.cs` (port of `packages/react-components/theme-designer/src/{colors,utils}`), both embedded in the `Pp.Canvas` assembly. MIT License, Copyright (c) Microsoft Corporation (text below).

## Power Apps control catalog descriptions

`reference/controls.json` and `reference/app-screen.json` — one-line property descriptions (2,435 + 26), copied from the Power Apps control catalog (via pp-toolkit) for a future studio front end; read as an embedded resource by the engine. Text © Microsoft Corporation, translated where in French. Not affiliated with or endorsed by Microsoft.

## Power Apps classic icons

`reference/icons-rendered.json` — the 180 classic `Icon` control pictograms, traced from the Power Apps web player. Artwork © Microsoft Corporation; no license is published for this set (the modern `Icon` control equivalents are Fluent, MIT). Reproduced solely to render apps the way the player does; not affiliated with or endorsed by Microsoft. Used for internal rendering only, never as this project's identity. Not read by the engine.

## .NET packages in the `Pp.Canvas` assembly

The assembly references the following NuGet packages, all under the MIT License.

### microsoft/Power-Fx (fork Pp.PowerFx)

https://github.com/microsoft/Power-Fx — Pp.PowerFx.Core, Pp.PowerFx.Interpreter, Pp.PowerFx.Json (fork gdelaunay/pp-power-fx, unchanged MIT License, Copyright (c) Microsoft Corporation), Microsoft.PowerFx.Transport.Attributes.

### aaubry/YamlDotNet

https://github.com/aaubry/yamldotnet — YamlDotNet.
