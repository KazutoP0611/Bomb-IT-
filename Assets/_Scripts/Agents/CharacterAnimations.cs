using System;
using UnityEngine;

/// <summary>
/// Class that manuall switches between animations without a transition
/// </summary>
public class CharacterAnimations : MonoBehaviour
{
    [SerializeField] 
    private Animator m_animator;
    
    [SerializeField]
    private SpriteRenderer m_spriteRenderer;
    
    /// <summary>
    /// Animation Clip names
    /// </summary>
    [SerializeField] private string m_idleAnimation, m_moveAnimation, m_jumpAnimation, m_fallAnimation;
    
    /// <summary>
    /// Cached name of the currently played animation
    /// </summary>
    private string m_currentAnimation;

    private void Awake()
    {
        m_currentAnimation = m_idleAnimation;
    }

    /// <summary>
    /// When character turns left it flips the sprite
    /// </summary>
    /// <param name="x"></param>
    public void SetDirection(int x)
    {
        Vector3 scaleVector = m_spriteRenderer.transform.localScale;
        
        if (x > 0)
        {
            scaleVector.x = Mathf.Abs(scaleVector.x);
        }else if (x < 0)
        {
            scaleVector.x = -Mathf.Abs(scaleVector.x);
        }
        //if x == 0 we don't flip the character
        m_spriteRenderer.transform.localScale = scaleVector;
    }

    public void PlayAnimation(AnimationType animationType)
    {
        string animationToPlay = m_idleAnimation;
        switch (animationType)
        {
            case AnimationType.Idle:
                animationToPlay = m_idleAnimation;
                break;
            case AnimationType.Move:
                animationToPlay = m_moveAnimation;
                break;
            case AnimationType.Jump:
                animationToPlay = m_jumpAnimation;
                break;
            case AnimationType.Fall:
                animationToPlay = m_fallAnimation;
                break;
        }

        if (m_currentAnimation.Equals(animationToPlay) == false)
        {
            m_currentAnimation = animationToPlay;
            m_animator.Play(m_currentAnimation);
        }
    }
}

public enum AnimationType
{
    Idle,
    Move,
    Jump,
    Fall
}
