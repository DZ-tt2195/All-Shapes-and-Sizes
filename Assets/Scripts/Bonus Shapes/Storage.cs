using UnityEngine.UI;
using UnityEngine;

public class Storage : Shape
{
    Shape storedShape;
    [SerializeField] Image image;
    public override Vector2 UISize(bool larger)
    {
        return larger ? new(110, 60) : new(70, 40);
    }
    protected override void Setup()
    {
        image.gameObject.SetActive(false);
        myShapeButtons.Add(ShapeManager.inst.NewShapeButton(AutoTranslate.Save_Shape(), Save));
        void Save()
        {
            storedShape = ShapeManager.inst.GetNextShape(true);
            ShapeManager.ApplySprite(image, storedShape, true);

            AudioManager.instance.Menu();
            ShapeManager.inst.ReturnShapeButton(myShapeButtons[0]);
            myShapeButtons.RemoveAt(0);
            myShapeButtons.Add(ShapeManager.inst.NewShapeButton(AutoTranslate.Release_Shape(), Release));
        }
        void Release()
        {
            ShapeManager.inst.GenerateShape(storedShape.GetType().Name, this.transform.position, CreationType.Special);
            ShapeManager.inst.ReturnShape(this, ReturnType.Done);            
        }
    }
}