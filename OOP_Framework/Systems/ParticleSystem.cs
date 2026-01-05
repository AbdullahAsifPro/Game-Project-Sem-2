using System;
using System.Collections.Generic;
using System.Drawing;

namespace GameFrameWork.Systems
{
    public class Particle
    {
        public PointF Position;
        public PointF Velocity;
        public float Lifetime; // in seconds
        public float MaxLifetime;
        public Color Color;
        public float Size;

        public bool IsDead => Lifetime <= 0;

        public void Update(float dt)
        {
            Position.X += Velocity.X * dt;
            Position.Y += Velocity.Y * dt;
            // Simple gravity
            Velocity.Y += 500 * dt; 
            Lifetime -= dt;
        }

        public void Draw(Graphics g)
        {
            float alpha = (Lifetime / MaxLifetime);
            int a = (int)(alpha * 255);
            if (a < 0) a = 0;
            if (a > 255) a = 255;

            using (Brush b = new SolidBrush(Color.FromArgb(a, Color)))
            {
                g.FillEllipse(b, Position.X, Position.Y, Size, Size);
            }
        }
    }

    public class ParticleSystem
    {
        private static ParticleSystem? instance;
        public static ParticleSystem Instance => instance ??= new ParticleSystem();

        private List<Particle> particles = new List<Particle>();
        private Random random = new Random();

        private ParticleSystem() { }

        public void CreateBurst(float x, float y, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                particles.Add(new Particle
                {
                    Position = new PointF(x, y),
                    Velocity = new PointF((float)(random.NextDouble() - 0.5) * 400, (float)(random.NextDouble() - 0.8) * 400),
                    Lifetime = 0.5f + (float)random.NextDouble() * 0.5f,
                    MaxLifetime = 1.0f,
                    Color = color,
                    Size = (float)random.Next(4, 9)
                });
            }
        }

        public void Update(float dt)
        {
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                particles[i].Update(dt);
                if (particles[i].IsDead) particles.RemoveAt(i);
            }
        }

        public void Draw(Graphics g)
        {
            foreach (var p in particles) p.Draw(g);
        }

        public void Clear() => particles.Clear();
    }
}
