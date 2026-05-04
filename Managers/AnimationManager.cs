using System.Collections.Generic;
using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    // OBSERVER PATTERN IMPLEMENTATION
    
    public static AnimationManager Instance { get; private set; }
    
    [SerializeField] private float wobbleFrequency = 0.2f;
    
    private readonly List<IWobbleListener> _wobbleListeners = new();
    private float _tickTimer;

    public void Awake()
    {
        Instance = this;
    }

    public void Update()
    {
        _tickTimer += Time.deltaTime;

        if (_tickTimer >= wobbleFrequency)
        {
            _tickTimer -= wobbleFrequency;
            
            foreach (var wobbleListener in _wobbleListeners)
            {
                wobbleListener.OnWobble();
            }
        }
    }

    public void SubscribeToWobble(IWobbleListener listener)
    {
        _wobbleListeners.Add(listener);
    }

    public void UnsubscribeFromWobble(IWobbleListener listener)
    {
        _wobbleListeners.Remove(listener);
    }
}

public interface IWobbleListener
{
    public void OnWobble();
}