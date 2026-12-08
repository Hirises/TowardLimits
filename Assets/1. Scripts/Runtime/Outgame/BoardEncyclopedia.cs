using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoardEncyclopedia : MonoBehaviour
{
    [SerializeField] private GameObject boardPage;
    [SerializeField] private GameObject encyclopediaPage;
    [SerializeField] private Image pageImage;
    [SerializeField] private Sprite[] allyPages;
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text proveTens;
    [SerializeField] private TMP_Text proveOnes;
    [SerializeField] private TMP_Text persuadedTens;
    [SerializeField] private TMP_Text persuadedOnes;

    private int pageIndex;

    private void OnEnable()
    {
        PlayerData playerData = GameManager.instance.playerData;
        SetDigits(playerData.Prove, proveTens, proveOnes);
        SetDigits(playerData.Persuaded, persuadedTens, persuadedOnes);
        CloseEncyclopedia();
    }

    public void OpenEncyclopedia()
    {
        pageIndex = 0;
        UpdatePage();
        boardPage.SetActive(false);
        encyclopediaPage.SetActive(true);
    }

    public void CloseEncyclopedia()
    {
        encyclopediaPage.SetActive(false);
        boardPage.SetActive(true);
    }

    public void PreviousPage()
    {
        pageIndex = Mathf.Max(0, pageIndex - 1);
        UpdatePage();
    }

    public void NextPage()
    {
        pageIndex = Mathf.Min(allyPages.Length - 1, pageIndex + 1);
        UpdatePage();
    }

    private void UpdatePage()
    {
        pageImage.sprite = allyPages[pageIndex];
        previousButton.interactable = pageIndex > 0;
        nextButton.interactable = pageIndex < allyPages.Length - 1;
    }

    private static void SetDigits(int value, TMP_Text tens, TMP_Text ones)
    {
        tens.text = (value / 10).ToString();
        ones.text = (value % 10).ToString();
    }
}
