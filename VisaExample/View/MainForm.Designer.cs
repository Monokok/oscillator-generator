using System.Windows.Forms;

namespace OscGeneratorProject
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.m_lbFind = new System.Windows.Forms.ListBox();
            this.m_btnFind = new System.Windows.Forms.Button();
            this.m_tbIdentify = new System.Windows.Forms.TextBox();
            this.btnStartSinGeneration = new System.Windows.Forms.Button();
            this.btnStopSinGeneration = new System.Windows.Forms.Button();
            this.tbFreq = new System.Windows.Forms.TextBox();
            this.tbAmp = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnMeasureFreq = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.labelFreqValue = new System.Windows.Forms.Label();
            this.btnPeakMeasure = new System.Windows.Forms.Button();
            this.labelPeakValue = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnCancelMeasurements = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnStartTests = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // m_lbFind
            // 
            this.m_lbFind.FormattingEnabled = true;
            this.m_lbFind.ItemHeight = 16;
            this.m_lbFind.Location = new System.Drawing.Point(16, 15);
            this.m_lbFind.Margin = new System.Windows.Forms.Padding(4);
            this.m_lbFind.Name = "m_lbFind";
            this.m_lbFind.Size = new System.Drawing.Size(636, 52);
            this.m_lbFind.TabIndex = 3;
            this.m_lbFind.SelectedIndexChanged += new System.EventHandler(this.m_lbFind_SelectedIndexChanged);
            // 
            // m_btnFind
            // 
            this.m_btnFind.Location = new System.Drawing.Point(661, 15);
            this.m_btnFind.Margin = new System.Windows.Forms.Padding(4);
            this.m_btnFind.Name = "m_btnFind";
            this.m_btnFind.Size = new System.Drawing.Size(100, 55);
            this.m_btnFind.TabIndex = 4;
            this.m_btnFind.Text = "Find Devices";
            this.m_btnFind.UseVisualStyleBackColor = true;
            this.m_btnFind.Click += new System.EventHandler(this.m_btnFind_Click);
            // 
            // m_tbIdentify
            // 
            this.m_tbIdentify.Location = new System.Drawing.Point(16, 78);
            this.m_tbIdentify.Margin = new System.Windows.Forms.Padding(4);
            this.m_tbIdentify.Name = "m_tbIdentify";
            this.m_tbIdentify.ReadOnly = true;
            this.m_tbIdentify.Size = new System.Drawing.Size(743, 22);
            this.m_tbIdentify.TabIndex = 5;
            // 
            // btnStartSinGeneration
            // 
            this.btnStartSinGeneration.Location = new System.Drawing.Point(575, 112);
            this.btnStartSinGeneration.Name = "btnStartSinGeneration";
            this.btnStartSinGeneration.Size = new System.Drawing.Size(184, 50);
            this.btnStartSinGeneration.TabIndex = 12;
            this.btnStartSinGeneration.Text = "Запуск генерации сигнала синусоиды CH1";
            this.btnStartSinGeneration.UseVisualStyleBackColor = true;
            this.btnStartSinGeneration.Click += new System.EventHandler(this.btnStartSinGeneration_Click);
            // 
            // btnStopSinGeneration
            // 
            this.btnStopSinGeneration.Location = new System.Drawing.Point(575, 206);
            this.btnStopSinGeneration.Name = "btnStopSinGeneration";
            this.btnStopSinGeneration.Size = new System.Drawing.Size(184, 50);
            this.btnStopSinGeneration.TabIndex = 13;
            this.btnStopSinGeneration.Text = "Остановка генерации Sin CH1";
            this.btnStopSinGeneration.UseVisualStyleBackColor = true;
            this.btnStopSinGeneration.Click += new System.EventHandler(this.btnStopSinGeneration_Click);
            // 
            // tbFreq
            // 
            this.tbFreq.Location = new System.Drawing.Point(451, 126);
            this.tbFreq.Name = "tbFreq";
            this.tbFreq.Size = new System.Drawing.Size(100, 22);
            this.tbFreq.TabIndex = 14;
            // 
            // tbAmp
            // 
            this.tbAmp.Location = new System.Drawing.Point(451, 220);
            this.tbAmp.Name = "tbAmp";
            this.tbAmp.Size = new System.Drawing.Size(100, 22);
            this.tbAmp.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(448, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 16);
            this.label1.TabIndex = 16;
            this.label1.Text = "Частота (Гц):";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(451, 198);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 16);
            this.label2.TabIndex = 17;
            this.label2.Text = "Амплитуда:";
            // 
            // btnMeasureFreq
            // 
            this.btnMeasureFreq.Location = new System.Drawing.Point(16, 112);
            this.btnMeasureFreq.Name = "btnMeasureFreq";
            this.btnMeasureFreq.Size = new System.Drawing.Size(184, 50);
            this.btnMeasureFreq.TabIndex = 18;
            this.btnMeasureFreq.Text = "Измерить значение частоты CH1";
            this.btnMeasureFreq.UseVisualStyleBackColor = true;
            this.btnMeasureFreq.Click += new System.EventHandler(this.btnMeasureFreq_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(220, 112);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 16);
            this.label3.TabIndex = 19;
            this.label3.Text = "Частота (Гц):";
            // 
            // labelFreqValue
            // 
            this.labelFreqValue.AutoSize = true;
            this.labelFreqValue.Location = new System.Drawing.Point(223, 141);
            this.labelFreqValue.Name = "labelFreqValue";
            this.labelFreqValue.Size = new System.Drawing.Size(14, 16);
            this.labelFreqValue.TabIndex = 20;
            this.labelFreqValue.Text = "0";
            // 
            // btnPeakMeasure
            // 
            this.btnPeakMeasure.Location = new System.Drawing.Point(16, 206);
            this.btnPeakMeasure.Name = "btnPeakMeasure";
            this.btnPeakMeasure.Size = new System.Drawing.Size(184, 50);
            this.btnPeakMeasure.TabIndex = 21;
            this.btnPeakMeasure.Text = "Измерить значение размаха CH2";
            this.btnPeakMeasure.UseVisualStyleBackColor = true;
            this.btnPeakMeasure.Click += new System.EventHandler(this.btnPeakMeasure_Click);
            // 
            // labelPeakValue
            // 
            this.labelPeakValue.AutoSize = true;
            this.labelPeakValue.Location = new System.Drawing.Point(226, 221);
            this.labelPeakValue.Name = "labelPeakValue";
            this.labelPeakValue.Size = new System.Drawing.Size(14, 16);
            this.labelPeakValue.TabIndex = 23;
            this.labelPeakValue.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(223, 192);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 16);
            this.label5.TabIndex = 22;
            this.label5.Text = "Размах (V):";
            // 
            // btnCancelMeasurements
            // 
            this.btnCancelMeasurements.Location = new System.Drawing.Point(16, 282);
            this.btnCancelMeasurements.Name = "btnCancelMeasurements";
            this.btnCancelMeasurements.Size = new System.Drawing.Size(184, 50);
            this.btnCancelMeasurements.TabIndex = 24;
            this.btnCancelMeasurements.Text = "Остановить все активные измерения CH1";
            this.btnCancelMeasurements.UseVisualStyleBackColor = true;
            this.btnCancelMeasurements.Click += new System.EventHandler(this.btnCancelMeasurements_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(223, 282);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(184, 50);
            this.button1.TabIndex = 25;
            this.button1.Text = "Возобновить";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnResumeMeasurements_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(575, 282);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(184, 50);
            this.button2.TabIndex = 26;
            this.button2.Text = ":SYST:LOC";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.btnSysLoc_Click);
            // 
            // btnStartTests
            // 
            this.btnStartTests.Location = new System.Drawing.Point(16, 357);
            this.btnStartTests.Name = "btnStartTests";
            this.btnStartTests.Size = new System.Drawing.Size(184, 50);
            this.btnStartTests.TabIndex = 27;
            this.btnStartTests.Text = "Запуск ряда тестовых сигналов";
            this.btnStartTests.UseVisualStyleBackColor = true;
            this.btnStartTests.Click += new System.EventHandler(this.btnStartTests_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(777, 554);
            this.Controls.Add(this.btnStartTests);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnCancelMeasurements);
            this.Controls.Add(this.labelPeakValue);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnPeakMeasure);
            this.Controls.Add(this.labelFreqValue);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnMeasureFreq);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbAmp);
            this.Controls.Add(this.tbFreq);
            this.Controls.Add(this.btnStopSinGeneration);
            this.Controls.Add(this.btnStartSinGeneration);
            this.Controls.Add(this.m_tbIdentify);
            this.Controls.Add(this.m_btnFind);
            this.Controls.Add(this.m_lbFind);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.ListBox m_lbFind;
        private System.Windows.Forms.Button m_btnFind;
        public System.Windows.Forms.TextBox m_tbIdentify;
        private System.Windows.Forms.Button btnStartSinGeneration;
        private System.Windows.Forms.Button btnStopSinGeneration;
        private TextBox tbFreq;
        private TextBox tbAmp;
        private Label label2;
        private Label label1;
        private Label labelFreqValue;
        private Label label3;
        private Button btnMeasureFreq;
        private Button btnPeakMeasure;
        private Label labelPeakValue;
        private Label label5;
        private Button btnCancelMeasurements;
        private Button button1;
        private Button button2;
        private Button btnStartTests;
    }
}

