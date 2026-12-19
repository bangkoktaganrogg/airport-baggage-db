namespace AirportBaggage
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.label1 = new System.Windows.Forms.Label();
            this.luggage = new System.Windows.Forms.Button();
            this.passenger = new System.Windows.Forms.Button();
            this.airport = new System.Windows.Forms.Button();
            this.info_luggage = new System.Windows.Forms.Button();
            this.function = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Showcard Gothic", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Info;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(785, 143);
            this.label1.TabIndex = 0;
            this.label1.Text = "     \r\n      Airport luggage compartment\r\n";
            // 
            // luggage
            // 
            this.luggage.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.luggage.Font = new System.Drawing.Font("Showcard Gothic", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.luggage.ForeColor = System.Drawing.SystemColors.Info;
            this.luggage.Location = new System.Drawing.Point(32, 178);
            this.luggage.Name = "luggage";
            this.luggage.Size = new System.Drawing.Size(132, 64);
            this.luggage.TabIndex = 1;
            this.luggage.Text = "luggage";
            this.luggage.UseVisualStyleBackColor = false;
            this.luggage.Click += new System.EventHandler(this.luggage_Click);
            // 
            // passenger
            // 
            this.passenger.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.passenger.Font = new System.Drawing.Font("Showcard Gothic", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passenger.ForeColor = System.Drawing.SystemColors.Info;
            this.passenger.Location = new System.Drawing.Point(221, 178);
            this.passenger.Name = "passenger";
            this.passenger.Size = new System.Drawing.Size(132, 64);
            this.passenger.TabIndex = 5;
            this.passenger.Text = "passenger";
            this.passenger.UseVisualStyleBackColor = false;
            this.passenger.Click += new System.EventHandler(this.passenger_Click);
            // 
            // airport
            // 
            this.airport.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.airport.Font = new System.Drawing.Font("Showcard Gothic", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.airport.ForeColor = System.Drawing.SystemColors.Info;
            this.airport.Location = new System.Drawing.Point(412, 178);
            this.airport.Name = "airport";
            this.airport.Size = new System.Drawing.Size(132, 64);
            this.airport.TabIndex = 6;
            this.airport.Text = "airport";
            this.airport.UseVisualStyleBackColor = false;
            this.airport.Click += new System.EventHandler(this.airport_Click);
            // 
            // info_luggage
            // 
            this.info_luggage.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.info_luggage.Font = new System.Drawing.Font("Showcard Gothic", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.info_luggage.ForeColor = System.Drawing.SystemColors.Info;
            this.info_luggage.Location = new System.Drawing.Point(602, 178);
            this.info_luggage.Name = "info_luggage";
            this.info_luggage.Size = new System.Drawing.Size(146, 70);
            this.info_luggage.TabIndex = 7;
            this.info_luggage.Text = "Info luggage";
            this.info_luggage.UseVisualStyleBackColor = false;
            this.info_luggage.Click += new System.EventHandler(this.info_luggage_Click);
            // 
            // function
            // 
            this.function.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.function.Font = new System.Drawing.Font("Showcard Gothic", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.function.ForeColor = System.Drawing.SystemColors.Info;
            this.function.Location = new System.Drawing.Point(616, 434);
            this.function.Name = "function";
            this.function.Size = new System.Drawing.Size(132, 64);
            this.function.TabIndex = 8;
            this.function.Text = "function";
            this.function.UseVisualStyleBackColor = false;
            this.function.Click += new System.EventHandler(this.function_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(785, 524);
            this.Controls.Add(this.function);
            this.Controls.Add(this.info_luggage);
            this.Controls.Add(this.airport);
            this.Controls.Add(this.passenger);
            this.Controls.Add(this.luggage);
            this.Controls.Add(this.label1);
            this.MaximumSize = new System.Drawing.Size(803, 571);
            this.MinimumSize = new System.Drawing.Size(803, 571);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button luggage;
        private System.Windows.Forms.Button passenger;
        private System.Windows.Forms.Button airport;
        private System.Windows.Forms.Button info_luggage;
        private System.Windows.Forms.Button function;
    }
}

