using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages turn based gameplay and handles end game
/// </summary>
public class TurnManager : MonoBehaviour
{
    /// <summary>
    /// Teams. Manually assign Agents to teams
    /// </summary>
    [SerializeField]
    private List<Agent> m_team_1, m_team_2;

    private int m_team_1_index = 0, m_team_2_index = 0;
    
    /// <summary>
    /// Turn timer.
    /// </summary>
    [SerializeField, Min(10)]
    private int m_turnTime = 30;

    private float m_currentTime;
    private Agent m_activeAgent;
    private bool m_team_1_turn;
    
    /// <summary>
    /// Timer UI
    /// </summary>
    [SerializeField]
    private TurnUI m_turnUI;
    
    /// <summary>
    /// For handling camera - follows bullet before focusing on the next player
    /// </summary>
    [SerializeField]
    private CameraController m_cameraController;


    private bool m_turnEndStageActive = false;
    
    //Wait before moving the camera to the next agent
    [SerializeField, Min(0)]
    private float m_cameraDelayAfterExplosion = 2f;
    
    [SerializeField]
    private GameOverUI m_gameOverUI;
    
    private bool m_paused = false;

    /// <summary>
    /// List of agents that were hit at the end of the round.
    /// We wait until the are stationary / die before starting a new round
    /// </summary>
    private List<Agent> m_hitAgents = new();
    
    private void Start()
    {
        PrepareTeams();
        m_turnUI.SetTime(m_turnTime);
    }

    /// <summary>
    /// Assign events to each Agent to correctly handle turn changing, camera movement and game over
    /// </summary>
    private void PrepareTeams()
    {
        foreach (Agent p in m_team_1)
        {
            p.Start();
            p.enabled = false;
            p.OnDie += HandlePlayerDies;
            p.OnHit += HandleAgentHit;
            p.OnShootAction += StopTimer;
        }

        foreach (Agent p in m_team_2)
        {
            p.Start();
            p.enabled = false;
            p.OnDie += HandlePlayerDies;
            p.OnHit += HandleAgentHit;
            p.OnShootAction += StopTimer;
        }
        if (m_team_1.Count > 0 && m_team_2.Count > 0)
        {
            SelectNextPlayer();
        }
        else
        {
            Debug.LogError("No team 1 or team 2");
        }
    }

    private void StopTimer()
    {
        m_turnEndStageActive = true;
    }

    private void HandleAgentHit(Agent agent)
    {
        if (agent.gameObject.activeSelf == false)
            return;
        m_hitAgents.Add(agent);
    }

    private void HandleAgentStopped(Agent agent)
    {
        agent.OnStoppedMoving -= HandleAgentStopped;
        m_hitAgents.Remove(agent);
        if (CheckEndCondition())
            return;
        if (m_hitAgents.Count == 0)
        {
            m_currentTime = 0;
            m_turnEndStageActive = false;
            ZoominAndWaitBeforeSelectingPlayer();
        }
    }

    private void HandlePlayerDies(Agent obj)
    {
        KillAgent(obj);
        HandleAgentStopped(obj);
    }

    /// <summary>
    /// Removes the Agent from its Teams list
    /// </summary>
    /// <param name="agentRef">Agent to remove</param>
    public void KillAgent(Agent agentRef)
    {
        agentRef.Die();
        
        if (m_team_1.Contains(agentRef))
            m_team_1.Remove(agentRef);
        if (m_team_2.Contains(agentRef))
            m_team_2.Remove(agentRef);
        if(m_hitAgents.Contains(agentRef))
            m_hitAgents.Remove(agentRef);

        CheckEndCondition();
    }

    /// <summary>
    /// Starts the new turn by activating a new Agent
    /// </summary>
    private void SelectNextPlayer()
    {
        if (m_paused || m_team_1.Count <= 0 || m_team_2.Count <= 0)
            return;
        m_team_1_turn = !m_team_1_turn;
        if (m_activeAgent != null && m_activeAgent.gameObject.activeSelf)
        {
            m_activeAgent.enabled = false;
        }

        if (m_team_1_turn)
        {
            if (m_team_1_index >= m_team_1.Count)
                m_team_1_index = 0;
            m_activeAgent = m_team_1[m_team_1_index];
            m_team_1_index++;
        }
        else
        {
            if (m_team_2_index >= m_team_2.Count)
                m_team_2_index = 0;
            m_activeAgent = m_team_2[m_team_2_index];
            m_team_2_index++;
        }
        m_activeAgent.enabled = true;
        m_cameraController.SetCameraFollowTarget(m_activeAgent.transform);
    }

    /// <summary>
    /// Checks if any team has 0 Agents
    /// </summary>
    /// <returns>Is the game over</returns>
    private bool CheckEndCondition()
    {
        if (m_hitAgents.Count > 0)
            return false;
        if (m_team_1.Count <= 0 && m_team_2.Count <= 0)
        {
            m_paused = true;
            Debug.Log("Draw!");
            m_gameOverUI.ShowGameOver("Draw");
            return true;
        }
        if (m_team_1.Count <= 0)
        {
            m_paused = true;
            Debug.Log("Team 2 won!");
            m_gameOverUI.ShowGameOver("Team 2 \n won!");
            if(m_activeAgent != null)
                m_activeAgent.enabled = false;
            return true;
        }

        if(m_team_2.Count <= 0)
        {
            m_paused = true;
            Debug.Log("Team 1 won!");
            m_gameOverUI.ShowGameOver("Team 1 \n won!");
            if(m_activeAgent != null)
                m_activeAgent.enabled = false;
            return true;
        }

        return false;
    }

    private void Update()
    {

        if (m_turnEndStageActive)
        {
            return;
        }

        if (m_paused)
        {
            return;
        }
        

        // if (CheckEndCondition())
        //     return;
        m_currentTime += Time.deltaTime;
        m_turnUI.SetTime(m_turnTime - Mathf.FloorToInt(m_currentTime));
        
        if (m_currentTime >= m_turnTime)
        {
            m_currentTime = 0;
            SelectNextPlayer();
            
        }
    }

    public void TurnFinished(Projectile projectile)
    {
        m_activeAgent.enabled = false;
        m_cameraController.SetCameraFollowTarget(projectile.transform);
        m_turnEndStageActive = true;
        projectile.OnProjectileDestroyed += DelayedFinishTurn;
    }
    
    //When we shoot a projectile we delay ending the turn
    //until the projectile gets destroyed
    private void DelayedFinishTurn(Projectile projectile)
    {
        StartCoroutine(FinishTurnProjectileCoroutine(projectile));
    }
    
    private IEnumerator FinishTurnProjectileCoroutine(Projectile projectile)
    {
        projectile.OnProjectileDestroyed -= DelayedFinishTurn;
        yield return StartCoroutine(FinishTurnCoroutine());
    }

    /// <summary>
    /// Wait for some explosion delay before starting the next turn
    /// </summary>
    /// <returns></returns>
    private IEnumerator FinishTurnCoroutine()
    {
        m_cameraController.ZoomOut(m_cameraDelayAfterExplosion*0.25f);
        yield return new WaitForSeconds(m_cameraDelayAfterExplosion*0.75f);
        
        if (m_hitAgents.Count > 0)
        {
            foreach (Agent agent in m_hitAgents)
            {
                agent.OnStoppedMoving += HandleAgentStopped;
            }
            yield break;
        }
        m_turnEndStageActive = false;
        m_currentTime = 0;
        ZoominAndWaitBeforeSelectingPlayer();
    }

    private void ZoominAndWaitBeforeSelectingPlayer()
    {
        SelectNextPlayer();
        float delay = m_cameraDelayAfterExplosion * 0.25f;
        m_cameraController.ZoomBackIn(delay);
    }
}
