using System.Collections.Generic;
using UnityEngine;

public class GameSelectCanvas : MonoBehaviour
{

    public List<GameSelect> gameSelectList;

    public GameSelectMethod gameSelectMethod;

    public void SetNames()
    {
        int index = 0;
        foreach (GameSelect gameSelect in gameSelectList)
        {
            gameSelect.gameName = (GameName)index;
            gameSelect.SetGameName();
            index++;
        }
    }

    //  이것이 필요한가..? <- 별 칠하는데 필요하네
    public void HandleClearedGames(HashSet<GameName> clearedGames)
    {
        foreach (GameSelect gameSelect in gameSelectList)
        {
            if (clearedGames.Contains(gameSelect.gameName))
            {
                gameSelect.SetThisGameClear();
            }
        }
    }

    //  호스트만 클릭 가능하도록 하기 위함.
    public void EnableClicks(HashSet<GameName> clearedGames)
    {
        foreach (GameSelect gameSelect in gameSelectList)
        {
            if (!clearedGames.Contains(gameSelect.gameName))
            {
                gameSelect.EnableClick();
            }
        }
    }

    public void SelectCanvasActive()
    {
        gameObject.SetActive(true);
        //  이제 method의 종류에 따라 선택가능하게 할 지 어쩌구~
    }

    public void ShowSelectedGame(GameName gameName)
    {
        gameSelectList[(int)gameName].ShowSelected();
    }

    public void AllClickDisable()
    {
        foreach (GameSelect gameSelect in gameSelectList)
        {
            gameSelect.DisableClick();
        }
    }
}

