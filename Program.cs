namespace minesweeper;


class Board
{
    int width, height;

    Cell[,] board;
    int[,] flagBoard;

    public bool IsLost = false;

    public int MineCount = 0;
    public int FlagCount = 0;

    public Board(int width, int height)
    {
        this.width = width;
        this.height = height;
        board = new Cell[height, width];

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                board[i, j] = Cell.Hidden;
            }
        }
    }

    public void RandomMines()
    {
        Random random = new Random();
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                int number = random.Next(0, 17);
                if (number > 14)
                {
                    board[i, j] = Cell.Mine;
                    MineCount++;
                }
            }
        }
    }

    public bool IsWon()
    {
        int hidden = 0;
        for (int i = 0; i < height; i++)
            for (int j = 0; j < width; j++)
                if (board[i, j] == Cell.Hidden) hidden++;
        return hidden == 0;
    }

    private void PrintCell(int x, int y, int mines, bool full = false)
    {
        switch (board[x, y])
        {
            case Cell.Open:
                Console.ForegroundColor = ConsoleColor.Blue;
                if (mines == 0)
                {
                    Console.Write("   ");
                } else
                {
                    Console.Write($"[{mines}]");
                }
                break;

            case Cell.Mine:
                if (full) {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("[*]");
                } else {
                    Console.Write("[_]");
                }
                break;
            default:
                Console.Write("[_]");
                break;
        }
        Console.ForegroundColor = ConsoleColor.White;
    }

    public void ShowBoardGame(bool full = false)
    {
        Console.Write(" ");
        for (int i = 0; i < height; i++)
        {
            Console.Write("[" + i + "]");
        }
        Console.WriteLine();
       

        for (int i = 0; i < height; i++)
        {
            Console.Write(i);
            for (int j = 0; j < width; j++)
            {
                int mines = CountMinesAround(i, j);
                PrintCell(i, j, mines, full);
            }
            Console.WriteLine();
        }
    }

    private bool IsWithin(int x, int y)
    {
        return x >= 0 && y >= 0 && x < height && y < width;
    }

    private int CountMinesAround(int x, int y)
    {
        int count = 0;
        for (int i = x - 1; i <= x + 1; i++)
        {
            for (int j = y - 1; j <= y + 1; j++)
            {
                if (!IsWithin(i, j)) continue;
                if (board[i, j] == Cell.Mine) count++;
            }
        }
        return count;
    }


    private bool IsFillable(int x, int y)
    {
        return CountMinesAround(x, y) == 0;
    }

    public void FloodFill(int x, int y)
    {
        if (!IsWithin(x, y)) return;
        if (board[x, y] == Cell.Open) return;

        board[x, y] = Cell.Open;

        if (IsFillable(x, y))
        {
            board[x, y] = Cell.Open;

            for (int i = x - 1; i <= x + 1; i++)
            {
                for (int j = y - 1; j <= y + 1; j++)
                {
                    if (!IsWithin(i, j)) continue;
                    FloodFill(i, j);
                }
            }
        }
        else return;
    }

    public void OpenCell(int x, int y)
    {
        if (board[x, y] == Cell.Mine)
        {
            Console.WriteLine("You lost!");
            ShowBoardGame(true);
            IsLost = true;
        }
        else
        {
            FloodFill(x, y);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Board b = new Board(10, 10);
        b.RandomMines();
        while (true)
        {
            if (b.IsWon() || b.IsLost)
            {
                Console.Clear();
                if (b.IsWon() && !b.IsLost)
                {
                    Console.WriteLine("You won!");
                } else if (!b.IsWon() && b.IsLost)
                {
                    Console.WriteLine("You lost!");
                }
                
                b.ShowBoardGame(true);
                Console.WriteLine();
                Main([]);
                break;
            }
            
            
            b.ShowBoardGame();

            Console.WriteLine("Enter column");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter row");
            int y = int.Parse(Console.ReadLine());
            Console.Clear();
            b.OpenCell(y, x);
        }


    }
}