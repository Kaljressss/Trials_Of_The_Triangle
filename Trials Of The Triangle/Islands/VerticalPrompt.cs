using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
[CreateAssetMenu(fileName = "VerticalPrompt", menuName = "Scriptable Objects/Prompt/VerticalPrompt")]
public class VerticalPrompt : SearchPrompt
{
    public override bool InReq(Vector2 loc, Vector2 playerLoc)
    {
        return (loc.y < playerLoc.y);
    }
}