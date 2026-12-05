using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
[CreateAssetMenu(fileName = "InRangePrompt", menuName = "Scriptable Objects/Prompt/InRangePrompt")]
public class InRangePrompt : SearchPrompt
{
    [SerializeField] float range;
    public override bool InReq(Vector2 loc, Vector2 playerLoc)
    {

        Vector2 playerPos = (playerLoc - new Vector2(0.5f, 0.5f));
        return !((loc - playerPos).magnitude <= range);
    }
}