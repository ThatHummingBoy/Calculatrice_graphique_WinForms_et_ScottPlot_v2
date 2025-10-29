namespace TP3_Calculatrice_graphique
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBoxX0_TextChanged(object sender, EventArgs e)
        {
            if (textBoxX0.Text == "")
                return;

            graphique.Plot.Axes.SetLimits(double.Parse(textBoxX0.Text));
            graphique.Refresh();
        }

        private void textBoxXmax_TextChanged(object sender, EventArgs e)
        {
            if (textBoxXmax.Text == "" || textBoxX0.Text == "")
                return;

            graphique.Plot.Axes.SetLimits(double.Parse(textBoxX0.Text), double.Parse(textBoxXmax.Text));
            graphique.Refresh();
        }
    }
}
