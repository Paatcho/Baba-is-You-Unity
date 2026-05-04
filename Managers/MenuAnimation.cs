using System;
using UnityEngine;

public class MenuAnimation : MonoBehaviour
{
    [SerializeField] private EntityAnimator entityAnimator;
    [SerializeField] private EntityData entityData;

    private void Start()
    {
        AnimationManager.Instance.SubscribeToWobble(entityAnimator);
    }
}
