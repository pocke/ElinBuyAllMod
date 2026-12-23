using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace BuyAll;

[HarmonyPatch]
public class Patch
{
    [HarmonyPostfix, HarmonyPatch(typeof(UIInventory), "RefreshMenu")]
    public static void UIInventory_RefreshList_Postfix(UIInventory __instance)
    {
        var uiInv = __instance;
        var mode = uiInv.currentTab.mode;
		WindowMenu menuBottom = uiInv.window.menuBottom;

        // The machine god statue (InvOwnerChoose) also uses Mode.Buy, but it lets the player choose only one item.
        if (mode == UIInventory.Mode.Buy && uiInv.owner is not InvOwnerChoose)
        {
            // UIInventory.Update() clicks buttonTakeAll when the "get all" key is pressed.
            uiInv.buttonTakeAll = menuBottom.AddButton($"Buy All ({EInput.keys.getAll.key.ToString().ToLower()})", delegate
            {
                foreach (var pair in uiInv.list.buttons)
                {
                    var button = pair.component as ButtonGrid;
                    var card = pair.obj as Card;
                    if (button == null || card == null)
                    {
                        continue;
                    }

                    var trans = new InvOwner.Transaction(button, card.Num);
                    var bought = trans.Process();
                    if (!bought)
                    {
                        break;
                    }
                }
            });
        }
    }
}
