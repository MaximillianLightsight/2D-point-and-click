using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gameStateManager : MonoBehaviour
{
    public enum GameState
    {
        Gameplay,
        Dialogue,
        Pause,
        Cutscene
    }

    public static GameState CurrentState = GameState.Gameplay;
}

