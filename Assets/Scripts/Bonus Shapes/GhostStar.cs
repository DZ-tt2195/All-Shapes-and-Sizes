using UnityEngine;

public class GhostStar : Star
{
    int disappearOn;
    [SerializeField] int starting;
    public override string MyText() => AutoTranslate.GhostStar(starting.ToString());
    protected override void Setup()
    {
        disappearOn = starting;
        this.textBox.text = $"{disappearOn}";
        EventManager.inst.Subscribe<CreatedShape>(OnNewShape);
    }
    void OnNewShape(CreatedShape info)
    {
        if (info.newShape != this && info.type == CreationType.Drop)
        {
            disappearOn--;
            this.textBox.text = $"{disappearOn}";
            if (disappearOn == 0)
            {
                ShapeManager.inst.ReturnShape(this, ReturnType.Penalty);    
            }
        }
    }
    public override Vector2 UISize(bool larger)
    {
        return larger ? new(100, 100) : new(60, 60);
    }
    protected override void OnReturn(ReturnType returnType)
    {
        EventManager.inst.Unsubscribe<CreatedShape>(OnNewShape);
    }
}