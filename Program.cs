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
            PrintBoard();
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

        }

        static void BotMove()
        {

        }

        static bool TryCompleteLine(char symbol)
        {

        }

        static bool CountLine(char symbol, int row, int col, int dRow, int dCol)
        {

        }

        static bool CheckWin(char symbol)
        {

        }

        static bool IsDraw()
        {

        }
    }
}
