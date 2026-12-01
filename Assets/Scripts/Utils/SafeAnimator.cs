using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Envoltura del Animator que solo manda parámetros que SÍ existen.
/// Así los scripts de movimiento funcionan aunque el Animator no tenga "Speed", "Grounded", etc.
/// </summary>
public class SafeAnimator
{
    readonly Animator animator;
    readonly HashSet<int> parameters = new HashSet<int>();

    public Animator Animator => animator;
    public bool IsValid => animator != null;

    public SafeAnimator(Animator animator)
    {
        this.animator = animator;
        if (animator == null || animator.runtimeAnimatorController == null) return;
        foreach (AnimatorControllerParameter p in animator.parameters)
            parameters.Add(p.nameHash);
    }

    public bool Has(string name) =>
        animator != null && !string.IsNullOrEmpty(name) && parameters.Contains(Animator.StringToHash(name));

    public void SetFloat(string name, float value) { if (Has(name)) animator.SetFloat(name, value); }
    public void SetBool(string name, bool value) { if (Has(name)) animator.SetBool(name, value); }
    public void SetInt(string name, int value) { if (Has(name)) animator.SetInteger(name, value); }
    public void SetTrigger(string name) { if (Has(name)) animator.SetTrigger(name); }

    public void Play(string stateName)
    {
        if (animator != null && !string.IsNullOrEmpty(stateName)) animator.Play(stateName);
    }

    public void CrossFade(string stateName, float duration = 0.1f)
    {
        if (animator != null && !string.IsNullOrEmpty(stateName)) animator.CrossFade(stateName, duration);
    }
}
