using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine.Rendering.Universal
{
    public class Rotate : MonoBehaviour
    {
        void Update()
        {
            transform.Rotate(new Vector3(0f, 10f, 0f) * Time.deltaTime);
        }
    }
}