using System.Collections.Generic;
using System.Drawing;

namespace GameFrameWork.Systems
{
    public class AnimationManager
    {
        private Dictionary<string, List<Image>> animations = new Dictionary<string, List<Image>>();
        private string currentAnimationName = string.Empty;
        private int currentFrame;
        private float frameTimer;
        private float frameRate = 0.1f; 

        public void AddAnimation(string name, List<Image> frames)
        {
            if (!animations.ContainsKey(name))
                animations.Add(name, frames);
        }

        public void PlayAnimation(string state)
        {
            if (currentAnimationName != state && animations.ContainsKey(state))
            {
                currentAnimationName = state;
                currentFrame = 0;
                frameTimer = 0;
            }
        }

        public void Update(GameTime gameTime)
        {
            if (string.IsNullOrEmpty(currentAnimationName)) return;

            frameTimer += gameTime.DeltaTime;
            if (frameTimer >= frameRate)
            {
                frameTimer = 0;
                currentFrame++;
                if (currentFrame >= animations[currentAnimationName].Count)
                    currentFrame = 0;
            }
        }

        public Image? GetCurrentFrame()
        {
            if (!string.IsNullOrEmpty(currentAnimationName) && animations.ContainsKey(currentAnimationName))
            {
                var frames = animations[currentAnimationName];
                if (frames.Count > 0) return frames[currentFrame];
            }
            return null;
        }
    }
}
