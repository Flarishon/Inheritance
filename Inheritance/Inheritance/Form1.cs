namespace Inheritance
{
    public partial class Form1 : Form
    {
        List<Sweet> sweetsList = new List<Sweet>();

        public Form1()
        {
            InitializeComponent();
            ShowInfo();
        }

        private void btnRefill_Click(object sender, EventArgs e)
        {
            this.sweetsList.Clear();
            var rnd = new Random();
            for (var i = 0; i < 10; ++i)
            {
                switch (rnd.Next() % 3)
                {
                    case 0:
                        this.sweetsList.Add(Chocolate.Generate());
                        break;
                    case 1:
                        this.sweetsList.Add(Bakery.Generate());
                        break;
                    case 2:
                        this.sweetsList.Add(Fruit.Generate());
                        break;
                }
            }
            ShowInfo();
        }
        private void ShowInfo()
        {
            int chocolateCount = 0;
            int bakeryCount = 0;
            int fruitCount = 0;
            string list = "";

            foreach (var fruit in this.sweetsList)
            {
                if (fruit is Chocolate)
                {
                    chocolateCount += 1;
                    list += "Шоколадка\n";
                }
                else if (fruit is Bakery)
                {
                    bakeryCount += 1;
                    list += "Выпечка\n";
                }
                else if (fruit is Fruit)
                {
                    fruitCount += 1;
                    list += "Фрукт\n";
                }
            }

            txtInfo.Text = "Шоколадки\tВыпечка\tФрукты";
            txtInfo.Text += "\n";
            txtInfo.Text += String.Format("{0}\t\t{1}\t\t{2}", chocolateCount, bakeryCount, fruitCount);
            txtList.Text = list;
        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            if (this.sweetsList.Count == 0)
            {
                txtOut.Text = "Пусто";
                return;
            }

            var fruit = this.sweetsList[0];

            this.sweetsList.RemoveAt(0);

            txtOut.Text = fruit.GetInfo();

            ShowInfo();
        }
    }
}
