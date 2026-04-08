using System;
using System.Drawing;
using System.Windows.Forms;
namespace Saper
{
    public class MineCell : Button
    {
        public bool HasMine; int X, Y; GameForm gf;
        bool flag, open;

        public MineCell(int x, int y, GameForm g)
        {
            X = x; Y = y; gf = g; Size = new Size(22, 22); Font = new Font("Segoe UI", 9);
            FlatStyle = FlatStyle.Flat;
            MouseDown += (s, e) => {
                if (open) return;
                if (e.Button == MouseButtons.Right) { flag = !flag; Text = flag ? "🚩" : ""; }
                else if (e.Button == MouseButtons.Left && !flag) Open();
            };
        }
        public int CountMines()
        {
            int c = 0;
            for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = X + dx, ny = Y + dy;
                    if (nx >= 0 && ny >= 0 && nx < gf.grid.GetLength(0) && ny < gf.grid.GetLength(1) && gf.grid[nx, ny].HasMine) c++;
                }
            return c;
        }
        public void Open()
        {
            if (open || flag) return; open = true; BackColor = Color.LightGray;
            if (HasMine) { gf.End(false); return; }
            Text = CountMines().ToString();
            if (Text == "0") ForeColor = Color.Gray;
            gf.CheckWin();
        }
    }
}