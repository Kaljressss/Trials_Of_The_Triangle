using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
[CreateAssetMenu(fileName = "HorizontalPrompt", menuName = "Scriptable Objects/Prompt/HorizontalPrompt")]
public class HorizontalPrompt : SearchPrompt
{
    public override bool InReq(Vector2 loc, Vector2 playerLoc) {
        return (loc.x < playerLoc.x);
    }
}