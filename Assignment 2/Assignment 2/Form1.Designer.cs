namespace Assignment_2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            menuStrip1 = new MenuStrip();
            startGameToolStripMenuItem = new ToolStripMenuItem();
            drawCardTestToolStripMenuItem = new ToolStripMenuItem();
            PlayerCards = new ListBox();
            listBoxDeck = new ListBox();
            EnemyCards = new ListBox();
            PlayerProduction = new ListBox();
            EnemyProduction = new ListBox();
            buttonPlayCard = new Button();
            AuctionCards = new ListBox();
            CardsInPlay = new ListBox();
            Player1ChiefMechanic = new Label();
            AIChiefMechanic = new Label();
            buttonAddProduction = new Button();
            Auction = new Label();
            Production = new Label();
            radioButtonNut = new RadioButton();
            radioButtonCog = new RadioButton();
            radioButtonBolt = new RadioButton();
            radioButtonOil = new RadioButton();
            buttonEndProduction = new Button();
            buttonConfirmResource = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            MaterialsProduction = new ListBox();
            label8 = new Label();
            MaterialsAIProduction = new ListBox();
            label9 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { startGameToolStripMenuItem, drawCardTestToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 3, 0, 3);
            menuStrip1.Size = new Size(1847, 30);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // startGameToolStripMenuItem
            // 
            startGameToolStripMenuItem.Name = "startGameToolStripMenuItem";
            startGameToolStripMenuItem.Size = new Size(97, 24);
            startGameToolStripMenuItem.Text = "Start Game";
            startGameToolStripMenuItem.Click += startGameToolStripMenuItem_Click;
            // 
            // drawCardTestToolStripMenuItem
            // 
            drawCardTestToolStripMenuItem.Name = "drawCardTestToolStripMenuItem";
            drawCardTestToolStripMenuItem.Size = new Size(123, 24);
            drawCardTestToolStripMenuItem.Text = "Draw Card Test";
            // 
            // PlayerCards
            // 
            PlayerCards.Font = new Font("Consolas", 9F);
            PlayerCards.FormattingEnabled = true;
            PlayerCards.ItemHeight = 18;
            PlayerCards.Location = new Point(27, 69);
            PlayerCards.Margin = new Padding(3, 4, 3, 4);
            PlayerCards.Name = "PlayerCards";
            PlayerCards.Size = new Size(598, 364);
            PlayerCards.TabIndex = 2;
            PlayerCards.SelectedIndexChanged += PlayerCards_SelectedIndexChanged;
            // 
            // listBoxDeck
            // 
            listBoxDeck.Font = new Font("Consolas", 9F);
            listBoxDeck.FormattingEnabled = true;
            listBoxDeck.ItemHeight = 18;
            listBoxDeck.Location = new Point(635, 615);
            listBoxDeck.Margin = new Padding(3, 4, 3, 4);
            listBoxDeck.Name = "listBoxDeck";
            listBoxDeck.Size = new Size(598, 436);
            listBoxDeck.TabIndex = 3;
            // 
            // EnemyCards
            // 
            EnemyCards.Font = new Font("Consolas", 9F);
            EnemyCards.FormattingEnabled = true;
            EnemyCards.ItemHeight = 18;
            EnemyCards.Location = new Point(1239, 69);
            EnemyCards.Margin = new Padding(3, 4, 3, 4);
            EnemyCards.Name = "EnemyCards";
            EnemyCards.Size = new Size(598, 472);
            EnemyCards.TabIndex = 4;
            // 
            // PlayerProduction
            // 
            PlayerProduction.Font = new Font("Consolas", 9F);
            PlayerProduction.FormattingEnabled = true;
            PlayerProduction.ItemHeight = 18;
            PlayerProduction.Location = new Point(27, 615);
            PlayerProduction.Margin = new Padding(3, 4, 3, 4);
            PlayerProduction.Name = "PlayerProduction";
            PlayerProduction.Size = new Size(598, 256);
            PlayerProduction.TabIndex = 5;
            PlayerProduction.SelectedIndexChanged += PlayerProduction_SelectedIndexChanged;
            // 
            // EnemyProduction
            // 
            EnemyProduction.Font = new Font("Consolas", 9F);
            EnemyProduction.FormattingEnabled = true;
            EnemyProduction.ItemHeight = 18;
            EnemyProduction.Location = new Point(1239, 615);
            EnemyProduction.Margin = new Padding(3, 4, 3, 4);
            EnemyProduction.Name = "EnemyProduction";
            EnemyProduction.Size = new Size(598, 256);
            EnemyProduction.TabIndex = 6;
            EnemyProduction.SelectedIndexChanged += EnemyProduction_SelectedIndexChanged;
            // 
            // buttonPlayCard
            // 
            buttonPlayCard.Location = new Point(27, 454);
            buttonPlayCard.Margin = new Padding(3, 4, 3, 4);
            buttonPlayCard.Name = "buttonPlayCard";
            buttonPlayCard.Size = new Size(154, 48);
            buttonPlayCard.TabIndex = 7;
            buttonPlayCard.Text = "Play Card";
            buttonPlayCard.UseVisualStyleBackColor = true;
            buttonPlayCard.Click += buttonPlayCard_Click;
            // 
            // AuctionCards
            // 
            AuctionCards.Font = new Font("Consolas", 9F);
            AuctionCards.FormattingEnabled = true;
            AuctionCards.ItemHeight = 18;
            AuctionCards.Location = new Point(635, 69);
            AuctionCards.Margin = new Padding(3, 4, 3, 4);
            AuctionCards.Name = "AuctionCards";
            AuctionCards.Size = new Size(598, 238);
            AuctionCards.TabIndex = 8;
            // 
            // CardsInPlay
            // 
            CardsInPlay.Font = new Font("Consolas", 9F);
            CardsInPlay.FormattingEnabled = true;
            CardsInPlay.ItemHeight = 18;
            CardsInPlay.Location = new Point(633, 424);
            CardsInPlay.Margin = new Padding(3, 4, 3, 4);
            CardsInPlay.Name = "CardsInPlay";
            CardsInPlay.Size = new Size(598, 148);
            CardsInPlay.TabIndex = 9;
            // 
            // Player1ChiefMechanic
            // 
            Player1ChiefMechanic.AutoSize = true;
            Player1ChiefMechanic.Font = new Font("Segoe UI", 15F);
            Player1ChiefMechanic.Location = new Point(441, 545);
            Player1ChiefMechanic.Name = "Player1ChiefMechanic";
            Player1ChiefMechanic.Size = new Size(184, 35);
            Player1ChiefMechanic.TabIndex = 10;
            Player1ChiefMechanic.Text = "Chief Mechanic";
            // 
            // AIChiefMechanic
            // 
            AIChiefMechanic.AutoSize = true;
            AIChiefMechanic.Font = new Font("Segoe UI", 15F);
            AIChiefMechanic.Location = new Point(1239, 545);
            AIChiefMechanic.Name = "AIChiefMechanic";
            AIChiefMechanic.Size = new Size(184, 35);
            AIChiefMechanic.TabIndex = 11;
            AIChiefMechanic.Text = "Chief Mechanic";
            AIChiefMechanic.Visible = false;
            // 
            // buttonAddProduction
            // 
            buttonAddProduction.Location = new Point(27, 454);
            buttonAddProduction.Margin = new Padding(3, 4, 3, 4);
            buttonAddProduction.Name = "buttonAddProduction";
            buttonAddProduction.Size = new Size(154, 55);
            buttonAddProduction.TabIndex = 12;
            buttonAddProduction.Text = "Add Card To Production Unit";
            buttonAddProduction.UseVisualStyleBackColor = true;
            buttonAddProduction.Click += buttonAddProduction_Click;
            // 
            // Auction
            // 
            Auction.AutoSize = true;
            Auction.Font = new Font("Segoe UI", 15F);
            Auction.Location = new Point(699, 336);
            Auction.Name = "Auction";
            Auction.Size = new Size(179, 35);
            Auction.TabIndex = 13;
            Auction.Text = "Auction Round";
            // 
            // Production
            // 
            Production.AutoSize = true;
            Production.Font = new Font("Segoe UI", 15F);
            Production.Location = new Point(976, 336);
            Production.Name = "Production";
            Production.Size = new Size(216, 35);
            Production.TabIndex = 14;
            Production.Text = "Production Round";
            // 
            // radioButtonNut
            // 
            radioButtonNut.AutoSize = true;
            radioButtonNut.Location = new Point(27, 517);
            radioButtonNut.Margin = new Padding(3, 4, 3, 4);
            radioButtonNut.Name = "radioButtonNut";
            radioButtonNut.Size = new Size(54, 24);
            radioButtonNut.TabIndex = 15;
            radioButtonNut.TabStop = true;
            radioButtonNut.Text = "Nut";
            radioButtonNut.UseVisualStyleBackColor = true;
            radioButtonNut.Visible = false;
            // 
            // radioButtonCog
            // 
            radioButtonCog.AutoSize = true;
            radioButtonCog.Location = new Point(27, 550);
            radioButtonCog.Margin = new Padding(3, 4, 3, 4);
            radioButtonCog.Name = "radioButtonCog";
            radioButtonCog.Size = new Size(57, 24);
            radioButtonCog.TabIndex = 16;
            radioButtonCog.TabStop = true;
            radioButtonCog.Text = "Cog";
            radioButtonCog.UseVisualStyleBackColor = true;
            radioButtonCog.Visible = false;
            // 
            // radioButtonBolt
            // 
            radioButtonBolt.AutoSize = true;
            radioButtonBolt.Location = new Point(86, 517);
            radioButtonBolt.Margin = new Padding(3, 4, 3, 4);
            radioButtonBolt.Name = "radioButtonBolt";
            radioButtonBolt.Size = new Size(57, 24);
            radioButtonBolt.TabIndex = 17;
            radioButtonBolt.TabStop = true;
            radioButtonBolt.Text = "Bolt";
            radioButtonBolt.UseVisualStyleBackColor = true;
            radioButtonBolt.Visible = false;
            // 
            // radioButtonOil
            // 
            radioButtonOil.AutoSize = true;
            radioButtonOil.Location = new Point(88, 550);
            radioButtonOil.Margin = new Padding(3, 4, 3, 4);
            radioButtonOil.Name = "radioButtonOil";
            radioButtonOil.Size = new Size(49, 24);
            radioButtonOil.TabIndex = 18;
            radioButtonOil.TabStop = true;
            radioButtonOil.Text = "Oil";
            radioButtonOil.UseVisualStyleBackColor = true;
            radioButtonOil.Visible = false;
            // 
            // buttonEndProduction
            // 
            buttonEndProduction.Location = new Point(189, 454);
            buttonEndProduction.Margin = new Padding(3, 4, 3, 4);
            buttonEndProduction.Name = "buttonEndProduction";
            buttonEndProduction.Size = new Size(154, 48);
            buttonEndProduction.TabIndex = 19;
            buttonEndProduction.Text = "End Production Round";
            buttonEndProduction.UseVisualStyleBackColor = true;
            buttonEndProduction.Visible = false;
            buttonEndProduction.Click += buttonEndProduction_Click;
            // 
            // buttonConfirmResource
            // 
            buttonConfirmResource.Location = new Point(27, 450);
            buttonConfirmResource.Name = "buttonConfirmResource";
            buttonConfirmResource.Size = new Size(154, 60);
            buttonConfirmResource.TabIndex = 20;
            buttonConfirmResource.Text = "Confirm Resource";
            buttonConfirmResource.UseVisualStyleBackColor = true;
            buttonConfirmResource.Visible = false;
            buttonConfirmResource.Click += buttonConfirmResource_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(864, 40);
            label1.Name = "label1";
            label1.Size = new Size(130, 25);
            label1.TabIndex = 21;
            label1.Text = "Auction Cards";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(27, 40);
            label2.Name = "label2";
            label2.Size = new Size(103, 25);
            label2.TabIndex = 22;
            label2.Text = "Your Cards";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(1679, 40);
            label3.Name = "label3";
            label3.Size = new Size(158, 25);
            label3.TabIndex = 23;
            label3.Text = "Opponents Cards";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(864, 393);
            label4.Name = "label4";
            label4.Size = new Size(126, 25);
            label4.TabIndex = 24;
            label4.Text = "Bidding Table";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F);
            label5.Location = new Point(883, 583);
            label5.Name = "label5";
            label5.Size = new Size(88, 25);
            label5.TabIndex = 25;
            label5.Text = "Full Deck";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.Location = new Point(27, 584);
            label6.Name = "label6";
            label6.Size = new Size(196, 25);
            label6.TabIndex = 26;
            label6.Text = "Your Production Units";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F);
            label7.Location = new Point(1621, 586);
            label7.Name = "label7";
            label7.Size = new Size(214, 25);
            label7.TabIndex = 27;
            label7.Text = "Enemy Production Units";
            // 
            // MaterialsProduction
            // 
            MaterialsProduction.Font = new Font("Consolas", 9F);
            MaterialsProduction.FormattingEnabled = true;
            MaterialsProduction.ItemHeight = 18;
            MaterialsProduction.Location = new Point(27, 915);
            MaterialsProduction.Margin = new Padding(3, 4, 3, 4);
            MaterialsProduction.Name = "MaterialsProduction";
            MaterialsProduction.Size = new Size(598, 130);
            MaterialsProduction.TabIndex = 28;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F);
            label8.Location = new Point(27, 886);
            label8.Name = "label8";
            label8.Size = new Size(326, 25);
            label8.TabIndex = 29;
            label8.Text = "Materials of Selected Production Unit";
            // 
            // MaterialsAIProduction
            // 
            MaterialsAIProduction.Font = new Font("Consolas", 9F);
            MaterialsAIProduction.FormattingEnabled = true;
            MaterialsAIProduction.ItemHeight = 18;
            MaterialsAIProduction.Location = new Point(1239, 915);
            MaterialsAIProduction.Margin = new Padding(3, 4, 3, 4);
            MaterialsAIProduction.Name = "MaterialsAIProduction";
            MaterialsAIProduction.Size = new Size(598, 130);
            MaterialsAIProduction.TabIndex = 30;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11F);
            label9.Location = new Point(1481, 886);
            label9.Name = "label9";
            label9.Size = new Size(356, 25);
            label9.TabIndex = 31;
            label9.Text = "Materials of AI Selected Production Units";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1847, 1055);
            Controls.Add(label9);
            Controls.Add(MaterialsAIProduction);
            Controls.Add(label8);
            Controls.Add(MaterialsProduction);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonConfirmResource);
            Controls.Add(buttonEndProduction);
            Controls.Add(radioButtonOil);
            Controls.Add(radioButtonBolt);
            Controls.Add(radioButtonCog);
            Controls.Add(radioButtonNut);
            Controls.Add(Production);
            Controls.Add(Auction);
            Controls.Add(buttonAddProduction);
            Controls.Add(AIChiefMechanic);
            Controls.Add(Player1ChiefMechanic);
            Controls.Add(CardsInPlay);
            Controls.Add(AuctionCards);
            Controls.Add(buttonPlayCard);
            Controls.Add(EnemyProduction);
            Controls.Add(PlayerProduction);
            Controls.Add(EnemyCards);
            Controls.Add(listBoxDeck);
            Controls.Add(PlayerCards);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem startGameToolStripMenuItem;
        private ToolStripMenuItem drawCardTestToolStripMenuItem;
        private ListBox PlayerCards;
        private ListBox listBoxDeck;
        private ListBox EnemyCards;
        private ListBox PlayerProduction;
        private ListBox EnemyProduction;
        private Button buttonPlayCard;
        private ListBox AuctionCards;
        private ListBox CardsInPlay;
        private Label Player1ChiefMechanic;
        private Label AIChiefMechanic;
        private Button buttonAddProduction;
        private Label Auction;
        private Label Production;
        private RadioButton radioButtonNut;
        private RadioButton radioButtonCog;
        private RadioButton radioButtonBolt;
        private RadioButton radioButtonOil;
        private Button buttonEndProduction;
        private Button buttonConfirmResource;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private ListBox MaterialsProduction;
        private Label label8;
        private ListBox MaterialsAIProduction;
        private Label label9;
    }
}
