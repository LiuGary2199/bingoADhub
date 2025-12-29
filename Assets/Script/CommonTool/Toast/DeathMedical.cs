using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathMedical : ExpoImbalance<DeathMedical>
{
    public void AvidDeath(string info)
    {
        UIMedical.CatPlethora().AvidUITroop(nameof(Death), info);
    }
}
