using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBox;
using System;
using UnityEngine.UI;
using TMPro;
using System.Diagnostics;
using System.Linq;
public enum ColumnDrop {Top, Bottom}
public enum CreationType {Drop, Combine, Special}
public enum ReturnType {Combine, Penalty, Done}
public enum GameState {SettingUp, GameOn, GameOver}
[Serializable]
public class SpawnColumn
{
    int columnNumber; public int ColumnNumber() => columnNumber;
    [SerializeField] Transform parent;
    List<SpawnButton> listOfButtons = new();
    public void Setup(int columnNumber)
    {
        this.columnNumber = columnNumber;
        foreach (Transform child in parent)
        {
            SpawnButton button = child.GetComponent<SpawnButton>();
            listOfButtons.Add(button);
            button.Setup(columnNumber);
        }
    }
    public void EnableButtons(FindNumber toFind, int number)
    {
        for (int i = 0; i<listOfButtons.Count; i++)
            listOfButtons[i].gameObject.SetActive(MyExtensions.Comparison(toFind, i, number));
    }
    public int MaxCount() => listOfButtons.Count-1;
    public void EnableAll() => EnableButtons(FindNumber.Minimum, -1);
    public void DisableAll() => EnableButtons(FindNumber.Exact, -1);
    public SpawnButton First() => listOfButtons[0];
    public SpawnButton Last() => listOfButtons[MaxCount()];
}
public class ShapeManager : MonoBehaviour
{
#region Variables
    public static ShapeManager inst;
    [SerializeField] Camera mainCam; public Camera GetCam() => mainCam;
    [SerializeField] Canvas canvas; public Canvas GetCanvas() => canvas;
    public GameState gameState {get; private set;}
    public static ColumnDrop dropState {get; private set;}

    [Foldout("Audio", true)]
        [SerializeField] AudioClip createSound;
        [SerializeField] AudioClip timerSound;
        [SerializeField] AudioClip winSound;
        [SerializeField] AudioClip loseSound;
        [SerializeField] AudioClip penalty;
    [Foldout("Text", true)]
        [SerializeField] TMP_Text dataText;
        [SerializeField] TMP_Text headerText;
        [SerializeField] TMP_Text tutorialText;
        [SerializeField] TMP_Text warningText;
        [SerializeField] TMP_Text next;
        [SerializeField] TMP_Text giveUp;
        [SerializeField] TMP_Text replay;
        [SerializeField] TMP_Text titleScreen;
        [SerializeField] Button resign;
    [Foldout("Guide", true)]
        [SerializeField] Image tutorialBackground;
        [SerializeField] Button guideButton;
        Vector3 guideOriginal;
        [SerializeField] TMP_Text guideText;
        [SerializeField] List<ShapeDisplay> displaysOnScreen;
    [Foldout("Shapes", true)]
        [SerializeField] List<SpawnColumn> listOfSpawnColumns = new();
        [SerializeField] List<Image> nextImages = new();
        List<Shape> nextShapesToDrop = new();
        [SerializeField] Image nextShapeVisual;
        float waitForDrop = 0f;
        HashSet<Shape> selectedBonusShapes;
        Dictionary<string, Queue<Shape>> shapeStorage = new();
        Dictionary<string, HashSet<Shape>> allShapesInLevel = new(); public Dictionary<string, HashSet<Shape>> GetExistingShapes() => allShapesInLevel;
    [Foldout("Score", true)]
        [ReadOnly] public bool mergedCrowns = false;
        [SerializeField] int combineCrownGameOver;
        int score;
        int dropped;
        [SerializeField] PointsVisual pv;
        Queue<PointsVisual> visualStorage = new();
        [SerializeField] Button shapeButton;
        Queue<Button> shapeButtonStorage = new();
        [SerializeField] Transform putShapeButtons;
    [Foldout("FPS", true)]
        int lastframe = 0;
        int lastupdate = 60;
        float[] framearray = new float[60];
        Stopwatch gameTimer;
    [Foldout("Level geometry", true)]
        [SerializeField] Transform deathLine;
        [SerializeField] Transform floor;
        [SerializeField] Transform ceiling;
        [SerializeField] Transform leftWall;
        [SerializeField] Transform rightWall;
        [SerializeField] Transform gravityArrow;
    #endregion
#region Setup
    private void Awake()
    {
        inst = this;
        UnityEngine.Debug.Log($"X: {XSpawnRange()}");
        UnityEngine.Debug.Log($"Y: {YSpawnRange()}");
        nextShapeVisual.gameObject.SetActive(false);

        gravityArrow.transform.localScale = new Vector2(0, 0);
        gravityArrow.transform.localEulerAngles = new Vector3(0, 0, 270);
        warningText.transform.localScale = new Vector2(0, 0);
        ChangeGravity(ColumnDrop.Top);

        next.text = AutoTranslate.Next();
        giveUp.text = AutoTranslate.Give_Up();
        replay.text = AutoTranslate.Replay();
        titleScreen.text = AutoTranslate.Title_Screen();

        resign.onClick.AddListener(() => GameOver(AutoTranslate.You_Gave_Up()));
        ceiling.gameObject.SetActive(false);
        deathLine.transform.localPosition = new Vector3(0, ceiling.transform.localPosition.y + 0.15f, 0);
        foreach (Image image in nextImages)
            image.transform.parent.gameObject.SetActive(false);
        for (int i = 0; i<listOfSpawnColumns.Count; i++)
            listOfSpawnColumns[i].Setup(i);

        switch (PrefManager.GetMode())
        {
            case GameMode.Combine_Crown:
                headerText.text = AutoTranslate.Combine_Crown();
                tutorialText.text = AutoTranslate.Combine_Crown_Tutorial(combineCrownGameOver.ToString());
                break;
            case GameMode.Endless:
                headerText.text = AutoTranslate.Endless();
                tutorialText.text = AutoTranslate.Endless_Tutorial();
                break;
        }

        guideOriginal = guideButton.transform.localPosition;
        guideButton.onClick.AddListener(ClickGuide);
        tutorialBackground.gameObject.SetActive(false);
        ClickGuide();

        void ClickGuide()
        {
            AudioManager.instance.Menu();
            if (tutorialBackground.gameObject.activeSelf)
            {
                tutorialBackground.gameObject.SetActive(false);
                guideText.text = AutoTranslate.Open_Guide();
                guideButton.transform.localPosition = guideOriginal;
            }
            else
            {
                tutorialBackground.gameObject.SetActive(true);
                guideText.text = AutoTranslate.Close_Guide();                
                guideButton.transform.localPosition = Vector3.zero;
            }
        }
    }
    /*
    private void OnEnable()
    {
        if (Application.isMobilePlatform)
            InputManager.instance.OnStartTouch += DropShape;
    }
    private void OnDisable()
    {
        if (Application.isMobilePlatform)
            InputManager.instance.OnStartTouch -= DropShape;
    }
    */
    private void Start()
    {
        selectedBonusShapes = GameFiles.inst.SavedBonusShapes();
        List<Shape> selectedShapes = selectedBonusShapes.ToList();
        for (int i = 0; i<selectedShapes.Count; i++)
            displaysOnScreen[i].AssignShape(selectedShapes[i]);

        List<Type> toDrop = Enumerable.Repeat(typeof(Circle), 75).ToList();
        StartCoroutine(DropRandomly(toDrop, new Vector2(0, YSpawnRange().highest), XSpawnRange().right, 0, false));
        
        StartCoroutine(BeginGame());
        IEnumerator BeginGame()
        {
            yield return new WaitForSeconds(7f);
            while (tutorialBackground.gameObject.activeSelf)
                yield return null;
            if (gameState == GameState.GameOver)
                yield break;
            
            gameState = GameState.GameOn;
            NewVisual(AutoTranslate.Begin(), 3, Vector3.zero, Color.white);
            AudioManager.instance.PlaySound(winSound, 0.2f);
            //InputManager.instance.enabled = true;
            foreach (SpawnColumn column in listOfSpawnColumns)
                column.EnableAll();
            dataText.transform.parent.gameObject.SetActive(true);
            
            FutureShapes();
            nextShapeVisual.gameObject.SetActive(true);
            gameTimer = new Stopwatch();
            gameTimer.Start();
        }
    }
#endregion
#region New Shapes
    private void Update()
    {
        waitForDrop -= Time.deltaTime;
        nextShapeVisual.transform.position = Input.mousePosition;
        if (dropped == 0) score = 0;

        string answer = gameTimer == null ? AutoTranslate.Time("0:00:00") : AutoTranslate.Time(MyExtensions.StopwatchTime(gameTimer));
        answer += $"\n{AutoTranslate.FPS(CalculateFrames())}\n";
        char infinitySymbol = '\u221E';
        switch (PrefManager.GetMode())
        {
            case GameMode.Endless:
                answer += AutoTranslate.Score_Text(score.ToString());
                answer += $"\n{AutoTranslate.Drop_Text(dropped.ToString(), infinitySymbol.ToString())}";
                break;
            case GameMode.Combine_Crown:
                answer += AutoTranslate.Score_Text(score.ToString());
                answer += $"\n{AutoTranslate.Drop_Text(dropped.ToString(), combineCrownGameOver.ToString())}";
                break;
        }
        dataText.text = answer;

        string CalculateFrames()
        {
            framearray[lastframe] = Time.deltaTime;
            lastframe = (lastframe + 1);
            if (lastframe == 60)
            {
                lastframe = 0;
                float total = 0;
                for (int i = 0; i < framearray.Length; i++)
                    total += framearray[i];
                lastupdate = (int)(framearray.Length / total);
                return lastupdate.ToString();
            }
            return (lastupdate > Application.targetFrameRate) ? Application.targetFrameRate.ToString() : lastupdate.ToString();
        }
    }
    public Shape DropNewShape(Vector2 screenPosition, int columnNumber)
    {
        if (waitForDrop <= 0f && gameState == GameState.GameOn && !tutorialBackground.gameObject.activeSelf)
        {
            dropped++;
            waitForDrop = 0.15f;

            if (PrefManager.GetMode() == GameMode.Combine_Crown && combineCrownGameOver-dropped <= 50)
            {
                StopCoroutine(FlashWarning(combineCrownGameOver - dropped));
                StartCoroutine(FlashWarning(combineCrownGameOver - dropped));
                if (combineCrownGameOver - dropped <= 0)
                    StartCoroutine(WaitForEnd(AutoTranslate.Game_Over()));
            }
            Vector2 spawn = screenPosition;
            switch (dropState)
            {
                case ColumnDrop.Top:
                    spawn = listOfSpawnColumns[columnNumber].First().transform.position;
                    break;
                case ColumnDrop.Bottom:
                    spawn = listOfSpawnColumns[columnNumber].Last().transform.position;
                    break;
            }

            Vector3 UIToWorld(Vector3 position)
            {
                Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(null,position);
                screenPos.z = Mathf.Abs(mainCam.transform.position.z);
                return mainCam.ScreenToWorldPoint(screenPos);
            }

            Shape nextShape = GetNextShape(true);
            GenerateShape(nextShape.GetType().Name, UIToWorld(spawn), CreationType.Drop);
            return nextShape;
        }
        else
        {
            return null;
        }
        IEnumerator WaitForEnd(string message)
        {
            nextShapeVisual.gameObject.SetActive(false);
            foreach (Image image in nextImages)
                image.transform.parent.gameObject.SetActive(false);
            foreach (SpawnColumn column in listOfSpawnColumns)
                column.DisableAll();
            //InputManager.instance.enabled = false;
            yield return new WaitForSeconds(2.5f);
            GameOver(message);
        }
    }
    public Shape GetNextShape(bool remove)
    {
        Shape nextShape = nextShapesToDrop[0];
        if (remove)
        {
            nextShapesToDrop.RemoveAt(0);
            FutureShapes();
        }
        return nextShape;
    }
    void FutureShapes()
    {
        if (nextShapesToDrop.Count < nextImages.Count)
        {
            UnityEngine.Debug.Log("shuffling bag of shapes");
            List<Shape> upcomingShapes = new();
            foreach (Shape shape in GameFiles.inst.AllMains())
            {
                for (int i = 0; i < shape.DropChance; i++)
                    upcomingShapes.Add(shape);
            }
            foreach (Shape shape in selectedBonusShapes)
            {
                for (int i = 0; i < shape.DropChance; i++)
                    upcomingShapes.Add(shape);
            }
            upcomingShapes = upcomingShapes.Shuffle();
            nextShapesToDrop.AddRange(upcomingShapes);
        }

        for (int i = 0 ; i<nextImages.Count; i++)
            ApplySprite(nextImages[i], nextShapesToDrop[i], i == 0);
        
        ApplySprite(nextShapeVisual, nextShapesToDrop[0], true);
        nextShapeVisual.SetAlpha(0.7f);
    }
    public Shape GenerateShape(string shape, Vector2 spawn, CreationType creationType, bool cursed = false)
    {
        if (gameState == GameState.GameOver) 
            return null;

        if (!shapeStorage.ContainsKey(shape))
            shapeStorage.Add(shape, new Queue<Shape>());
        if (!allShapesInLevel.ContainsKey(shape))
            allShapesInLevel.Add(shape, new HashSet<Shape>());

        Shape toCreate = shapeStorage[shape].Count > 0 ? shapeStorage[shape].Dequeue() : Instantiate(GameFiles.inst.GetShape(shape));
        allShapesInLevel[shape].Add(toCreate);

        if (cursed)
        {
            AudioManager.instance.Curse();      
        }
        else if (creationType == CreationType.Combine)
        {
            AudioManager.instance.PlaySound(createSound, 0.2f);
        }
        else
        {
            AudioManager.instance.Menu(0.2f);
        }

        toCreate.PopUp(spawn, cursed, true);
        EventManager.inst.RunTriggers(new CreatedShape(toCreate, creationType));
        return toCreate;
    }
    public void ReturnShape(Shape shape, ReturnType returnType)
    {
        if (shape.gameObject.activeInHierarchy)
        {
            shapeStorage[shape.GetType().Name].Enqueue(shape);
            allShapesInLevel[shape.GetType().Name].Remove(shape);
            if (returnType == ReturnType.Penalty)
                AudioManager.instance.PlaySound(penalty, 0.3f);
            shape.Deactivate(returnType);
        }
    }
    public IEnumerator DropRandomly(List<Type> shapesToSpawn, Vector2 spawn, float xVariance, float yVariance, bool cursed)
    {
        for (int i = 0; i < shapesToSpawn.Count; i++)
        {
            yield return new WaitForSeconds(0.05f);
            GenerateShape(shapesToSpawn[i].Name, CreateAt(), CreationType.Special, cursed);

            Vector2 CreateAt()
            {
                float xPosition = spawn.x + UnityEngine.Random.Range(-xVariance, xVariance);
                float yPosition = spawn.y + UnityEngine.Random.Range(-yVariance, yVariance);
                return new Vector2(xPosition, yPosition);
            }
        }
    }
#endregion
#region UI
    public void AddScore(int toAdd, Vector3 spawn, Color textColor)
    {
        if (dropped > 0)
        {
            this.score += toAdd;
            NewVisual($"+{toAdd}", (int)Mathf.Sqrt(toAdd), spawn, textColor);
        }
    }
    void NewVisual(string text, int size, Vector3 spawn, Color textColor)
    {
        if (gameState == GameState.GameOn)
        {
            PointsVisual newVisual = (visualStorage.Count > 0) ? visualStorage.Dequeue() : Instantiate(pv);
            newVisual.Setup(text, spawn, 0.75f, size, textColor);
        }
    }
    public void ReturnVisual(PointsVisual visual)
    {
        visualStorage.Enqueue(visual);
        visual.gameObject.SetActive(false);
    }
    public Button NewShapeButton(string text, Action onClick)
    {
        Button newButton = (shapeButtonStorage.Count > 0) ? shapeButtonStorage.Dequeue() : Instantiate(shapeButton);
        newButton.onClick.RemoveAllListeners();
        newButton.onClick.AddListener(() => onClick());
        newButton.transform.SetParent(putShapeButtons);
        newButton.transform.localScale = Vector3.one;
        newButton.GetComponentInChildren<TMP_Text>().text = text;
        newButton.transform.SetAsLastSibling();
        newButton.gameObject.SetActive(true);
        return newButton;
    }
    public void ReturnShapeButton(Button button)
    {
        shapeButtonStorage.Enqueue(button);
        button.gameObject.SetActive(false);
    }
    public void GameOver(string loseMessage)
    {
        if (gameState != GameState.GameOver)
        {
            nextShapeVisual.gameObject.SetActive(false);
            resign.gameObject.SetActive(false);
            gameTimer?.Stop();
            //InputManager.instance.enabled = false;
            tutorialBackground.gameObject.SetActive(true);
            guideButton.gameObject.SetActive(false);
            replay.transform.parent.gameObject.SetActive(true);
            titleScreen.transform.parent.gameObject.SetActive(true);
            gameState = GameState.GameOver;

            bool won = false;
            GameMode currentSetting = PrefManager.GetMode();

            if (currentSetting == GameMode.Combine_Crown)
            {
                won = mergedCrowns;
                if (won)
                {
                    if (PrefManager.GetScore(currentSetting) < 0 || PrefManager.GetScore(currentSetting) > dropped)
                        PrefManager.SetScore(currentSetting, dropped);
                }
            }
            else if (currentSetting == GameMode.Endless)
            {
                if (PrefManager.GetScore(currentSetting) < score)
                    PrefManager.SetScore(currentSetting, score);
            }
            PlayerPrefs.Save();

            if (won)
            {
                AudioManager.instance.PlaySound(winSound, 0.5f);
                tutorialText.text = AutoTranslate.You_Won(dropped.ToString());
            }
            else
            {
                AudioManager.instance.PlaySound(loseSound, 0.5f);
                tutorialText.text = loseMessage;
            }
        }
    }
    IEnumerator FlashWarning(int number)
    {
        AudioManager.instance.PlaySound(timerSound, 0.5f);
        Vector2 zeroSize = new(0, 0);
        Vector2 maxSize = new(1, 1);

        warningText.transform.localScale = zeroSize;
        warningText.text = $"{number}";

        float elapsedTime = 0f;
        float waitTime = 0.5f;
        while (elapsedTime < waitTime)
        {
            warningText.transform.localScale = Vector3.Lerp(zeroSize, maxSize, elapsedTime / waitTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        warningText.transform.localScale = maxSize;
    }
#endregion
#region Helpers
    public static void ApplySprite(Image image, Shape shape, bool large)
    {
        image.gameObject.SetActive(true);
        image.transform.parent.gameObject.SetActive(true);
        image.sprite = shape.GetSpriteRenderer.sprite;
        image.color = shape.GetSpriteRenderer.color;
        image.rectTransform.sizeDelta = shape.UISize(large);
    }
    public (float left, float right) XSpawnRange() => (leftWall.position.x + 0.25f, rightWall.position.x - 0.25f);
    public (float lowest, float highest) YSpawnRange() => (floor.position.y + 0.25f, ceiling.position.y - 0.25f);
    public float DropAtTop()
    {
        return dropState switch
        {
            ColumnDrop.Top => YSpawnRange().highest,
            ColumnDrop.Bottom => YSpawnRange().lowest,
            _ => 0,
        };
    }
    public void ChangeGravity(ColumnDrop newState)
    {
        dropState = newState;
        if (dropState == ColumnDrop.Top)
        {
            deathLine.transform.localPosition = new Vector3(0, ceiling.transform.localPosition.y - 0.25f, 0);
            ceiling.gameObject.SetActive(false);
            floor.gameObject.SetActive(true);
            Physics2D.gravity = new Vector2(0, -10);
            StartCoroutine(ChangeArrow(270));
        }
        else
        {
            deathLine.transform.localPosition = new Vector3(0, floor.transform.localPosition.y + 0.25f, 0);
            ceiling.gameObject.SetActive(true);
            floor.gameObject.SetActive(false);
            Physics2D.gravity = new Vector2(0, 10);            
            StartCoroutine(ChangeArrow(90));
        }

        IEnumerator ChangeArrow(int newZPos)
        {
            if (gravityArrow.transform.localEulerAngles.z == newZPos)
                yield break;
            
            Vector2 zeroSize = new(0, 0);
            Vector2 maxSize = new(3, 3);

            Vector3 currRot = gravityArrow.localEulerAngles;
            if (currRot.z == newZPos)
                yield break;
            Vector3 newRot = new(0, 0, newZPos);

            gravityArrow.localScale = zeroSize;

            float elapsedTime = 0f;
            float waitTime = 0.5f;
            while (elapsedTime < waitTime)
            {
                gravityArrow.localScale = Vector3.Lerp(zeroSize, maxSize, elapsedTime / waitTime);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            gravityArrow.localScale = maxSize;

            elapsedTime = 0f;
            while (elapsedTime < waitTime)
            {
                gravityArrow.localEulerAngles = Vector3.Lerp(currRot, newRot, elapsedTime / waitTime);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            gravityArrow.localEulerAngles = newRot;

            elapsedTime = 0f;
            while (elapsedTime < waitTime)
            {
                gravityArrow.localScale = Vector3.Lerp(maxSize, zeroSize, elapsedTime / waitTime);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            gravityArrow.localScale = zeroSize;
        }
    }
#endregion
}
public class CreatedShape : CustomEvent
{
    public Shape newShape { get; private set; }
    public CreationType type {get; private set;}

    public CreatedShape(Shape newShape, CreationType type)
    {
        this.newShape = newShape;
        this.type = type;
    }
}