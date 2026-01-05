using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GameFrameWork.Entities;
using GameFrameWork.Movements;

namespace GameFrameWork.Systems
{
    public class UIManager
    {
        private Form form;
        private Image menuBg;
        private Random random = new Random();

        public UIManager(Form form)
        {
            this.form = form;
            this.menuBg = Assets.LoadImage("level1")!; // Load menu background here 
        }

        public void Draw(Graphics g, GameState state, float shakeAmount, float damagePulse)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

            // Apply Screen Shake
            if (shakeAmount > 0 && state == GameState.Playing)
            {
                g.TranslateTransform((float)(random.NextDouble() - 0.5) * shakeAmount * 15, (float)(random.NextDouble() - 0.5) * shakeAmount * 15);
            }

            if (state == GameState.Menu)
            {
                DrawBackground(g);
                DrawMainMenu(g);
            }
            else if (state == GameState.Story)
            {
                DrawBackground(g);
                DrawScaryOverlay(g);
                string story = "THE OUTBREAK HAS BEGUN...\n\nYOU ARE THE ZOMBIE SHOOTER.\nDELIVER THE ANTIDOTE TO SAVING HUMANITY.\n\n3 MISSIONS. 2 BOSSES. 1 HERO.\n\n[ CLICK TO START ]";
                Rectangle rect = new Rectangle(50, 100, form.ClientSize.Width - 100, form.ClientSize.Height - 200);
                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(story, new Font("Impact", 28, FontStyle.Bold), Brushes.LimeGreen, rect, sf);
            }
            else if (state == GameState.Playing)
            {
                var levelManager = Game.Instance.LevelManager;
                if (levelManager?.CurrentBackground != null)
                {
                    g.DrawImage(levelManager.CurrentBackground, 
                        new Rectangle(0, 0, form.ClientSize.Width, form.ClientSize.Height), 
                        new Rectangle(0, 0, levelManager.CurrentBackground.Width, levelManager.CurrentBackground.Height), 
                        GraphicsUnit.Pixel);
                }
                
                DrawScaryOverlay(g);
                Game.Instance.Draw(g);
                ParticleSystem.Instance.Draw(g);
                DrawBossUI(g);
                DrawHUD(g); 

                // Damage Pulse
                if (damagePulse > 0)
                {
                    using (Brush b = new SolidBrush(Color.FromArgb((int)(damagePulse * 150), 255, 0, 0)))
                    {
                        g.FillRectangle(b, form.ClientRectangle);
                    }
                }
            }
            else if (state == GameState.GameOver)
            {
                DrawBackground(g);
                DrawScaryOverlay(g);
                DrawStateScreen(g, "MISSION FAILED", "YOU WERE CONSUMED BY THE HORDE", Color.Red);
                DrawButton(g, "RETRY MISSION", 400);
                DrawButton(g, "MAIN MENU", 480);
            }
            else if (state == GameState.Win)
            {
                DrawBackground(g);
                DrawScaryOverlay(g);
                DrawStateScreen(g, "MISSION SUCCESS", "THE CURE IS SECURED", Color.Gold);
                DrawButton(g, "NEXT MISSION", 400);
                DrawButton(g, "MAIN MENU", 480);
            }
        }

        private void DrawBackground(Graphics g)
        {
            if (menuBg != null)
            {
                g.DrawImage(menuBg, 
                    new Rectangle(0, 0, form.ClientSize.Width, form.ClientSize.Height), 
                    new Rectangle(0, 0, menuBg.Width, menuBg.Height), 
                    GraphicsUnit.Pixel);
            }
            else g.Clear(Color.Black);
            
            using (var overlay = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
            {
                g.FillRectangle(overlay, form.ClientRectangle);
            }
        }

        private void DrawMainMenu(Graphics g)
        {
            StringFormat sf = new StringFormat { Alignment = StringAlignment.Center };
            
            float pulse = (float)Math.Sin(DateTime.Now.Ticks / 2000000.0) * 0.05f + 1.0f;
            float titleY = 40; 

            string title = "ZOMBIE SHOOTER";
            using (Font f = new Font("Impact", 70 * pulse, FontStyle.Bold))
            {
                g.DrawString(title, f, Brushes.White, new RectangleF(0, titleY, form.ClientSize.Width, 180), sf);
            }
            
            g.DrawString("SENIOR OPERATIONS EDITION", new Font("Impact", 16, FontStyle.Regular), Brushes.LimeGreen, new RectangleF(0, titleY + 145, form.ClientSize.Width, 40), sf);

            DrawButton(g, "MISSION 1: ALPHA OPERATION", 280);
            DrawButton(g, "MISSION 2: OMEGA STRIKE", 360);
            DrawButton(g, "MISSION 3: FINAL STAND", 440);
            DrawButton(g, "EXIT GAME", 520);
        }

        private void DrawStateScreen(Graphics g, string title, string sub, Color color)
        {
            Rectangle rect = new Rectangle(0, 80, form.ClientSize.Width, 180);
            StringFormat sf = new StringFormat { Alignment = StringAlignment.Center };
            
            g.DrawString(title, new Font("Impact", 80, FontStyle.Bold), Brushes.Black, new Rectangle(4, 84, form.ClientSize.Width, 180), sf);
            g.DrawString(title, new Font("Impact", 80, FontStyle.Bold), new SolidBrush(color), rect, sf);
            
            g.DrawString(sub, new Font("Impact", 22, FontStyle.Regular), Brushes.White, new Rectangle(0, 260, form.ClientSize.Width, 100), sf);
        }

        private void DrawButton(Graphics g, string text, int y)
        {
            Rectangle rect = new Rectangle(form.ClientSize.Width / 2 - 200, y, 400, 55); 
            Point clientMouse = form.PointToClient(Cursor.Position);
            bool isHover = rect.Contains(clientMouse);
            
            if (isHover) {
                rect.X -= 5; rect.Y -= 2; rect.Width += 10; rect.Height += 4;
            }

            Color bgColor = Color.FromArgb(isHover ? 210 : 160, 5, 25, 5);
            using (var b = new SolidBrush(bgColor)) g.FillRectangle(b, rect);
            
            Color borderColor = isHover ? Color.LimeGreen : Color.FromArgb(100, 0, 200, 0);
            using (var p = new Pen(borderColor, isHover ? 2 : 1)) g.DrawRectangle(p, rect);

            StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center };
            g.DrawString(text, new Font("Impact", 15, FontStyle.Regular), isHover ? Brushes.White : Brushes.Silver, rect, sf);
        }

        private void DrawBossUI(Graphics g)
        {
            var bosses = Game.Instance.Objects.OfType<BossEnemy>().Where(b => b.IsActive).ToList();
            if (bosses.Count == 0) return;

            int barWidth = 280; 
            int barHeight = 16;
            int yOffset = 60; 
            int rightMargin = 15;

            foreach (var boss in bosses)
            {
                float healthPercent = (float)boss.Health / boss.MaxHealth;
                int x = form.ClientSize.Width - barWidth - rightMargin;
                int y = yOffset;

                using (var glowPen = new Pen(Color.FromArgb(80, 255, 0, 0), 4))
                {
                    g.DrawRectangle(glowPen, x - 2, y - 2, barWidth + 4, barHeight + 4);
                }

                using (var bgBrush = new SolidBrush(Color.FromArgb(180, 30, 0, 0)))
                {
                    g.FillRectangle(bgBrush, x, y, barWidth, barHeight);
                }

                using (var lgb = new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(x, y, barWidth, barHeight), Color.DarkRed, Color.Red, 0f))
                {
                    g.FillRectangle(lgb, x, y, (int)(barWidth * healthPercent), barHeight);
                }

                using (var borderPen = new Pen(Color.White, 1))
                {
                    g.DrawRectangle(borderPen, x, y, barWidth, barHeight);
                }
                
                string tag = (boss.Movement is HorizontalRowMovement hrm && hrm.Side == RowSide.Top) ? "ALPHA BOSS DETECTED" : "OMEGA BOSS DETECTED";
                g.DrawString(tag, new Font("Impact", 10, FontStyle.Regular), Brushes.White, x, y - 18);

                yOffset += 55; 
            }
        }

        private void DrawHUD(Graphics g)
        {
            var levelManager = Game.Instance.LevelManager;
            if (levelManager == null) return;

            // Senior HUD - Glassmorphism Panel
            using (var brush = new SolidBrush(Color.FromArgb(220, 10, 10, 15)))
            {
                g.FillRectangle(brush, 0, 0, form.ClientSize.Width, 50);
            }
            using (var pen = new Pen(Color.FromArgb(80, 255, 255, 255), 1))
            {
                g.DrawLine(pen, 0, 50, form.ClientSize.Width, 50);
            }

            int padding = 20;
            int currentX = padding;
            StringFormat sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
            
            // Shared font
            using (Font fHuge = new Font("Impact", 16, FontStyle.Regular)) 
            {
                // Mission
                g.DrawString($"MISSION {levelManager.CurrentLevel}", fHuge, Brushes.White, currentX, 25, sf);
                currentX += 130;  // Aggressive gap
                g.DrawString("|", fHuge, Brushes.Gray, currentX, 25, sf);
                currentX += 30;

                // Score
                g.DrawString($"SCORE: {Game.Instance.Player.Score}", fHuge, Brushes.Gold, currentX, 25, sf);
                currentX += 150; // Aggressive gap
                g.DrawString("|", fHuge, Brushes.Gray, currentX, 25, sf);
                currentX += 30;

                // Ammo
                g.DrawString("AMMO:", fHuge, Brushes.LightBlue, currentX, 25, sf);
                currentX += 70; 
                g.DrawString($"{Game.Instance.Player.Ammo}", fHuge, Game.Instance.Player.Ammo > 0 ? Brushes.White : Brushes.Red, currentX, 25, sf);
                currentX += 80; // Aggressive gap before HP
                
                // Ammo Warning
                if (Game.Instance.Player.Ammo <= 3)
                {
                    g.DrawString("LOW!", new Font("Arial", 10, FontStyle.Bold), Brushes.Red, currentX - 60, 42);
                }

                // Health Bar
                g.DrawString("HP", fHuge, Brushes.White, currentX, 25, sf);
                currentX += 40;
                
                int hpBarWidth = 200;
                int hpBarHeight = 20;
                float hpPercent = Math.Max(0, Math.Min(1, (float)Game.Instance.Player.Health / 100f));
    
                using (var b = new SolidBrush(Color.FromArgb(150, 0, 0, 0))) g.FillRectangle(b, currentX, 15, hpBarWidth, hpBarHeight);
                Color hpColor = hpPercent > 0.6f ? Color.LimeGreen : (hpPercent > 0.3f ? Color.Orange : Color.Red);
                using (var b = new SolidBrush(hpColor)) g.FillRectangle(b, currentX, 15, (int)(hpBarWidth * hpPercent), hpBarHeight);
                using (var p = new Pen(Color.White, 1)) g.DrawRectangle(p, currentX, 15, hpBarWidth, hpBarHeight);
                
                using (Font fSmall = new Font("Arial", 10, FontStyle.Bold))
                {
                    StringFormat centerSF = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString($"{Game.Instance.Player.Health}/100", fSmall, Brushes.Black, new Rectangle(currentX + 1, 16, hpBarWidth, hpBarHeight), centerSF);
                    g.DrawString($"{Game.Instance.Player.Health}/100", fSmall, Brushes.White, new Rectangle(currentX, 15, hpBarWidth, hpBarHeight), centerSF);
                }
                currentX += hpBarWidth + 40;

                // Kills
                g.DrawString($"KILLS: {levelManager.KillsThisLevel}/{levelManager.GoalKills}", fHuge, Brushes.Silver, currentX, 25, sf);
            }
        }

        private void DrawScaryOverlay(Graphics g)
        {
            using (var mistBrush = new SolidBrush(Color.FromArgb(30, 0, 50, 0)))
            {
                g.FillRectangle(mistBrush, form.ClientRectangle);
            }
        }
    }
}
