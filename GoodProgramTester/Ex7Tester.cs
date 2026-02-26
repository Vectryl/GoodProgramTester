using System.Text;

namespace GoodProgramTester
{
    internal class Ex7Tester : ITester
    {
        private int[,] board;
        private int rows, cols, seq;

        private readonly Random rng = new();

        public Test GenerateRandomTest()
        {
            StringBuilder info = new();

            // ===== 1) Board size =====
            bool forceTtt = rng.NextDouble() < 0;

            if (forceTtt)
            {
                rows = 3;
                cols = 3;
            }
            else
            {
                rows = rng.Next(3, 5);
                cols = rng.Next(4, 5);
            }

            ITester.AppendLine(info, rows.ToString(), "Board size rows");
            ITester.AppendLine(info, cols.ToString(), "Board size cols");

            if (rows < 2 || cols < 2 || rows > 100 || cols > 100)
                return new Test(info.ToString());

            bool isConnect2 = (rows == 2 || cols == 2);
            bool isTtt = !isConnect2 && (rows == 3 || cols == 3);

            board = new int[rows, cols];
            seq = ComputeSequence(rows, cols);

            if (!isTtt) // connect-2 or connect-x
            {
                char p1 = 'h';
                char p2 = 'h';

                ITester.AppendLine(info, $"{p1}", "Player1Type");
                ITester.AppendLine(info, $"{p2}", "Player2Type");
            }

            bool gameOver = false;
            int player = 1;

            int safety = rows * cols;

            while (!gameOver && safety-- > 0)
            {
                int move = -1;
                bool moved = false;

                if (isTtt)
                {
                    do
                    {
                        move = rng.Next(1, 10);
                    } while (!ApplyTttMove(move, player));

                    ITester.AppendLine(info, move.ToString(), "HumanMove(TTT)");
                }
                else
                {
                    for (int tries = 0; tries < cols * 2 && !moved; tries++)
                    {
                        move = rng.Next(1, cols + 1);
                        moved = ApplyConnectMove(move, player);
                    }

                    if (!moved)
                        break; // board full
                    ITester.AppendLine(info, move.ToString(), "HumanMove");
                }

                if (CheckWin(player) || IsDraw())
                    gameOver = true;

                player = 3 - player;
            }

            return new Test(info.ToString());
        }

        private int ComputeSequence(int rows, int cols)
        {
            int m = Math.Max(rows, cols);

            if (rows < 2 || cols < 2 || rows > 100 || cols > 100)
                return -1; // invalid board, just for completeness

            if (rows == 2 || cols == 2)
                return 2;

            if (rows == 3 || cols == 3)
                return 3; // Tic-Tac-Toe

            if (m >= 4 && m <= 5)
                return 3;

            if (m >= 6 && m <= 10)
                return 4;

            return 5;
        }

        private bool ApplyTttMove(int cell, int player)
        {
            int r = (cell - 1) / cols;
            int c = (cell - 1) % cols;

            if (board[r, c] != 0)
                return false;

            board[r, c] = player;
            return true;
        }

        private bool ApplyConnectMove(int col, int player)
        {
            col--; // 1-based → 0-based

            for (int r = rows - 1; r >= 0; r--)
            {
                if (board[r, col] == 0)
                {
                    board[r, col] = player;
                    return true;
                }
            }

            return false; // column full
        }

        private bool CheckWin(int player)
        {
            int[] dr = { 0, 1, 1, 1 };
            int[] dc = { 1, 0, 1, -1 };

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (board[r, c] != player) continue;

                    for (int d = 0; d < 4; d++)
                    {
                        int rr = r, cc = c, count = 0;

                        while (rr >= 0 && rr < rows && cc >= 0 && cc < cols && board[rr, cc] == player)
                        {
                            count++;
                            if (count == seq) return true;
                            rr += dr[d];
                            cc += dc[d];
                        }
                    }
                }
            }

            return false;
        }

        private bool IsDraw()
        {
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (board[r, c] == 0)
                        return false;

            return true;
        }
    }
}
