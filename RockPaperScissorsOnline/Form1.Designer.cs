namespace RockPaperScissorsOnline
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
            groupBox1 = new GroupBox();
            result = new Label();
            scissors = new Button();
            paper = new Button();
            rock = new Button();
            groupBox2 = new GroupBox();
            connect = new Button();
            addres = new TextBox();
            nick = new TextBox();
            groupBox3 = new GroupBox();
            players = new Label();
            logger = new ListBox();
            host = new Button();
            groupBox4 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(result);
            groupBox1.Controls.Add(scissors);
            groupBox1.Controls.Add(paper);
            groupBox1.Controls.Add(rock);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(455, 176);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Действие";
            // 
            // result
            // 
            result.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            result.Location = new Point(6, 106);
            result.Name = "result";
            result.Size = new Size(443, 67);
            result.TabIndex = 3;
            result.Text = "Провидите первый раунд";
            result.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // scissors
            // 
            scissors.Enabled = false;
            scissors.Location = new Point(6, 80);
            scissors.Name = "scissors";
            scissors.Size = new Size(443, 23);
            scissors.TabIndex = 2;
            scissors.Text = "Ножницы";
            scissors.UseVisualStyleBackColor = true;
            scissors.Click += OnAction;
            // 
            // paper
            // 
            paper.Enabled = false;
            paper.Location = new Point(6, 51);
            paper.Name = "paper";
            paper.Size = new Size(443, 23);
            paper.TabIndex = 1;
            paper.Text = "Бумага";
            paper.UseVisualStyleBackColor = true;
            paper.Click += OnAction;
            // 
            // rock
            // 
            rock.Enabled = false;
            rock.Location = new Point(6, 22);
            rock.Name = "rock";
            rock.Size = new Size(443, 23);
            rock.TabIndex = 0;
            rock.Text = "Камень";
            rock.UseVisualStyleBackColor = true;
            rock.Click += OnAction;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(connect);
            groupBox2.Controls.Add(addres);
            groupBox2.Controls.Add(nick);
            groupBox2.Location = new Point(473, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(440, 176);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Подключение";
            // 
            // connect
            // 
            connect.Location = new Point(6, 80);
            connect.Name = "connect";
            connect.Size = new Size(428, 23);
            connect.TabIndex = 2;
            connect.Text = "Подключится";
            connect.UseVisualStyleBackColor = true;
            connect.Click += OnConnect;
            // 
            // addres
            // 
            addres.Location = new Point(6, 51);
            addres.Name = "addres";
            addres.PlaceholderText = "IP:PORT";
            addres.Size = new Size(428, 23);
            addres.TabIndex = 1;
            // 
            // nick
            // 
            nick.Location = new Point(6, 22);
            nick.Name = "nick";
            nick.PlaceholderText = "Nickname";
            nick.Size = new Size(428, 23);
            nick.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(players);
            groupBox3.Controls.Add(logger);
            groupBox3.Controls.Add(host);
            groupBox3.Location = new Point(12, 194);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(901, 361);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Хост";
            // 
            // players
            // 
            players.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            players.Location = new Point(6, 19);
            players.Name = "players";
            players.Size = new Size(889, 45);
            players.TabIndex = 2;
            players.Text = "Подключитесь к игре";
            players.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // logger
            // 
            logger.FormattingEnabled = true;
            logger.Location = new Point(6, 105);
            logger.Name = "logger";
            logger.ScrollAlwaysVisible = true;
            logger.Size = new Size(889, 244);
            logger.TabIndex = 1;
            logger.Visible = false;
            // 
            // host
            // 
            host.Location = new Point(6, 67);
            host.Name = "host";
            host.Size = new Size(889, 32);
            host.TabIndex = 0;
            host.Text = "Хост";
            host.UseVisualStyleBackColor = true;
            host.Click += OnHost;
            // 
            // groupBox4
            // 
            groupBox4.Location = new Point(919, 12);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(403, 543);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Чатерсы";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1334, 567);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Камень, ножницы, бумага";
            FormClosing += OnClose;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button connect;
        private TextBox addres;
        private TextBox nick;
        private GroupBox groupBox3;
        private Button scissors;
        private Button paper;
        private Button rock;
        private ListBox logger;
        private Button host;
        private Label players;
        private Label result;
        private GroupBox groupBox4;
    }
}
