using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "TarotEffectStorage", menuName = "Scriptable Objects/Prompt/TarotEffectStorage")]
public class TarotEffectStorage : ScriptableObject
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public List<TarotCardItem> promptList = new List<TarotCardItem>();

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
