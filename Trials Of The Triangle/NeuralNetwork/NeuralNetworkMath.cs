using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
class NeuralNetworkMath
{
    static public float ReLu(float val)
    {
        return Math.Clamp(val, 0.01f, float.MaxValue);
    }
}
