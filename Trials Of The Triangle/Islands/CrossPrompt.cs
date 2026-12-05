using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
[CreateAssetMenu(fileName = "CrossPrompt", menuName = "Scriptable Objects/Prompt/CrossPrompt")]
public class CrossPrompt : SearchPrompt
{
    public override bool InReq(Vector2 loc, Vector2 playerLoc)
    {
       // Debug.Log(loc);
        //Debug.Log(playerLoc);
        return !(Mathf.Approximately(loc.x, playerLoc.x - 0.5f) || Mathf.Approximately(loc.y, playerLoc.y - 0.5f));
    }
}