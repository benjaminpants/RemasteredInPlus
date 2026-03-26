using HarmonyLib;
using MTM101BaldAPI.Reflection;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace RemasteredInPlus
{
    public class ReimplementedClassicExit : ClassicExit
    {
        public override void OpenGate()
        {
            base.OpenGate();
            mapIcon.spriteRenderer.sprite = openIconSprite;
            GetOwnedLobbyCells().Do(x =>
            {
                x.Block(door.direction, false);
            });
        }
        public Cell[] GetOwnedLobbyCells()
        {
            Cell rootCell = door.ec.CellFromPosition(door.position);
            List<Direction> directions = door.direction.PerpendicularList();
            return new Cell[]
            {
                rootCell,
                door.ec.CellFromPosition(rootCell.position + directions[0].ToIntVector2()),
                door.ec.CellFromPosition(rootCell.position + directions[1].ToIntVector2())
            };
        }

        public override void CloseGate()
        {
            base.CloseGate();
            GetOwnedLobbyCells().Do(x =>
            {
                x.Block(door.direction, true);
            });
            /*if ((bool)this.ReflectionGetVariable("openedOnce") == true)
            {
                mapIcon.spriteRenderer.sprite = lockedIconSprite;
                mapIcon.spriteRenderer.color = Color.red;
            }*/
        }
    }
}
