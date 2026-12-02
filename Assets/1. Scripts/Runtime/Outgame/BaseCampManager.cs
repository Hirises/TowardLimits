using System.Linq;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BaseCampManager : MonoBehaviour
{
    public static BaseCampManager instance;

    [SerializeField] private Canvas[] canvasList;
    [SerializeField] private Inventory inventoryUI;
    [SerializeField] private UnitReinforceArea unitReinforceArea;
    [SerializeField] private UnitInfoPopup unitInfoPopup;
    [SerializeField] private TMP_Text stageText;
    [SerializeField] private string stageTextFormat = "Stage {0}";
    [SerializeField] private TMP_Text persuadedText;
    [SerializeField] private TMP_Text proveText;
    [SerializeField] private Sprite stageInfoSpeakerSprite;
    private void Awake(){
        instance = this;
    }

    private void Start(){
        Setup();

        if(GameManager.instance.playerData.stage == 0){
            CutsceneManager.instance.PlayCutScene("BaseCamp1");
        }else if(GameManager.instance.playerData.stage == 1){
            CutsceneManager.instance.PlayCutScene("BaseCamp2");
        }
    }

    public void Setup(){
        GameManager.instance.PrepareUpcomingStages();
        stageText.text = string.Format(stageTextFormat, GameManager.instance.playerData.stage);
        persuadedText.text = $"{GameManager.instance.playerData.Persuaded}%";
        proveText.text = $"{GameManager.instance.playerData.Prove}%";
        inventoryUI.Setup(GameManager.instance.playerData.units, unitReinforceArea.StartDrag, unitInfoPopup.ToggleFix);
        SetCanvasState(0);
    }

    public void TowardNorth(){
        StartGame(Polar.North);
    }

    public void TowardSouth(){
        StartGame(Polar.South);
    }

    public void StartGame(Polar direction){
        GameManager.instance.SelectPreparedStage(direction);
        LoadingScene.instance.ShowAndLoad("Game", GameManager.instance.MIN_LOADING_DELAY).Forget();
    }

    public void ShowStageInfo(){
        if(CutsceneManager.instance.isPlaying) return;
        string dialogue = StageInfoDialogue.Build(
            GameManager.instance.GetUpcomingStage(Polar.North),
            GameManager.instance.GetUpcomingStage(Polar.South),
            GameManager.instance.commonSettings);
        CutsceneManager.instance.PlayDialogue(new CutSceneAction{
            name = "싱크함수",
            text = dialogue,
            sprite = stageInfoSpeakerSprite,
            isLeft = true,
        });
    }

    public void SetCanvasState(int index)
    {
        for(int i = 0; i < canvasList.Length; i++)
        {
            canvasList[i].gameObject.SetActive(index == i);
        }
    }
}
