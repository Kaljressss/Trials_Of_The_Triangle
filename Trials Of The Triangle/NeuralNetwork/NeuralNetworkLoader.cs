using Newtonsoft.Json;
using System;
using Unity.VisualScripting;
using UnityEngine;

public class NeuralNetworkLoader : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] TextAsset json;

    public NeuralNetwork network;
    void Start()
    {
        //    string json = JsonConvert.SerializeObject(json.text);

        //network = JsonUtility.FromJson<NeuralNetwork>(json.text);
        //Debug.Log($"LayerAmt {network.layers.Count}");

        //Debug.Log("JSON length: " + json.text.Length);
        //Debug.Log("JSON start: " + json.text.Substring(0, 100));

       // network = JsonConvert.DeserializeObject<NeuralNetwork>(json.text);

        network = JsonConvert.DeserializeObject<NeuralNetwork>(json.text);
        Debug.Log($"Layers: {network.layers.Count}");

        // network = JsonUtility.FromJson<NeuralNetwork>(json.text);
        //Debug.Log($"Layers: {network.layers.Count}");
        //if (network.layers.Count > 0)
        //{
        //    Debug.Log($"Layer 0 nodes: {network.layers[0].nodes.Count}");
        //    if (network.layers[1].nodes.Count > 0)
        //        Debug.Log($"Node 0 weights: {network.layers[1].nodes[0].weights.Count}");
        //    Debug.Log($"Node 0 bias: {network.layers[3].nodes[0].bias}");
        //}
        //foreach (Layer layer in network.layers)
        //{


        //    foreach (Node node in layer.nodes)
        //    {
        //        Debug.Log($"Bias: {node.bias}");
        //        if (node.weights != null)
        //        foreach (float weight in node.weights)
        //        {
        //            Debug.Log($"Weight: {weight}");
        //        }
        //    }
        //}
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
