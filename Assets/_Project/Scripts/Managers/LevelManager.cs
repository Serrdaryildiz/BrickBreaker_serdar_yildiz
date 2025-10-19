using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public List<Level> levels;

    public int levelNo;

    public Ball ballPrefab;

    private Level _currentLevel;
    private Ball _currenBall;

    public void RestartLevelManager()

    {
        DestroyCurrentLevel();
        CreateNewLevel();
        DestroyCurrentBall();
        CreateNewBall();
    }

    private void CreateNewBall()
    {
        _currenBall = Instantiate(ballPrefab, new Vector3(0,-2,0), Quaternion.identity);
    }

    private void DestroyCurrentBall()
    {
        if (_currenBall != null)
        {
            Destroy(_currenBall.gameObject);
        }
    }

    private void CreateNewLevel()
    {
        levelNo = Mathf.Clamp(levelNo, 1, levels.Count);

        _currentLevel = Instantiate(levels[levelNo - 1]);
    }

    private void DestroyCurrentLevel()
    {
        if (_currentLevel != null)
        {
            Destroy(_currentLevel.gameObject);
        }
    }

}





