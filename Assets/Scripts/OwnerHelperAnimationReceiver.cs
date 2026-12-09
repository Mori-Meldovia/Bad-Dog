using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class OwnerHelperAnimationReceiver : MonoBehaviour
{
    [SerializeField]
    private OwnerController ownerController;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnSwipeAnimationFinished()
    {
        ownerController.OnSwipeAnimationFinished();
    }
}
