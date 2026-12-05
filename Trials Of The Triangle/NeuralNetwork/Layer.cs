using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[JsonObject]
public class Layer {
    public List<Node> nodes;


    public List<float> GetOutputs(List<float> inputs)
    {
        List<float> outputs = new List<float>();

        if (inputs.Count != nodes[0].weights.Count)
            return outputs;
        
        for (int i = 0; i < nodes.Count; ++i)
        {
            outputs.Add(nodes[i].CalculateOutput(inputs));
        }

        return outputs;
    }

   
}

public class LayerValue
{
    public Node node;
}