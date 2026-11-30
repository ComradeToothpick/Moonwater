using Moonwater.blockentity;
using Moonwater.blocks;
using Vintagestory.API.Common;

namespace Moonwater;

public class MoonwaterBlocksModSystem : ModSystem
{
    public override void Start(ICoreAPI api)
    {
        api.RegisterBlockClass("BlockQuartzBowl", typeof(BlockQuartzBowl));
        api.RegisterBlockEntityClass("BEQuartzBowl", typeof(BEQuartzBowl));
        api.RegisterBlockEntityClass("BEMoonwell", typeof(BEMoonwell));
        api.RegisterBlockClass("BlockMoonwell", typeof(BlockMoonwell));
    }
}