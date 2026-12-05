using UnityEngine;
using System.Collections.Generic;


public abstract class SearchPrompt : ScriptableObject
{
   // [SerializeField] IslandMap map;






    public abstract bool InReq(Vector2 loc, Vector2 playerLoc);


}
