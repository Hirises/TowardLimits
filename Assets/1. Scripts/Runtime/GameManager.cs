using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;

/// <summary>
/// 전체 씬 홀더
/// </summary>
public class GameManager : MonoBehaviour
{
    //싱글톤
    public static GameManager instance;

    [Header("Data")]
    [SerializeField] public ResourceHolder resourceHolder;
    [SerializeField, InlineProperty, HideLabel] public CommonSettingsModel commonSettings;

    [Header("Debug")]
    [SerializeField] public bool DEBUG_MODE = false;
    [SerializeField] public bool SKIP_INTENTIONAL_DELAY = false;
    [SerializeField] public bool SKIP_CUTSCENE = false;
    [SerializeField] public float MIN_LOADING_DELAY = 3f;
    [SerializeField] private UnitType[] unitlist;
    [SerializeField] private Polar direction;

    public PlayerData playerData;
    public StageModel currentStage;
    public StagePlan currentStagePlan { get; private set; }

    private readonly Dictionary<Polar, StagePlan> upcomingStages = new();
    private int preparedStageNumber = -1;

    private void Awake(){
        if(instance != null){
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        //싱글톤 검증 완료 -----

        DataFetcher.FetchData();
        if(playerData == null){
            playerData = new PlayerData();
        }
        if(DEBUG_MODE){
            playerData.units = new List<UnitStatus>();
            foreach(UnitType unitType in unitlist){
                if(unitType == UnitType.None){
                    continue;
                }
                playerData.units.Add(UnitStatus.FromType(unitType));
            }
            playerData.direction = direction;
        }
        Application.targetFrameRate = 60;
    }

    public void PrepareUpcomingStages(){
        GetUpcomingStage(Polar.North);
        GetUpcomingStage(Polar.South);
    }

    public StagePlan GetUpcomingStage(Polar direction){
        if(preparedStageNumber != playerData.stage){
            upcomingStages.Clear();
            preparedStageNumber = playerData.stage;
        }
        if(!upcomingStages.TryGetValue(direction, out StagePlan plan)){
            StagePlan.TryCreate(playerData.stage, direction, out plan);
            upcomingStages.Add(direction, plan);
        }
        return plan;
    }

    public void SelectPreparedStage(Polar direction){
        StagePlan plan = GetUpcomingStage(direction);
        if(plan == null){
            throw new System.InvalidOperationException($"No stage found for stage: {playerData.stage}, direction: {direction}");
        }
        currentStagePlan = plan;
        playerData.direction = direction;
        currentStage = currentStagePlan.Stage;
    }

    public void SetGameSpeed(float speed)
    {
        Time.timeScale = speed;
    }
}
