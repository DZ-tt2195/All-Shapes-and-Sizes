using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TrainTrack : Shape
{
    [SerializeField] AudioClip warpSound;
    public override Vector2 UISize(bool larger)
    {
        return larger ? new(110, 60) : new(70, 40);
    }
    protected override void Setup()
    {
        myShapeButtons.Add(ShapeManager.inst.NewShapeButton(AutoTranslate.Use_TrainTrack(), TrainTrack));
        void TrainTrack()
        {
            (float leftSpawn, float rightSpawn) = ShapeManager.inst.XSpawnRange();
            float newXPosition = this.transform.position.x > 0 ? leftSpawn : rightSpawn;
            
            List<Shape> toWarp = new(shapesTouchingThis.Values.ToList());
            foreach (Shape shape in toWarp)
                shape.PopUp(new(newXPosition, shape.transform.position.y), shape.cursed, false);

            AudioManager.instance.PlaySound(warpSound, 0.3f);
            ShapeManager.inst.ReturnShape(this, ReturnType.Done);
        }
    }
}