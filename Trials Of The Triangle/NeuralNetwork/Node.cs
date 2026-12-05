using UnityEngine;
using UnityEngine.Rendering;

using System.Collections.Generic;
using System;
using Newtonsoft.Json;

[Serializable]
[JsonObject]
public class Node
{
    public List<float> weights;
    public float bias;

    public float CalculateOutput(List<float> values)
    {

        float totalVals = bias;
        if (weights != null)
        {
            if (values.Count != weights.Count)
                return 0f;


            for (int i = 0; i < values.Count; ++i)
            {
                totalVals += values[i] * weights[i];
            }
        }
        else
        {

        }

        totalVals = NeuralNetworkMath.ReLu(totalVals);

        return totalVals;
    }
}

[Serializable]
public class WeightValue
{
    public float weight;
}