using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Public tML callback, passive outside an explicitly armed native frame probe.
public sealed class NativeFrameDrawObserver : GlobalBuff
{
    public override void PostDraw(SpriteBatch spriteBatch, int type, int buffIndex, BuffDrawParams drawParams)
    {
        NativeFrameProbe.ObservePost(type, buffIndex, drawParams);
    }
}
