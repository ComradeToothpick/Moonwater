using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace Moonwater.blockentity;

public class BEMoonwell : BEQuartzBowl
{
    public override int CapacityLitres { get; set; } = 10;
    public override string InventoryClassName => "moonwell";
    protected override void toggleInventoryDialogClient(IPlayer byPlayer)//TODO:Redo GUI for Quartz Bowl
    {
        if (this.invDialog == null)
        {
            ICoreClientAPI capi = this.Api as ICoreClientAPI;
            this.invDialog = new GuiDialogQuartzBowl(Lang.Get("Moonwell"), this.Inventory, this.Pos, this.Api as ICoreClientAPI);
            this.invDialog.OnClosed += (Action) (() =>
            {
                this.invDialog = (GuiDialogQuartzBowl) null;
                capi.Network.SendBlockEntityPacket(this.Pos, 1001);
                capi.Network.SendPacketClient(this.Inventory.Close(byPlayer));
            });
            GuiDialogQuartzBowl invDialog1 = this.invDialog;
            SoundAttributes? nullable = (SoundAttributes?) this.Block.Attributes?["openSound"]?.AsObject<SoundAttributes?>(new SoundAttributes?(), this.Block.Code.Domain, true);
            SoundAttributes soundAttributes1 = nullable ?? BEQuartzBowl.barrelOpen;
            invDialog1.OpenSound = soundAttributes1;
            GuiDialogQuartzBowl invDialog2 = this.invDialog;
            nullable = (SoundAttributes?) this.Block.Attributes?["closeSound"]?.AsObject<SoundAttributes?>(new SoundAttributes?(), this.Block.Code.Domain, true);
            SoundAttributes soundAttributes2 = nullable ?? BEQuartzBowl.barrelClose;
            invDialog2.CloseSound = soundAttributes2;
            this.invDialog.TryOpen();
            capi.Network.SendPacketClient(this.Inventory.Open(byPlayer));
            capi.Network.SendBlockEntityPacket(this.Pos, 1000);
        }
        else
            this.invDialog.TryClose();
    }
}