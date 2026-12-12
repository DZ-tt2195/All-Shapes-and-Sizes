using UnityEngine;

public class New02 : Shape
{
    protected override void Setup()
    {
        CreateButton(AutoTranslate.Volume(), DoNothing);
        void DoNothing()
        {
            Debug.Log("Pressed this button");
        }
    }
    public override Vector2 UISize(bool larger)
    {
        return base.UISize(larger);
    }
}