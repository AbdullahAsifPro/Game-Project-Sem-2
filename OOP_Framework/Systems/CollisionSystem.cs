using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GameFrameWork.Systems
{
    public class CollisionSystem
    {
        public void Update(List<GameObject> objects)
        {
            // Naive O(N^2) check
            for (int i = 0; i < objects.Count; i++)
            {
                for (int j = i + 1; j < objects.Count; j++)
                {
                    GameObject a = objects[i];
                    GameObject b = objects[j];

                    if (!a.IsActive || !b.IsActive) continue;

                    if (a.CollisionBounds.IntersectsWith(b.CollisionBounds))
                    {
                        a.OnCollision(b);
                        b.OnCollision(a);
                    }
                }
            }
        }
    }
}
