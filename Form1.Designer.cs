namespace PublicTransport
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
            load = new Button();
            ConsoleF = new TextBox();
            formTime = new Label();
            label3 = new Label();
            period = new TextBox();
            capacity = new TextBox();
            LineComboBox = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            passengersAdd = new Button();
            label6 = new Label();
            passengersToAdd = new TextBox();
            runStepsButton = new Button();
            steps = new TextBox();
            label1 = new Label();
            lineChangeConfirm = new Button();
            stationComboBox = new ComboBox();
            label7 = new Label();
            formTimeLabel = new Label();
            from = new TextBox();
            label9 = new Label();
            label10 = new Label();
            fromAdd = new Button();
            logFolder = new Button();
            label11 = new Label();
            label12 = new Label();
            to = new TextBox();
            toAdd = new Button();
            SuspendLayout();
            // 
            // load
            // 
            load.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            load.Location = new Point(682, 71);
            load.Name = "load";
            load.Size = new Size(399, 42);
            load.TabIndex = 1;
            load.Text = "load model from folder";
            load.UseVisualStyleBackColor = true;
            load.Click += chooseDataFolder;
            // 
            // ConsoleF
            // 
            ConsoleF.Location = new Point(12, 12);
            ConsoleF.Multiline = true;
            ConsoleF.Name = "ConsoleF";
            ConsoleF.Size = new Size(664, 625);
            ConsoleF.TabIndex = 2;
            // 
            // formTime
            // 
            formTime.AutoSize = true;
            formTime.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            formTime.Location = new Point(798, 31);
            formTime.Name = "formTime";
            formTime.Size = new Size(70, 37);
            formTime.TabIndex = 4;
            formTime.Text = "time";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(682, 325);
            label3.Name = "label3";
            label3.Size = new Size(70, 28);
            label3.TabIndex = 6;
            label3.Text = "period";
            // 
            // period
            // 
            period.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            period.Location = new Point(796, 322);
            period.Name = "period";
            period.Size = new Size(166, 34);
            period.TabIndex = 8;
            // 
            // capacity
            // 
            capacity.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            capacity.Location = new Point(796, 362);
            capacity.Name = "capacity";
            capacity.Size = new Size(166, 34);
            capacity.TabIndex = 9;
            // 
            // LineComboBox
            // 
            LineComboBox.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            LineComboBox.FormattingEnabled = true;
            LineComboBox.Location = new Point(796, 280);
            LineComboBox.Name = "LineComboBox";
            LineComboBox.Size = new Size(166, 36);
            LineComboBox.TabIndex = 10;
            LineComboBox.SelectedIndexChanged += lineSelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(682, 365);
            label4.Name = "label4";
            label4.Size = new Size(84, 28);
            label4.TabIndex = 11;
            label4.Text = "capacity";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(682, 283);
            label5.Name = "label5";
            label5.Size = new Size(43, 28);
            label5.TabIndex = 12;
            label5.Text = "line";
            // 
            // passengersAdd
            // 
            passengersAdd.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            passengersAdd.Location = new Point(968, 239);
            passengersAdd.Name = "passengersAdd";
            passengersAdd.Size = new Size(113, 34);
            passengersAdd.TabIndex = 13;
            passengersAdd.Text = "add";
            passengersAdd.UseVisualStyleBackColor = true;
            passengersAdd.Click += addPersonsAcrossAllStations;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(682, 245);
            label6.Name = "label6";
            label6.Size = new Size(108, 28);
            label6.TabIndex = 14;
            label6.Text = "passengers";
            // 
            // passengersToAdd
            // 
            passengersToAdd.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            passengersToAdd.Location = new Point(798, 239);
            passengersToAdd.Name = "passengersToAdd";
            passengersToAdd.Size = new Size(166, 34);
            passengersToAdd.TabIndex = 15;
            passengersToAdd.Text = "10000";
            // 
            // runStepsButton
            // 
            runStepsButton.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            runStepsButton.Location = new Point(968, 595);
            runStepsButton.Name = "runStepsButton";
            runStepsButton.Size = new Size(113, 42);
            runStepsButton.TabIndex = 16;
            runStepsButton.Text = "run";
            runStepsButton.UseVisualStyleBackColor = true;
            runStepsButton.Click += runSteps;
            // 
            // steps
            // 
            steps.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            steps.Location = new Point(794, 599);
            steps.Name = "steps";
            steps.Size = new Size(166, 34);
            steps.TabIndex = 19;
            steps.Text = "10";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(682, 602);
            label1.Name = "label1";
            label1.Size = new Size(57, 28);
            label1.TabIndex = 20;
            label1.Text = "steps";
            // 
            // lineChangeConfirm
            // 
            lineChangeConfirm.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            lineChangeConfirm.Location = new Point(968, 322);
            lineChangeConfirm.Name = "lineChangeConfirm";
            lineChangeConfirm.Size = new Size(113, 74);
            lineChangeConfirm.TabIndex = 21;
            lineChangeConfirm.Text = "confirm";
            lineChangeConfirm.UseVisualStyleBackColor = true;
            lineChangeConfirm.Click += changeLineParameters;
            // 
            // stationComboBox
            // 
            stationComboBox.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            stationComboBox.FormattingEnabled = true;
            stationComboBox.Location = new Point(796, 402);
            stationComboBox.Name = "stationComboBox";
            stationComboBox.Size = new Size(166, 36);
            stationComboBox.TabIndex = 22;
            stationComboBox.SelectedIndexChanged += stationSelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(682, 405);
            label7.Name = "label7";
            label7.Size = new Size(72, 28);
            label7.TabIndex = 23;
            label7.Text = "station";
            // 
            // formTimeLabel
            // 
            formTimeLabel.AutoSize = true;
            formTimeLabel.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            formTimeLabel.Location = new Point(682, 40);
            formTimeLabel.Name = "formTimeLabel";
            formTimeLabel.Size = new Size(55, 28);
            formTimeLabel.TabIndex = 24;
            formTimeLabel.Text = "time:";
            // 
            // from
            // 
            from.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            from.Location = new Point(794, 479);
            from.Name = "from";
            from.Size = new Size(168, 34);
            from.TabIndex = 25;
            from.Text = "100";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(682, 447);
            label9.Name = "label9";
            label9.Size = new Size(76, 28);
            label9.TabIndex = 26;
            label9.Text = "waiting";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label10.Location = new Point(794, 447);
            label10.Name = "label10";
            label10.Size = new Size(228, 28);
            label10.TabIndex = 27;
            label10.Text = "passengers at the station";
            // 
            // fromAdd
            // 
            fromAdd.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            fromAdd.Location = new Point(968, 479);
            fromAdd.Name = "fromAdd";
            fromAdd.Size = new Size(113, 34);
            fromAdd.TabIndex = 28;
            fromAdd.Text = "add";
            fromAdd.UseVisualStyleBackColor = true;
            fromAdd.Click += toStationAdd;
            // 
            // logFolder
            // 
            logFolder.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            logFolder.Location = new Point(682, 119);
            logFolder.Name = "logFolder";
            logFolder.Size = new Size(399, 42);
            logFolder.TabIndex = 29;
            logFolder.Text = "choose log folder";
            logFolder.UseVisualStyleBackColor = true;
            logFolder.Click += chooseLogFolder;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label11.Location = new Point(682, 482);
            label11.Name = "label11";
            label11.Size = new Size(54, 28);
            label11.TabIndex = 30;
            label11.Text = "from";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label12.Location = new Point(682, 522);
            label12.Name = "label12";
            label12.Size = new Size(31, 28);
            label12.TabIndex = 31;
            label12.Text = "to";
            // 
            // to
            // 
            to.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            to.Location = new Point(794, 519);
            to.Name = "to";
            to.Size = new Size(168, 34);
            to.TabIndex = 32;
            to.Text = "100";
            // 
            // toAdd
            // 
            toAdd.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            toAdd.Location = new Point(968, 519);
            toAdd.Name = "toAdd";
            toAdd.Size = new Size(113, 34);
            toAdd.TabIndex = 33;
            toAdd.Text = "add";
            toAdd.UseVisualStyleBackColor = true;
            toAdd.Click += fromStationAdd;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1093, 646);
            Controls.Add(toAdd);
            Controls.Add(to);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(logFolder);
            Controls.Add(fromAdd);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(from);
            Controls.Add(formTimeLabel);
            Controls.Add(label7);
            Controls.Add(stationComboBox);
            Controls.Add(lineChangeConfirm);
            Controls.Add(label1);
            Controls.Add(steps);
            Controls.Add(runStepsButton);
            Controls.Add(passengersToAdd);
            Controls.Add(label6);
            Controls.Add(passengersAdd);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(LineComboBox);
            Controls.Add(capacity);
            Controls.Add(period);
            Controls.Add(label3);
            Controls.Add(formTime);
            Controls.Add(ConsoleF);
            Controls.Add(load);
            Name = "Form1";
            Text = "Form1";
            Load += form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button load;
        private TextBox ConsoleF;
        private Label formTime;
        private Label label3;
        private TextBox period;
        private TextBox capacity;
        private ComboBox LineComboBox;
        private Label label4;
        private Label label5;
        private Button passengersAdd;
        private Label label6;
        private TextBox passengersToAdd;
        private Button runStepsButton;
        private TextBox steps;
        private Label label1;
        private Button lineChangeConfirm;
        private ComboBox stationComboBox;
        private Label label7;
        private Label formTimeLabel;
        private TextBox from;
        private Label label9;
        private Label label10;
        private Button fromAdd;
        private Button logFolder;
        private Label label11;
        private Label label12;
        private TextBox to;
        private Button toAdd;
    }
}