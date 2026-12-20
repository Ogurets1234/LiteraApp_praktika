using System;
using System.Drawing;
using System.Windows.Forms;

namespace LiteraApp
{
    // Капча 2 x 2: четыре фрагмента меняются местами поочерёдным щелчком по двум из них
    public class CaptchaPanel : Panel
    {
        const int Cell = 110;                       // размер одного фрагмента на экране
        readonly PictureBox[] boxes = new PictureBox[4];
        readonly Image[] pieces;                    // pieces[i] - правильный фрагмент номер i+1
        int[] order = new int[4];                   // order[позиция] = номер фрагмента (0..3)
        int selected = -1;                          // выбранная позиция
        static readonly Random rnd = new Random();

        public CaptchaPanel(Image[] fragments)
        {
            pieces = fragments;
            Size = new Size(Cell * 2 + 6, Cell * 2 + 6);
            for (int i = 0; i < 4; i++)
            {
                int pos = i;
                PictureBox pb = new PictureBox();
                pb.Size = new Size(Cell, Cell);
                pb.Location = new Point(2 + (i % 2) * (Cell + 2), 2 + (i / 2) * (Cell + 2));
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                pb.Cursor = Cursors.Hand;
                pb.Click += (s, e) => Pick(pos);
                boxes[i] = pb;
                Controls.Add(pb);
            }
            Shuffle();
        }

        // Перемешивание: порядок никогда не совпадает с правильным
        public void Shuffle()
        {
            do
            {
                order = new int[] { 0, 1, 2, 3 };
                for (int i = 3; i > 0; i--)
                {
                    int j = rnd.Next(i + 1);
                    int t = order[i]; order[i] = order[j]; order[j] = t;
                }
            } while (IsSolved());
            selected = -1;
            Redraw();
        }

        // Проверка: текущий порядок сравнивается с правильным (1,2,3,4)
        public bool IsSolved()
        {
            for (int i = 0; i < 4; i++)
                if (order[i] != i) return false;
            return true;
        }

        void Pick(int pos)
        {
            if (selected < 0) selected = pos;                 // первый щелчок: выбрать
            else if (selected == pos) selected = -1;          // повторный: снять выбор
            else
            {
                int t = order[selected]; order[selected] = order[pos]; order[pos] = t;   // обмен
                selected = -1;
            }
            Redraw();
        }

        void Redraw()
        {
            for (int i = 0; i < 4; i++)
            {
                boxes[i].Image = pieces[order[i]];
                boxes[i].BackColor = i == selected ? Color.OrangeRed : Color.Transparent;
                boxes[i].Padding = i == selected ? new Padding(4) : new Padding(0);
            }
        }
    }
}
