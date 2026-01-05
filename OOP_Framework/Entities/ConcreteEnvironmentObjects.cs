using System.Drawing;

namespace GameFrameWork.Entities
{
    public class Tree : EnvironmentObject
    {
        public Tree(float x, float y) : base(x, y, 64, 128, "tree_sprite_1767565622482")
        {
            IsSolid = true;
        }
    }

    public class Crate : EnvironmentObject
    {
        public Crate(float x, float y) : base(x, y, 64, 64, "wall_sprite_1767565642019") // Using wall as crate/solid
        {
            IsSolid = true;
        }
    }

    public class LabConsole : EnvironmentObject
    {
        public LabConsole(float x, float y) : base(x, y, 64, 64, "medkit_sprite_1767565658606") // Using medkit as placeholder console
        {
            IsSolid = true;
        }
    }
}
