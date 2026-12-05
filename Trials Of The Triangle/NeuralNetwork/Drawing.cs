using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class Drawing : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    Texture2D canvas;
    Vector2 mousePos;
    Vector2 prevMousePos;

    public RawImage display;

    int dimensionSize = 28;

    float brushSize = 8.388f;
    float indexSize = 13.95f;

    public int selectedIndex = 0;

    byte[] canvasData;

    [SerializeField] bool startActive;
   
    public NeuralNetworkLoader networkLoader;

    void ClearCanvas()
    {
        for (int i = 0; i < canvasData.Length; i++) canvasData[i] = 255; // white


        canvas.LoadRawTextureData(canvasData);
        canvas.Apply();
    }

    void DrawStroke(Vector2 startPos, Vector2 endPos)
    {
        //startPos.y -= this.transform.position.y;
        //startPos.x -= this.transform.position.x;

        //endPos.y -= this.transform.position.y;
        //endPos.x -= this.transform.position.x;

        RectTransform rt = display.rectTransform;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, startPos, null, out startPos);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, endPos, null, out endPos);

        // Shift origin from center to bottom-left corner
        startPos += rt.rect.size * 0.5f;
        endPos += rt.rect.size * 0.5f;

        //   Debug.Log("Drawing stroke from " + startPos + " to " + endPos);
        Vector2 diff = endPos - startPos;
        float dx = diff.x;
        float dy = diff.y;

        int diffIndex = (int) math.ceil(brushSize / indexSize);

        if (math.abs(dx) > math.abs(dy))
        {
            float grad = dy / dx;
            for (int x = 0; x < math.ceil(math.abs(dx) / indexSize); x++)
            {
              //  int xIndex = (int) math.floor(x / indexSize);

                float y = (grad * x);

                Vector2 pos = new Vector2(startPos.x + x, startPos.y + y);
                Vector2 posIndex = new Vector2((int) math.floor((x + startPos.x) / indexSize), (int) math.floor((y + startPos.y) / indexSize));

                for (int i = -diffIndex - 1; i <= diffIndex; i++)
                {
                    for (int f = -diffIndex - 1; f <= diffIndex; f++)
                    {
                        if (posIndex.x + i < 0 || posIndex.x + i >= dimensionSize || posIndex.y + f < 0 || posIndex.y + f >= dimensionSize)
                            continue;

                        Vector2 index = new Vector2(posIndex.x + i, posIndex.y + f);
                        Vector2 indexPos = new Vector2(index.x * indexSize + indexSize * 0.5f, index.y * indexSize + indexSize * 0.5f);
                    
                        
                        float dist = math.clamp((math.distance(pos, indexPos) - brushSize) / indexSize, 0, 1);

                        if (dist * 255f < canvasData[(int) index.y * dimensionSize +  (int) index.x])
                        {
                            canvasData[(int) index.y * dimensionSize +  (int) index.x] = (byte)(dist * 255f);
                        }
                    }
                }
            }
            canvas.LoadRawTextureData(canvasData);
            canvas.Apply();
        }
        else if (math.abs(dy) - 1e-8f > 0)
        {
            float grad = dx / dy;
            for (int y = 0; y < math.ceil(math.abs(dy) / indexSize); y++)
            {
               // int yIndex = (int)math.floor(y / indexSize);

                float x = (grad * y);

                Vector2 pos = new Vector2(startPos.x + x, startPos.y + y);
                Vector2 posIndex = new Vector2((int)math.floor((x + startPos.x) / indexSize), (int)math.floor((y + startPos.y) / indexSize));

                for (int i = -diffIndex - 1; i <= diffIndex; i++)
                {
                    for (int f = -diffIndex - 1; f <= diffIndex; f++)
                    {
                        if (posIndex.x + i < 0 || posIndex.x + i >= dimensionSize || posIndex.y + f < 0 || posIndex.y + f >= dimensionSize)
                            continue;

                        Vector2 index = new Vector2(posIndex.x + i, posIndex.y + f);
                        Vector2 indexPos = new Vector2(index.x * indexSize + indexSize * 0.5f, index.y * indexSize + indexSize * 0.5f);


                        float dist = math.clamp((math.distance(pos, indexPos) - brushSize) / indexSize, 0, 1);

                        if (dist * 255f < canvasData[(int)index.y * dimensionSize + (int)index.x])
                        {
                            canvasData[(int)index.y * dimensionSize + (int)index.x] = (byte)(dist * 255f);
                        }
                    }
                }
            }
            canvas.LoadRawTextureData(canvasData);
            canvas.Apply();
        }
    }


    int GetNetworkOutput()
    {
        CenterImage();
        List<float> input = new List<float>();
        for (int i = 0; i < dimensionSize; i++)
        {
            for (int f = 0; f < dimensionSize; f++)
            {
                input.Add(1 - (canvasData[(dimensionSize - i - 1) * dimensionSize + f] / 255f));
                //canvasData[(i) * dimensionSize + f] = (byte)(canvasData[(dimensionSize - i - 1) * dimensionSize + f]);
            }
        }


        if (networkLoader == null)
            Debug.Log("null");
        NeuralNetwork network = networkLoader.network;
        List<float> output = network.CalculateOutput(input);

        Debug.Log("Output count: " + output.Count);

        int selectedIndex = 0;
        float val = 0;
        for (int i = 0; i < output.Count; i++)
        {
            if (output[i] > val)
            {
                selectedIndex = i;
                val = output[i];
            }
        }

        if (selectedIndex == 0)
        {
            Debug.Log("apple \n");
        }
        if (selectedIndex == 1)
        {
            Debug.Log("lightning \n");
        }
        if (selectedIndex == 2)
        {
            Debug.Log("tale \n");
        }
        //if (selectedIndex == 3)
        //{
        //    Debug.Log("door \n");
        //}
        return selectedIndex;
    }

    void CenterImage()
    {
        int minX = dimensionSize, maxX = 0, minY = dimensionSize, maxY = 0;

        for (int y = 0; y < dimensionSize; y++)
        {
            for (int x = 0; x < dimensionSize; x++)
            {
                if (canvasData[y * dimensionSize + x] < 255)
                {
                    minX = math.min(minX, x);
                    maxX = math.max(maxX, x);
                    minY = math.min(minY, y);
                    maxY = math.max(maxY, y);
                }
            }
        }

        if (maxX - minX < 1 || maxY - minY < 1)
            return;

        int centerX = (int) math.floor((minX + (dimensionSize - 1 - maxX)) / 2f);
        int centerY = (int) math.floor((minY + (dimensionSize - 1 - maxY)) / 2f);

        List<byte> newCanvasData = new List<byte>(dimensionSize * dimensionSize);
        
        for (int i = 0; i < dimensionSize * dimensionSize; i++) newCanvasData.Add((byte) 255); // white 

        for (int y = 0; y <= math.abs(maxY- minY); ++y)
        {
            for (int x = 0; x <= math.abs(maxX - minX); ++x)
            {
                if (y + centerY < 0 || y + centerY >= dimensionSize || x + centerX < 0 || x + centerX >= dimensionSize)
                    continue;
                newCanvasData[(y + centerY) * dimensionSize + x + centerX] = canvasData[(y + minY) * dimensionSize + x + minX];
            }
           // newCanvasData.Add(row);
        }
        canvasData = newCanvasData.ToArray();
            //canvas.LoadRawTextureData(canvasData);
            //canvas.Apply();
    }

    void Start()
    {
  //      networkLoader = GetComponent<NeuralNetworkLoader>();

        canvas = new Texture2D(dimensionSize, dimensionSize, TextureFormat.R8, false);
        canvas.filterMode = FilterMode.Point;

        canvasData = new byte[dimensionSize * dimensionSize];

        for (int i = 0; i < canvasData.Length; i++) canvasData[i] = 255; // white
        canvas.LoadRawTextureData(canvasData);
        canvas.Apply();

        display.texture = canvas;
        display.rectTransform.sizeDelta = new Vector2(dimensionSize * indexSize, dimensionSize * indexSize);

        this.gameObject.SetActive(startActive);
    }

    // Update is called once per frame
    void Update()
    {
        // canvasData = canvas.GetRawTextureData();
        mousePos = Mouse.current.position.ReadValue();
        if (Mouse.current.leftButton.isPressed)
            DrawStroke(prevMousePos, mousePos);

        if (InputSystem.actions["InputCanvas"].WasPressedThisFrame())
        {

            selectedIndex = GetNetworkOutput();
            ClearCanvas();
        }

        prevMousePos = mousePos;
    }
}
