namespace First_IP_ISRPO
{
    internal class Program
    {
        static char[,] board = {
            { '1', '2', '3' },
            { '4', '5', '6' },
            { '7', '8', '9' }
        };

        static char player = 'X';
        static char bot = 'O';

        static void Main(string[] args)
        {
            while (true)
            {
                PrintBoard();
                PlayerMove();
                if (CheckWin(player))
                {
                    PrintBoard();
                    Console.WriteLine("Вы выиграли!");
                    break;
                }
                if (IsDraw())
                {
                    PrintBoard();
                    Console.WriteLine("Ничья!");
                    break;
                }

                BotMove();
                if (CheckWin(bot))
                {
                    PrintBoard();
                    Console.WriteLine("Бот выиграл!");
                    break;
                }
                if (IsDraw())
                {
                    PrintBoard();
                    Console.WriteLine("Ничья!");
                    break;
                }
            }
        }

        static void PrintBoard()
        {
            Console.Clear();
            Console.WriteLine("Крестики-нолики");
            Console.WriteLine();
            for (int i = 0; i < 3; i++)
            {
                Console.Write(" ");
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(board[i, j]);
                    if (j < 2) Console.Write(" | ");
                }
                Console.WriteLine();
                if (i < 2) Console.WriteLine("---+---+---");
            }
            Console.WriteLine();
        }

        static void PlayerMove()
        {
            int move;
            while (true)
            {
                Console.WriteLine("Ваш ход(1-9): ");
                if(int.TryParse(Console.ReadLine(), out move) && move >= 1 && move <= 9)
                {
                    int row = (move - 1) / 3;
                    int col = (move - 1) % 3;
                    if (board[row, col] != player && board[row, col] != bot)
                    {
                        board[row, col] = player;
                        break;
                    }
                }
                Console.WriteLine("Некорректный ход, попробуйте снова.") ;
            }
        }

        static void BotMove()
        {
            if (TryCompleteLine(bot)) return;

            if (TryCompleteLine(player)) return;

            if (board[1, 1] != player && board[1, 1] != bot)
            {
                board[1, 1] = bot;
                return;
            }

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (board[i, j] != player && board[i, j] != bot)
                    {
                        board[i, j] = bot;
                        return;
                    }
        }

        static bool TryCompleteLine(char symbol)
        {
            for(int i = 0; i < 3; i++)
            {
                if (CountLine(symbol, i, 0, 0, 1)) return true;

                if (CountLine(symbol, 0, i, 1, 0)) return true;
            }

            if (CountLine(symbol, 0, 0, 1, 1)) return true;
            if (CountLine(symbol, 0, 2, 1, -1)) return true;

            return false;
        }

        static bool CountLine(char symbol, int row, int col, int dRow, int dCol)
        {
            int countSymbol = 0;
            int emptyRow = -1, emptyCol = -1;
            for(int k = 0; k < 3; k++)
            {
                char c = board[row + k * dRow, col + k * dCol];
                if(c == symbol) countSymbol++;
                else if(c != player && c != bot)
                {
                    emptyRow = row + k * dRow;
                    emptyCol = col + k * dCol;
                }
            }
            if(countSymbol == 2 && emptyRow != -1)
            {
                board[emptyRow, emptyCol] = bot;
                return true;
            }
            return false;
        }

        static bool CheckWin(char symbol)
        {
            for (int i = 0; i < 3; i++)
                if ((board[i, 0] == symbol && board[i, 1] == symbol && board[i, 2] == symbol) ||
                    (board[0, i] == symbol && board[1, i] == symbol && board[2, i] == symbol))
                    return true;

            if ((board[0, 0] == symbol && board[1, 1] == symbol && board[2, 2] == symbol) ||
                (board[0, 2] == symbol && board[1, 1] == symbol && board[2, 0] == symbol))
                return true;

            return false;
        }

        static bool IsDraw()
        {
            foreach (char c in board)
                if (c != player && c != bot) return false;
            return true;
        }
    }
}
