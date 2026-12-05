using Newtonsoft.Json;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[JsonObject]
public class NeuralNetwork
{
    public List<Layer> layers;

    public List<float> CalculateOutput(List<float> inputs)
    {
        List<float> currVal = inputs;

        for (int i = 1; i < layers.Count; ++i)
        {
            currVal = layers[i].GetOutputs(currVal);
        }
        return currVal;
    }
}
