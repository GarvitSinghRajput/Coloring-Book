using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class VillianFairyTaleRabitStoryScreen : IState
{
    private readonly VillianFairyTaleRabitLiverStoryUI _villianFairyTaleRabitLiverStoryUI;

    public VillianFairyTaleRabitStoryScreen(VillianFairyTaleRabitLiverStoryUI villianFairyTaleRabitLiverStoryUI)
    {
        _villianFairyTaleRabitLiverStoryUI = villianFairyTaleRabitLiverStoryUI;
    }

    public void Enter()
    {
        _villianFairyTaleRabitLiverStoryUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _villianFairyTaleRabitLiverStoryUI.ClearSetup();
    }
}
