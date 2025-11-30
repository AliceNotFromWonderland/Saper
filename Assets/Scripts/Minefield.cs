using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Minefield : MonoBehaviour
{
    [SerializeField] int width;
    [SerializeField] int height;
    [SerializeField] MinefieldVisualizer visualizer;
    [SerializeField] GameManager gameManager;
    private bool gameEnded = false;

    [Range(15, 50)]
    [SerializeField] int bombPercentage;
    List<Cell> cells = new List<Cell>();
    Dictionary<Vector3Int, Cell> positionToCell = new Dictionary<Vector3Int, Cell>();
    int totalCells;
    int bombsToSetup;
    int remainedBombs;
    int settedFlags = 0;
    int closedCells;

    public int Width { get => width; }
    public int Height { get => height; }

    private void Awake()
    {
        totalCells = width * height;
        bombsToSetup = totalCells * bombPercentage / 100;
        remainedBombs = bombsToSetup;
        closedCells = totalCells;
    }

    public void SetBombFlag(Vector3Int cellCoords)
    {
        Cell cell = positionToCell[cellCoords];
        SetBombFlagResult result = cell.SetBombFlag();
        if (result == SetBombFlagResult.Setted)
        {
            settedFlags++;
            visualizer.SetBombFlag(cell, result);
            if (cell.IsBomb)
            {
                remainedBombs--;
                if (remainedBombs == 0 && settedFlags == bombsToSetup)
                {
                    print("You win");
                }
            }
        }
        if (result == SetBombFlagResult.Unsetted)
        {
            visualizer.SetBombFlag(cell, result);
            settedFlags--;
            if (cell.IsBomb)
            {
                remainedBombs++;
            }
        }
    }

    public void OpenCellByCoords(Vector3Int cellCoords)
    {
        if (gameEnded) return;

        Cell cell = positionToCell[cellCoords];
        OpenCellResult result = cell.OpenCell();

        if (result == OpenCellResult.Opened)
        {
            int bombsAround = GetBombsAroundCell(cell);
            visualizer.OpenCell(cell, bombsAround);
            closedCells--;

            if (bombsAround == 0)
            {
                foreach (Cell neighbour in GetNeighbourCells(cell))
                {
                    OpenCellByCoords(new Vector3Int(neighbour.XCoord, neighbour.YCoord, 0));
                }
            }
        }

        if (result == OpenCellResult.Gameover)
        {
            gameEnded = true;
            visualizer.RevealAllBombs(); // Показываем все бомбы
            gameManager.ShowGameOver(false);
        }

        if (closedCells == bombsToSetup && !gameEnded)
        {
            gameEnded = true;
            gameManager.ShowGameOver(true);
        }
    }

    // Добавляем метод для получения всех клеток
    public List<Cell> GetAllCells()
    {
        return cells;
    }

    private IEnumerable<Cell> GetNeighbourCells(Cell cell)
    {
        List<Cell> neighbourCells = new List<Cell>();

        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                if (i == 0 && j == 0) continue;

                Vector3Int neighbourCoords = new Vector3Int(cell.XCoord + i, cell.YCoord + j, 0);
                if (!positionToCell.ContainsKey(neighbourCoords)) continue;

                Cell neighbourCell = positionToCell[neighbourCoords];
                neighbourCells.Add(neighbourCell);
            }
        }
        return neighbourCells;
    }

    private int GetBombsAroundCell(Cell cell)
    {
        int bombsAround = 0;
        foreach (var neighbour in GetNeighbourCells(cell))
        {
            if (neighbour.IsBomb)
            {
                bombsAround++;
            }
        }
        return bombsAround;
    }

    private void Start()
    {
        StartGame();
    }
    public void StartGame()
    {
        CreateMinefield();
        visualizer.VisuializeCellsOnStart(cells);
    }
    private void CreateMinefield()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Cell cell = new Cell(i, j);
                cells.Add(cell);
                positionToCell[new Vector3Int(i, j, 0)] = cell;
            }
        }
        SetBombs();
    }
    private void SetBombs()
    {
        int setBombs = 0;
        while (setBombs < bombsToSetup)
        {
            int randomIndex = Random.Range(0, cells.Count);
            if (cells[randomIndex].IsBomb) continue;
            cells[randomIndex].IsBomb = true;
            setBombs++;
        }
    }
}
