[![N|Solid](https://4.bp.blogspot.com/-79Hg_oVZLg0/WY80mJfaNqI/AAAAAAAAHfU/Pa6p0ThbNbkX5FZAHvCBtvR7bM0ALTvQwCLcBGAs/s1600/logopng%2B%25281%2529.png)](https://hermespasser.github.io/pages/tilecon.html)
<br />

Convert old RPG Maker tilesets to RPG Maker MV tileset format.

Supported tilesets (with varying  degrees of success):
 - 95
 - Sim 95 (97)
 - Alpha for Mobile
 - 2000/2003
 - XP
 - VX/Ace
 
 It also includes an option to define the size of the tile so you can try convert non rpg maker tilesets. 

## How to use

The program is split in two tabs, the converter and the editor. There is also a button labeled *split and save* which crops each tile from the given tileset and saves into individual image files.  

**Converter**  

Tilecon's raison d'être. It takes a tileset as input and reorganize the tiles in a way that RMMV undertand. You can set if you want the tiles to be aligned into the sides, center or have them strenched and set a color to be used as transparency.   

**Editor**

It's like the converter but interactive. You can choose individually which tiles you want to place in the output tileset image having the aligment and streching options separated to each tile.  

## Project structure

| Project | What it is | Runs on |
|---|---|---|
| `Lib` | The conversion logic (converters, editor, tileset types, export). Works on the `IImage` interface and depends on no image library. | Any OS |
| `Lib.Drawing` | `IImage` backend using `System.Drawing` (GDI+). Used by the WinForms app. | Windows |
| `Lib.Skia` | `IImage` backend using SkiaSharp. Gives the same pixels as the GDI+ one. | Windows, Linux, macOS |
| `Project` | The WinForms app (Tileset Converter MV). | Windows |
| `Lib.Tests` | Converts the sample tilesets and runs the editor, comparing the results with the expected images, with SkiaSharp everywhere and also with System.Drawing on Windows. | Any OS |
| `Project.Tests` | Drives the WinForms controls (editor and converter tabs) without showing them. | Windows |

New frontends (a CLI, a Linux UI...) only need `Lib` plus one of the backends.

## Building

You will need the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0).

**Windows**: open `tilecon.sln` with Visual Studio or run, from the repository folder:

```
dotnet build tilecon.sln
dotnet test tilecon.sln
```

**Linux/macOS**: the WinForms app does not run there, but the Lib and its tests do:

```
dotnet test Lib.Tests/Lib.Tests.csproj
```

To also compile the WinForms projects (only compile, not run) on Linux/macOS:

```
dotnet build tilecon.sln -p:EnableWindowsTargeting=true
```

`EnableWindowsTargeting` allows building Windows projects outside Windows.

## Images


### Converter
![alt tag](https://2.bp.blogspot.com/-JiRk-mooXas/WSnclbmfVII/AAAAAAAAHIE/2Siv2VXsomgIVfSVL5BLyM-GRD19BcxqQCLcB/s320/1.png)
<br />

### Editor
![alt tag](https://3.bp.blogspot.com/-Jlh7tJ_OU9g/WSncl_BqTaI/AAAAAAAAHII/p_go504wabcYNbm_tw6kpTfet1uIis77wCLcB/s320/2.png)


## Download & Versions

[in the website](https://hermespasser.github.io/pages/tilecon.html#versions)
