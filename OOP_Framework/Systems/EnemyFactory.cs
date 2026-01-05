using System.Drawing;
using GameFrameWork.Entities;
using GameFrameWork.Movements;

namespace GameFrameWork.Systems
{
    public static class EnemyFactory
    {
        public static Enemy CreateEnemy(string type, float x, float y, Player target)
        {
            if (type == "Boss_Bottom") return new BossEnemy(x, y, target, RowSide.Bottom);
            if (type == "Boss_Top") return new BossEnemy(x, y, target, RowSide.Top);

            Enemy enemy = new Enemy(x, y, target);

            switch (type)
            {
                case "Speedster":
                    enemy.Health = 1;
                    enemy.Movement = new ChasePlayerMovement(target, 5); // Fast zombie
                    enemy.Sprite = Assets.LoadImage("zombie_blue") ?? Assets.LoadImage("zup");
                    break;

                case "Standard":
                default:
                    enemy.Health = 1;
                    enemy.Movement = new ChasePlayerMovement(target, 2);
                    break;
            }

            return enemy;
        }
    }
}
