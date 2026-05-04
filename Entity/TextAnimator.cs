using UnityEngine;

public class TextAnimator : EntityAnimator
{
    private new TextData Data => base.Data as TextData;
    private int _active = 0;

    protected override Color ParticleColor => _active > 0 ? Data.color : Data.inactiveColor;

    public void SetColorActive(bool value)
    {
        _active += value ? 1 : -1;
        UpdateColor();
    }
    
    protected override void UpdateColor()
    {
        sr.color = _active > 0 ? Data.color : Data.inactiveColor;
    }
}
