using UnityEngine;

namespace AcceptRules.Features
{
    //Positioning and stuff
    public class PositionConfig
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }

        public PositionConfig() { }

        public PositionConfig(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public Vector3 ToVector3() => new Vector3(X, Y, Z);
    }
}
