using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace RemasteredInPlus
{
    public class HackyClassicTallRoomFunction : RoomFunction
    {

        static FieldInfo _door = AccessTools.Field(typeof(Elevator), "door");
        public Cell[] GetOwnedLobbyCells(Elevator elv)
        {
            Door door = (Door)_door.GetValue(elv);
            Cell rootCell = door.ec.CellFromPosition(door.position);
            List<Direction> directions = door.direction.PerpendicularList();
            return new Cell[]
            {
                rootCell,
                door.ec.CellFromPosition(rootCell.position + directions[0].ToIntVector2()),
                door.ec.CellFromPosition(rootCell.position + directions[1].ToIntVector2())
            };
        }

        // is this the best way of going about this? oh no absolutely not. but it does what i need it to and i literally do not give a shit
        public override void OnGenerationFinished()
        {
            base.OnGenerationFinished();
            Material topRoofMat = new Material(room.baseMat);
            Texture2D floorTex = room.florTex;
            Texture2D wallTex = room.wallTex;
            Texture2D ceilTex = room.ceilTex;
            room.florTex = room.ceilTex; //ceil tex is nothing rn (todo: stop being so hacky)
            room.GenerateTextureAtlas();
            Material inbetweenMaterial = room.baseMat;
            room.wallTex = RemasteredInPlusPlugin.assetMan.Get<Texture2D>("WallFade");
            room.ceilTex = RemasteredInPlusPlugin.assetMan.Get<Texture2D>("CafeteriaRoof");
            room.GenerateTextureAtlas();
            Material roofMaterial = room.baseMat;
            // clear out all the thingies
            room.florTex = ceilTex;
            room.wallTex = ceilTex;
            room.ceilTex = RemasteredInPlusPlugin.assetMan.Get<Texture2D>("Ceiling");
            room.GenerateTextureAtlas();
            Material exitMaterial = room.baseMat;
            // go to normal
            room.wallTex = wallTex;
            room.ceilTex = ceilTex;
            room.florTex = floorTex;
            room.GenerateTextureAtlas();
            foreach (Cell cell in room.cells)
            {
                int calculatedTypeBin = 0;
                List<Direction> availableDirections = Directions.All();
                foreach (Direction dir in availableDirections)
                {
                    if (room.cells.Find(x => x.position == (cell.position + dir.ToIntVector2())) == null)
                    {
                        calculatedTypeBin |= dir.ToBinary();
                    }
                    if (room.ec.ElevatorManager.Elevators.Where(x => GetOwnedLobbyCells(x).Select(z => z.position).Contains(cell.position + dir.ToIntVector2())).Count() > 0)
                    {
                        calculatedTypeBin |= dir.ToBinary();
                    }
                    if (room.ec.ElevatorManager.Elevators.SelectMany(x => GetOwnedLobbyCells(x)).Contains(cell))
                    {
                        cell.AddRenderer(CreateCellMesh(0, cell.FloorWorldPosition, exitMaterial));
                    }
                }
                cell.AddRenderer(CreateCellMesh(calculatedTypeBin, cell.FloorWorldPosition + (Vector3.up * 10f), inbetweenMaterial));
                cell.AddRenderer(CreateCellMesh(calculatedTypeBin, cell.FloorWorldPosition + (Vector3.up * 20f), inbetweenMaterial));
                cell.AddRenderer(CreateCellMesh(calculatedTypeBin, cell.FloorWorldPosition + (Vector3.up * 30f), inbetweenMaterial));
                cell.AddRenderer(CreateCellMesh(calculatedTypeBin, cell.FloorWorldPosition + (Vector3.up * 40f), inbetweenMaterial));
                cell.AddRenderer(CreateCellMesh(calculatedTypeBin, cell.FloorWorldPosition + (Vector3.up * 50f), roofMaterial));
            }
        }

        MeshRenderer CreateCellMesh(int typeBin, Vector3 position, Material mat)
        {
            GameObject cell = new GameObject();
            cell.name = "Cell" + typeBin;
            cell.AddComponent<MeshFilter>().mesh = room.ec.TileMesh(typeBin);
            MeshRenderer renderer = cell.AddComponent<MeshRenderer>();
            renderer.material = mat;
            cell.transform.SetParent(room.transform);
            cell.transform.position = position;
            return renderer;
        }
    }
}
