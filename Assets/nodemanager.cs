using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MoreMountains.Tools
{

public class nodemanager : MonoBehaviour
{
    public GameObject Cookie;
    // Start is called before the first frame update
    void node1()
    {
        if (Cookie != null)
            {
                MMAutoRotate autoRotate = Cookie.GetComponent<MMAutoRotate>();
                if (autoRotate != null)
                {
                    autoRotate.Rotating = true;
                }
            }
    }
}
}
