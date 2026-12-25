
namespace tilecon.Core
{
    public class Tileset : ITileset
    {
        public readonly byte Size;
        public readonly short Width;
        public readonly short Height;
        public readonly string Name;
        private readonly string? shortName;

        private Tileset(byte tileSize, short width, short height, string name, string? shortName = null)
        {
            Name = name;
            this.shortName = shortName;
            Width = width;
            Height = height;
            Size = tileSize;
        }

        public override string ToString() => Name;
        public short SizeWidth() => Width;
        public short SizeHeight() => Height;
        public byte TileSize() => Size;
        public string TilesetName() => Name;
        public string ShortName() => shortName ?? Name;

        private const string CustomName = "Custom";

        public static Tileset Custom(byte s) => new Tileset(s, -1, -1, CustomName);

        /// <summary>Whether the tileset is a custom one, whatever its tile size.</summary>
        public static bool IsCustom(ITileset t) => t.TilesetName() == CustomName;

        /// <summary>
        /// The tileset to convert: a custom tileset with the given tile size when
        /// <paramref name="t"/> is custom (such as the placeholder in <see cref="InputTilesets"/>),
        /// otherwise <paramref name="t"/> itself.
        /// </summary>
        public static ITileset WithCustomSize(ITileset t, byte size) => IsCustom(t) ? Custom(size) : t;

        public static readonly Tileset R95 = new Tileset(32, 256, 1024, "RPG Maker 95");
        public static readonly Tileset S97 = new Tileset(32, 384, 1024, "Sim RPG Maker 97");
        public static readonly Tileset Alpha = new Tileset(16, 64, 128, "RPG Maker Alpha");

        public static readonly Tileset R2k_2k3_AnimObj = new Tileset(16, 480, 256, "RPG Maker 2000/2003 (Animated Objects)");
        public static readonly Tileset R2k_2k3_AB = new Tileset(16, 480, 256, "RPG Maker 2000/2003 (Tileset A-B)");
        public static readonly Tileset R2k_2k3_A = new Tileset(16, 480, 256, "RPG Maker 2000/2003 (Tileset A)");
        public static readonly Tileset R2k_2k3_B = new Tileset(16, 480, 256, "RPG Maker 2000/2003 (Tileset B)");
        public static readonly Tileset R2k_2k3_Auto = new Tileset(16, 480, 256, "RPG Maker 2000/2003 (Autotiles)");

        public static readonly Tileset XP_Tile = new Tileset(32, 256, -1, "RPG Maker XP");
        public static readonly Tileset XP_Auto = new Tileset(32, 96, 128, "RPG Maker XP (Autotile)");
        public static readonly Tileset XP_AnimatedAuto = new Tileset(32, 384, 128, "RPG Maker XP (Animated Autotile)");

        public static readonly Tileset VX_Ace_A12 = new Tileset(32, 512, 384, "RPG Maker VX/Ace (Tileset A1-2)");
        public static readonly Tileset VX_Ace_A3 = new Tileset(32, 512, 256, "RPG Maker VX/Ace (Tileset A3)");
        public static readonly Tileset VX_Ace_A4 = new Tileset(32, 512, 480, "RPG Maker VX/Ace (Tileset A4)");
        public static readonly Tileset VX_Ace_A5 = new Tileset(32, 256, 512, "RPG Maker VX/Ace (Tileset A5)");
        public static readonly Tileset VX_Ace_BE = new Tileset(32, 512, 512, "RPG Maker VX/Ace (Tileset B-E)");

        public static readonly Tileset MV_A12 = new Tileset(48, 768, 576, "RPG Maker MV (Tileset A1-2)", "A1-2");
        public static readonly Tileset MV_A3 = new Tileset(48, 768, 384, "RPG Maker MV (Tileset A3)", "A3");
        public static readonly Tileset MV_A4 = new Tileset(48, 768, 720, "RPG Maker MV (Tileset A4)", "A4");
        public static readonly Tileset MV_A5 = new Tileset(48, 384, 768, "RPG Maker MV (Tileset A5)", "A5");
        public static readonly Tileset MV_BE = new Tileset(48, 768, 768, "RPG Maker MV (Tileset B-E)", "B-E");
        public static readonly Tileset MV_Other = new Tileset(48, -1, -1, "RPG Maker MV (Others)", "Character");

        /// <summary>
        /// Every tileset that can be converted, in the order a frontend should list them.
        /// The last one is the custom placeholder (tile size 0): replace it with
        /// <see cref="Custom(byte)"/> and the size the user chose before converting.
        /// </summary>
        public static readonly IReadOnlyList<Tileset> InputTilesets = new[]
        {
            R95,
            S97,
            Alpha,
            R2k_2k3_Auto,
            R2k_2k3_AnimObj,
            R2k_2k3_AB,
            R2k_2k3_A,
            R2k_2k3_B,
            XP_Auto,
            XP_Tile,
            VX_Ace_A12,
            VX_Ace_A3,
            VX_Ace_A4,
            VX_Ace_A5,
            VX_Ace_BE,
            Custom(0),
        };

        public static bool IsR2k_2k3(Tileset t)
        {
            return t == R2k_2k3_A
                || t == R2k_2k3_B
                || t == R2k_2k3_AB
                || t == R2k_2k3_Auto
                || t == R2k_2k3_AnimObj;
        }

        public static bool IsMV(Tileset t)
        {
            return t == MV_A12
                || t == MV_A3
                || t == MV_A4
                || t == MV_A5
                || t == MV_BE
                || t == MV_Other;
        }
    }
}
