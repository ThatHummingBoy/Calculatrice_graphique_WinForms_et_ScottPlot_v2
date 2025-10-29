using ScottPlot.WinForms;

namespace TP3_Calculatrice_graphique
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        //private FormsPlot graphique;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button1 = new Button();
            labelX = new Label();
            comboBoxFct = new ComboBox();
            pictureBox1 = new PictureBox();
            textBoxX0 = new TextBox();
            labelEt = new Label();
            textBoxXmax = new TextBox();
            graphique = new FormsPlot();
            labelNbFct = new Label();
            comboBoxMarqueurs = new ComboBox();
            labelA = new Label();
            textBoxA = new TextBox();
            comboBoxCouleur = new ComboBox();
            textBoxHB = new TextBox();
            labelHB = new Label();
            textBoxK = new TextBox();
            label1 = new Label();
            textBoxB = new TextBox();
            labelB = new Label();
            textBoxC = new TextBox();
            labelC = new Label();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.AutoSize = true;
            button1.Location = new Point(0, 0);
            button1.Name = "button1";
            button1.Size = new Size(158, 42);
            button1.TabIndex = 0;
            button1.Text = "Effacer tout";
            button1.UseVisualStyleBackColor = true;
            // 
            // labelX
            // 
            labelX.AutoSize = true;
            labelX.Location = new Point(164, 5);
            labelX.Name = "labelX";
            labelX.Size = new Size(52, 32);
            labelX.TabIndex = 1;
            labelX.Text = "∆x :";
            // 
            // comboBoxFct
            // 
            comboBoxFct.DropDownWidth = 140;
            comboBoxFct.FormattingEnabled = true;
            comboBoxFct.Items.AddRange(new object[] { "Linéaire", "Quadratique", "Trigonométrique", "Exponentielle" });
            comboBoxFct.Location = new Point(46, 55);
            comboBoxFct.Name = "comboBoxFct";
            comboBoxFct.Size = new Size(142, 40);
            comboBoxFct.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 355);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(355, 131);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // textBoxX0
            // 
            textBoxX0.Location = new Point(222, 2);
            textBoxX0.Name = "textBoxX0";
            textBoxX0.Size = new Size(50, 39);
            textBoxX0.TabIndex = 5;
            textBoxX0.TextChanged += textBoxX0_TextChanged;
            // 
            // labelEt
            // 
            labelEt.AutoSize = true;
            labelEt.Location = new Point(278, 5);
            labelEt.Name = "labelEt";
            labelEt.Size = new Size(35, 32);
            labelEt.TabIndex = 6;
            labelEt.Text = "et";
            // 
            // textBoxXmax
            // 
            textBoxXmax.Location = new Point(317, 2);
            textBoxXmax.Name = "textBoxXmax";
            textBoxXmax.Size = new Size(50, 39);
            textBoxXmax.TabIndex = 7;
            textBoxXmax.TextChanged += textBoxXmax_TextChanged;
            // 
            // graphique
            // 
            graphique.DisplayScale = 2F;
            graphique.Location = new Point(373, 8);
            graphique.Name = "graphique";
            graphique.Size = new Size(789, 509);
            graphique.TabIndex = 0;
            // 
            // labelNbFct
            // 
            labelNbFct.AutoSize = true;
            labelNbFct.Location = new Point(12, 58);
            labelNbFct.Name = "labelNbFct";
            labelNbFct.Size = new Size(0, 32);
            labelNbFct.TabIndex = 8;
            // 
            // comboBoxMarqueurs
            // 
            comboBoxMarqueurs.FormattingEnabled = true;
            comboBoxMarqueurs.Items.AddRange(new object[] { "Cercle", "Triangle", "Carré", "Losange" });
            comboBoxMarqueurs.Location = new Point(222, 55);
            comboBoxMarqueurs.Name = "comboBoxMarqueurs";
            comboBoxMarqueurs.Size = new Size(145, 40);
            comboBoxMarqueurs.TabIndex = 9;
            // 
            // labelA
            // 
            labelA.AutoSize = true;
            labelA.Location = new Point(46, 113);
            labelA.Name = "labelA";
            labelA.Size = new Size(38, 32);
            labelA.TabIndex = 10;
            labelA.Text = "a :";
            // 
            // textBoxA
            // 
            textBoxA.Location = new Point(90, 110);
            textBoxA.Name = "textBoxA";
            textBoxA.Size = new Size(98, 39);
            textBoxA.TabIndex = 11;
            // 
            // comboBoxCouleur
            // 
            comboBoxCouleur.FormattingEnabled = true;
            comboBoxCouleur.Items.AddRange(new object[] { "Rouge", "Bleu", "Orange", "Violet" });
            comboBoxCouleur.Location = new Point(222, 110);
            comboBoxCouleur.Name = "comboBoxCouleur";
            comboBoxCouleur.Size = new Size(145, 40);
            comboBoxCouleur.TabIndex = 12;
            // 
            // textBoxHB
            // 
            textBoxHB.Location = new Point(90, 165);
            textBoxHB.Name = "textBoxHB";
            textBoxHB.Size = new Size(98, 39);
            textBoxHB.TabIndex = 13;
            // 
            // labelHB
            // 
            labelHB.AutoSize = true;
            labelHB.Location = new Point(46, 168);
            labelHB.Name = "labelHB";
            labelHB.Size = new Size(40, 32);
            labelHB.TabIndex = 14;
            labelHB.Text = "h :";
            // 
            // textBoxK
            // 
            textBoxK.Location = new Point(269, 165);
            textBoxK.Name = "textBoxK";
            textBoxK.Size = new Size(98, 39);
            textBoxK.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(222, 168);
            label1.Name = "label1";
            label1.Size = new Size(38, 32);
            label1.TabIndex = 16;
            label1.Text = "k :";
            // 
            // textBoxB
            // 
            textBoxB.Location = new Point(90, 220);
            textBoxB.Name = "textBoxB";
            textBoxB.Size = new Size(98, 39);
            textBoxB.TabIndex = 17;
            // 
            // labelB
            // 
            labelB.AutoSize = true;
            labelB.Location = new Point(46, 223);
            labelB.Name = "labelB";
            labelB.Size = new Size(40, 32);
            labelB.TabIndex = 18;
            labelB.Text = "b :";
            // 
            // textBoxC
            // 
            textBoxC.Location = new Point(269, 220);
            textBoxC.Name = "textBoxC";
            textBoxC.Size = new Size(98, 39);
            textBoxC.TabIndex = 19;
            // 
            // labelC
            // 
            labelC.AutoSize = true;
            labelC.Location = new Point(222, 223);
            labelC.Name = "labelC";
            labelC.Size = new Size(37, 32);
            labelC.TabIndex = 20;
            labelC.Text = "c :";
            // 
            // button2
            // 
            button2.AutoSize = true;
            button2.Location = new Point(107, 286);
            button2.Name = "button2";
            button2.Size = new Size(166, 42);
            button2.TabIndex = 21;
            button2.Text = "Ajouter la fct.";
            button2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1174, 529);
            Controls.Add(button2);
            Controls.Add(labelC);
            Controls.Add(textBoxC);
            Controls.Add(labelB);
            Controls.Add(textBoxB);
            Controls.Add(label1);
            Controls.Add(textBoxK);
            Controls.Add(labelHB);
            Controls.Add(textBoxHB);
            Controls.Add(comboBoxCouleur);
            Controls.Add(textBoxA);
            Controls.Add(labelA);
            Controls.Add(comboBoxMarqueurs);
            Controls.Add(labelNbFct);
            Controls.Add(textBoxXmax);
            Controls.Add(labelEt);
            Controls.Add(textBoxX0);
            Controls.Add(pictureBox1);
            Controls.Add(comboBoxFct);
            Controls.Add(labelX);
            Controls.Add(button1);
            Controls.Add(graphique);
            Name = "Form1";
            Text = "Calculatrice Graphique";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label labelX;
        private ComboBox comboBoxFct;
        private PictureBox pictureBox1;
        private TextBox textBoxX0;
        private Label labelEt;
        private TextBox textBoxXmax;
        private FormsPlot graphique;
        private Label labelNbFct;
        private ComboBox comboBoxMarqueurs;
        private Label labelA;
        private TextBox textBoxA;
        private ComboBox comboBoxCouleur;
        private TextBox textBoxHB;
        private Label labelHB;
        private TextBox textBoxK;
        private Label label1;
        private TextBox textBoxB;
        private Label labelB;
        private TextBox textBoxC;
        private Label labelC;
        private Button button2;
    }
}
