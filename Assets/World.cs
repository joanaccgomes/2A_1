using UnityEngine;
using System.Collections.Generic;
using System.Collections;


public sealed class World
{
    private static readonly World intance = new World();
    private static GameObject[] hidingSpots;

    static World(){
        hidingSpots = GameObject.FindGameObjectsWithTag("hide");
    }

    private World(){ }

    public static World Instance
    {
        get {return intance; }
    }

    public GameObject[] GetHidingSpots(){
        return hidingSpots;
    }
}
