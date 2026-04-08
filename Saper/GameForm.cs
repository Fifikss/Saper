using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Saper
{
    public partial class GameForm : Form
    {
        StartForm start; string name; int W, H, rate, mines, opened;
        public MineCell[,] grid;
        public GameForm(StartForm s, string n, int w, int h, int r)
        {
            InitializeComponent();
            start = s; name = n; W = w; H = h; rate = r;
        }
        private void GameForm_Load(object sender, EventArgs e)
        {
            ClientSize = new Size(W * 22, H * 22 + 30);
            grid = new MineCell[W, H];
            var rnd = new Random();
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
                {
                    grid[x, y] = new MineCell(x, y, this) { Location = new Point(x * 22, y * 22) };
                    Controls.Add(grid[x, y]);
                    if (rnd.Next(100) < rate) { grid[x, y].HasMine = true; mines++; }
                }
            // П.5: Автооткрытие первого поля с 0
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
                    if (grid[x, y].CountMines() == 0) { grid[x, y].Open(); return; }
        }

        public void CheckWin() { if (++opened == W * H - mines) End(true); }
        public void End(bool win)
        {
            MessageBox.Show(win ? "Победа!" : "Поражение!");
            File.AppendAllText("stats.txt", $"{(win ? "Победа" : "Поражение")} {name} {W} {H} {rate}\n");
            Close();
        }
        private void GameForm_FormClosed(object sender, FormClosedEventArgs e) => start.Show();
    }
}
