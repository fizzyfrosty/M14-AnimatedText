using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "BallObject", menuName = "ScriptableObjects/BallObject")]
public class BallData : ScriptableObject
{
    public string ballName = "greg";
    public int smoothness = 1;
}
