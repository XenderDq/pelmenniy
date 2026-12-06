using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpCommonData = new System.Windows.Forms.GroupBox();
            this.lblShiftsHint = new System.Windows.Forms.Label();
            this.lblShiftHoursUnit = new System.Windows.Forms.Label();
            this.numShiftHours = new System.Windows.Forms.NumericUpDown();
            this.lblShiftHours = new System.Windows.Forms.Label();
            this.lblDailyOutputUnit = new System.Windows.Forms.Label();
            this.numDailyOutput = new System.Windows.Forms.NumericUpDown();
            this.lblDailyOutput = new System.Windows.Forms.Label();
            this.grpDumplings = new System.Windows.Forms.GroupBox();
            this.lblDumplingMachinesResult = new System.Windows.Forms.Label();
            this.lblDumplingMachinesCaption = new System.Windows.Forms.Label();
            this.lblDumplingLineResult = new System.Windows.Forms.Label();
            this.lblDumplingLineCaption = new System.Windows.Forms.Label();
            this.lblDumplingResults = new System.Windows.Forms.Label();
            this.btnCalculateDumplings = new System.Windows.Forms.Button();
            this.lblDumplingMachineUnit = new System.Windows.Forms.Label();
            this.numDumplingMachineProductivity = new System.Windows.Forms.NumericUpDown();
            this.lblDumplingMachineProductivity = new System.Windows.Forms.Label();
            this.lblDumplingFormula = new System.Windows.Forms.Label();
            this.grpDough = new System.Windows.Forms.GroupBox();
            this.lblMixersCountResult = new System.Windows.Forms.Label();
            this.lblMixersCountCaption = new System.Windows.Forms.Label();
            this.lblDoughLineResult = new System.Windows.Forms.Label();
            this.lblDoughLineCaption = new System.Windows.Forms.Label();
            this.lblDoughResults = new System.Windows.Forms.Label();
            this.btnCalculateDough = new System.Windows.Forms.Button();
            this.lblMixerUnit = new System.Windows.Forms.Label();
            this.numMixerProductivity = new System.Windows.Forms.NumericUpDown();
            this.lblMixerProductivity = new System.Windows.Forms.Label();
            this.lblDoughShareUnit = new System.Windows.Forms.Label();
            this.numDoughShare = new System.Windows.Forms.NumericUpDown();
            this.lblDoughShare = new System.Windows.Forms.Label();
            this.lblDoughFormula = new System.Windows.Forms.Label();
            this.grpFilling = new System.Windows.Forms.GroupBox();
            this.lblCuttersCountResult = new System.Windows.Forms.Label();
            this.lblCuttersCountCaption = new System.Windows.Forms.Label();
            this.lblFillingLineResult = new System.Windows.Forms.Label();
            this.lblFillingLineCaption = new System.Windows.Forms.Label();
            this.lblFillingResults = new System.Windows.Forms.Label();
            this.btnCalculateFilling = new System.Windows.Forms.Button();
            this.lblCutterUnit = new System.Windows.Forms.Label();
            this.numCutterProductivity = new System.Windows.Forms.NumericUpDown();
            this.lblCutterProductivity = new System.Windows.Forms.Label();
            this.lblFillingShareResult = new System.Windows.Forms.Label();
            this.lblFillingShareCaption = new System.Windows.Forms.Label();
            this.lblFillingFormula = new System.Windows.Forms.Label();
            this.btnCalculateAll = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblFooter = new System.Windows.Forms.Label();
            this.grpCommonData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numShiftHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDailyOutput)).BeginInit();
            this.grpDumplings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDumplingMachineProductivity)).BeginInit();
            this.grpDough.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMixerProductivity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDoughShare)).BeginInit();
            this.grpFilling.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCutterProductivity)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(92)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 13);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(497, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Расчёт оборудования пельменного цеха";
            // 
            // grpCommonData
            // 
            this.grpCommonData.BackColor = System.Drawing.Color.White;
            this.grpCommonData.Controls.Add(this.lblShiftsHint);
            this.grpCommonData.Controls.Add(this.lblShiftHoursUnit);
            this.grpCommonData.Controls.Add(this.numShiftHours);
            this.grpCommonData.Controls.Add(this.lblShiftHours);
            this.grpCommonData.Controls.Add(this.lblDailyOutputUnit);
            this.grpCommonData.Controls.Add(this.numDailyOutput);
            this.grpCommonData.Controls.Add(this.lblDailyOutput);
            this.grpCommonData.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpCommonData.Location = new System.Drawing.Point(20, 57);
            this.grpCommonData.Name = "grpCommonData";
            this.grpCommonData.Size = new System.Drawing.Size(1010, 110);
            this.grpCommonData.TabIndex = 1;
            this.grpCommonData.TabStop = false;
            this.grpCommonData.Text = "Общие исходные данные";
            // 
            // lblShiftsHint
            // 
            this.lblShiftsHint.AutoSize = true;
            this.lblShiftsHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblShiftsHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblShiftsHint.Location = new System.Drawing.Point(20, 76);
            this.lblShiftsHint.Name = "lblShiftsHint";
            this.lblShiftsHint.Size = new System.Drawing.Size(192, 15);
            this.lblShiftsHint.TabIndex = 6;
            this.lblShiftsHint.Text = "Мини-цех работает в две смены";
            // 
            // lblShiftHoursUnit
            // 
            this.lblShiftHoursUnit.AutoSize = true;
            this.lblShiftHoursUnit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblShiftHoursUnit.Location = new System.Drawing.Point(886, 37);
            this.lblShiftHoursUnit.Name = "lblShiftHoursUnit";
            this.lblShiftHoursUnit.Size = new System.Drawing.Size(17, 19);
            this.lblShiftHoursUnit.TabIndex = 5;
            this.lblShiftHoursUnit.Text = "ч";
            // 
            // numShiftHours
            // 
            this.numShiftHours.DecimalPlaces = 1;
            this.numShiftHours.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numShiftHours.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numShiftHours.Location = new System.Drawing.Point(755, 34);
            this.numShiftHours.Maximum = new decimal(new int[] {
            24,
            0,
            0,
            0});
            this.numShiftHours.Name = "numShiftHours";
            this.numShiftHours.Size = new System.Drawing.Size(120, 25);
            this.numShiftHours.TabIndex = 4;
            this.numShiftHours.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            // 
            // lblShiftHours
            // 
            this.lblShiftHours.AutoSize = true;
            this.lblShiftHours.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblShiftHours.Location = new System.Drawing.Point(530, 37);
            this.lblShiftHours.Name = "lblShiftHours";
            this.lblShiftHours.Size = new System.Drawing.Size(195, 19);
            this.lblShiftHours.TabIndex = 3;
            this.lblShiftHours.Text = "Продолжительность смены t:";
            // 
            // lblDailyOutputUnit
            // 
            this.lblDailyOutputUnit.AutoSize = true;
            this.lblDailyOutputUnit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDailyOutputUnit.Location = new System.Drawing.Point(403, 37);
            this.lblDailyOutputUnit.Name = "lblDailyOutputUnit";
            this.lblDailyOutputUnit.Size = new System.Drawing.Size(15, 19);
            this.lblDailyOutputUnit.TabIndex = 2;
            this.lblDailyOutputUnit.Text = "т";
            // 
            // numDailyOutput
            // 
            this.numDailyOutput.DecimalPlaces = 2;
            this.numDailyOutput.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numDailyOutput.Increment = new decimal(new int[] {
            10,
            0,
            0,
            131072});
            this.numDailyOutput.Location = new System.Drawing.Point(272, 34);
            this.numDailyOutput.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numDailyOutput.Name = "numDailyOutput";
            this.numDailyOutput.Size = new System.Drawing.Size(120, 25);
            this.numDailyOutput.TabIndex = 1;
            this.numDailyOutput.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // lblDailyOutput
            // 
            this.lblDailyOutput.AutoSize = true;
            this.lblDailyOutput.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDailyOutput.Location = new System.Drawing.Point(20, 37);
            this.lblDailyOutput.Name = "lblDailyOutput";
            this.lblDailyOutput.Size = new System.Drawing.Size(252, 19);
            this.lblDailyOutput.TabIndex = 0;
            this.lblDailyOutput.Text = "Суточная выработка продукции Qсут:";
            // 
            // grpDumplings
            // 
            this.grpDumplings.BackColor = System.Drawing.Color.White;
            this.grpDumplings.Controls.Add(this.lblDumplingMachinesResult);
            this.grpDumplings.Controls.Add(this.lblDumplingMachinesCaption);
            this.grpDumplings.Controls.Add(this.lblDumplingLineResult);
            this.grpDumplings.Controls.Add(this.lblDumplingLineCaption);
            this.grpDumplings.Controls.Add(this.lblDumplingResults);
            this.grpDumplings.Controls.Add(this.btnCalculateDumplings);
            this.grpDumplings.Controls.Add(this.lblDumplingMachineUnit);
            this.grpDumplings.Controls.Add(this.numDumplingMachineProductivity);
            this.grpDumplings.Controls.Add(this.lblDumplingMachineProductivity);
            this.grpDumplings.Controls.Add(this.lblDumplingFormula);
            this.grpDumplings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpDumplings.Location = new System.Drawing.Point(20, 184);
            this.grpDumplings.Name = "grpDumplings";
            this.grpDumplings.Size = new System.Drawing.Size(320, 420);
            this.grpDumplings.TabIndex = 2;
            this.grpDumplings.TabStop = false;
            this.grpDumplings.Text = "I. Линия изготовления пельменей";
            // 
            // lblDumplingMachinesResult
            // 
            this.lblDumplingMachinesResult.AutoSize = true;
            this.lblDumplingMachinesResult.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDumplingMachinesResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(115)))), ((int)(((byte)(64)))));
            this.lblDumplingMachinesResult.Location = new System.Drawing.Point(18, 373);
            this.lblDumplingMachinesResult.Name = "lblDumplingMachinesResult";
            this.lblDumplingMachinesResult.Size = new System.Drawing.Size(30, 25);
            this.lblDumplingMachinesResult.TabIndex = 9;
            this.lblDumplingMachinesResult.Text = "—";
            // 
            // lblDumplingMachinesCaption
            // 
            this.lblDumplingMachinesCaption.AutoSize = true;
            this.lblDumplingMachinesCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDumplingMachinesCaption.Location = new System.Drawing.Point(18, 351);
            this.lblDumplingMachinesCaption.Name = "lblDumplingMachinesCaption";
            this.lblDumplingMachinesCaption.Size = new System.Drawing.Size(135, 15);
            this.lblDumplingMachinesCaption.TabIndex = 8;
            this.lblDumplingMachinesCaption.Text = "Количество автоматов:";
            // 
            // lblDumplingLineResult
            // 
            this.lblDumplingLineResult.AutoSize = true;
            this.lblDumplingLineResult.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDumplingLineResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(115)))), ((int)(((byte)(64)))));
            this.lblDumplingLineResult.Location = new System.Drawing.Point(18, 313);
            this.lblDumplingLineResult.Name = "lblDumplingLineResult";
            this.lblDumplingLineResult.Size = new System.Drawing.Size(30, 25);
            this.lblDumplingLineResult.TabIndex = 7;
            this.lblDumplingLineResult.Text = "—";
            // 
            // lblDumplingLineCaption
            // 
            this.lblDumplingLineCaption.AutoSize = true;
            this.lblDumplingLineCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDumplingLineCaption.Location = new System.Drawing.Point(18, 291);
            this.lblDumplingLineCaption.Name = "lblDumplingLineCaption";
            this.lblDumplingLineCaption.Size = new System.Drawing.Size(164, 15);
            this.lblDumplingLineCaption.TabIndex = 6;
            this.lblDumplingLineCaption.Text = "Производительность линии:";
            // 
            // lblDumplingResults
            // 
            this.lblDumplingResults.AutoSize = true;
            this.lblDumplingResults.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(92)))));
            this.lblDumplingResults.Location = new System.Drawing.Point(18, 255);
            this.lblDumplingResults.Name = "lblDumplingResults";
            this.lblDumplingResults.Size = new System.Drawing.Size(87, 19);
            this.lblDumplingResults.TabIndex = 5;
            this.lblDumplingResults.Text = "Результаты";
            // 
            // btnCalculateDumplings
            // 
            this.btnCalculateDumplings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(181)))));
            this.btnCalculateDumplings.FlatAppearance.BorderSize = 0;
            this.btnCalculateDumplings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculateDumplings.ForeColor = System.Drawing.Color.White;
            this.btnCalculateDumplings.Location = new System.Drawing.Point(18, 196);
            this.btnCalculateDumplings.Name = "btnCalculateDumplings";
            this.btnCalculateDumplings.Size = new System.Drawing.Size(284, 40);
            this.btnCalculateDumplings.TabIndex = 4;
            this.btnCalculateDumplings.Text = "Рассчитать часть I";
            this.btnCalculateDumplings.UseVisualStyleBackColor = false;
            // 
            // lblDumplingMachineUnit
            // 
            this.lblDumplingMachineUnit.AutoSize = true;
            this.lblDumplingMachineUnit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDumplingMachineUnit.Location = new System.Drawing.Point(175, 157);
            this.lblDumplingMachineUnit.Name = "lblDumplingMachineUnit";
            this.lblDumplingMachineUnit.Size = new System.Drawing.Size(24, 15);
            this.lblDumplingMachineUnit.TabIndex = 3;
            this.lblDumplingMachineUnit.Text = "т/ч";
            // 
            // numDumplingMachineProductivity
            // 
            this.numDumplingMachineProductivity.DecimalPlaces = 3;
            this.numDumplingMachineProductivity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numDumplingMachineProductivity.Increment = new decimal(new int[] {
            10,
            0,
            0,
            196608});
            this.numDumplingMachineProductivity.Location = new System.Drawing.Point(18, 152);
            this.numDumplingMachineProductivity.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numDumplingMachineProductivity.Name = "numDumplingMachineProductivity";
            this.numDumplingMachineProductivity.Size = new System.Drawing.Size(145, 25);
            this.numDumplingMachineProductivity.TabIndex = 2;
            this.numDumplingMachineProductivity.Value = new decimal(new int[] {
            2,
            0,
            0,
            65536});
            // 
            // lblDumplingMachineProductivity
            // 
            this.lblDumplingMachineProductivity.AutoSize = true;
            this.lblDumplingMachineProductivity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDumplingMachineProductivity.Location = new System.Drawing.Point(18, 115);
            this.lblDumplingMachineProductivity.MaximumSize = new System.Drawing.Size(280, 0);
            this.lblDumplingMachineProductivity.Name = "lblDumplingMachineProductivity";
            this.lblDumplingMachineProductivity.Size = new System.Drawing.Size(279, 15);
            this.lblDumplingMachineProductivity.TabIndex = 1;
            this.lblDumplingMachineProductivity.Text = "Производительность пельменного автомата pпа:";
            // 
            // lblDumplingFormula
            // 
            this.lblDumplingFormula.AutoSize = true;
            this.lblDumplingFormula.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDumplingFormula.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.lblDumplingFormula.Location = new System.Drawing.Point(18, 36);
            this.lblDumplingFormula.Name = "lblDumplingFormula";
            this.lblDumplingFormula.Size = new System.Drawing.Size(131, 57);
            this.lblDumplingFormula.TabIndex = 0;
            this.lblDumplingFormula.Text = "Pтлп = Qсут / (2 · t)\r\nnпа = ⌈Pтлп / pпа⌉\r\nОкругление вверх";
            // 
            // grpDough
            // 
            this.grpDough.BackColor = System.Drawing.Color.White;
            this.grpDough.Controls.Add(this.lblMixersCountResult);
            this.grpDough.Controls.Add(this.lblMixersCountCaption);
            this.grpDough.Controls.Add(this.lblDoughLineResult);
            this.grpDough.Controls.Add(this.lblDoughLineCaption);
            this.grpDough.Controls.Add(this.lblDoughResults);
            this.grpDough.Controls.Add(this.btnCalculateDough);
            this.grpDough.Controls.Add(this.lblMixerUnit);
            this.grpDough.Controls.Add(this.numMixerProductivity);
            this.grpDough.Controls.Add(this.lblMixerProductivity);
            this.grpDough.Controls.Add(this.lblDoughShareUnit);
            this.grpDough.Controls.Add(this.numDoughShare);
            this.grpDough.Controls.Add(this.lblDoughShare);
            this.grpDough.Controls.Add(this.lblDoughFormula);
            this.grpDough.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpDough.Location = new System.Drawing.Point(365, 184);
            this.grpDough.Name = "grpDough";
            this.grpDough.Size = new System.Drawing.Size(320, 420);
            this.grpDough.TabIndex = 3;
            this.grpDough.TabStop = false;
            this.grpDough.Text = "II. Линия подготовки теста";
            // 
            // lblMixersCountResult
            // 
            this.lblMixersCountResult.AutoSize = true;
            this.lblMixersCountResult.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblMixersCountResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(115)))), ((int)(((byte)(64)))));
            this.lblMixersCountResult.Location = new System.Drawing.Point(18, 373);
            this.lblMixersCountResult.Name = "lblMixersCountResult";
            this.lblMixersCountResult.Size = new System.Drawing.Size(30, 25);
            this.lblMixersCountResult.TabIndex = 12;
            this.lblMixersCountResult.Text = "—";
            // 
            // lblMixersCountCaption
            // 
            this.lblMixersCountCaption.AutoSize = true;
            this.lblMixersCountCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMixersCountCaption.Location = new System.Drawing.Point(18, 351);
            this.lblMixersCountCaption.Name = "lblMixersCountCaption";
            this.lblMixersCountCaption.Size = new System.Drawing.Size(141, 15);
            this.lblMixersCountCaption.TabIndex = 11;
            this.lblMixersCountCaption.Text = "Количество тестомесов:";
            // 
            // lblDoughLineResult
            // 
            this.lblDoughLineResult.AutoSize = true;
            this.lblDoughLineResult.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDoughLineResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(115)))), ((int)(((byte)(64)))));
            this.lblDoughLineResult.Location = new System.Drawing.Point(18, 313);
            this.lblDoughLineResult.Name = "lblDoughLineResult";
            this.lblDoughLineResult.Size = new System.Drawing.Size(30, 25);
            this.lblDoughLineResult.TabIndex = 10;
            this.lblDoughLineResult.Text = "—";
            // 
            // lblDoughLineCaption
            // 
            this.lblDoughLineCaption.AutoSize = true;
            this.lblDoughLineCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDoughLineCaption.Location = new System.Drawing.Point(18, 291);
            this.lblDoughLineCaption.Name = "lblDoughLineCaption";
            this.lblDoughLineCaption.Size = new System.Drawing.Size(164, 15);
            this.lblDoughLineCaption.TabIndex = 9;
            this.lblDoughLineCaption.Text = "Производительность линии:";
            // 
            // lblDoughResults
            // 
            this.lblDoughResults.AutoSize = true;
            this.lblDoughResults.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(92)))));
            this.lblDoughResults.Location = new System.Drawing.Point(18, 255);
            this.lblDoughResults.Name = "lblDoughResults";
            this.lblDoughResults.Size = new System.Drawing.Size(87, 19);
            this.lblDoughResults.TabIndex = 8;
            this.lblDoughResults.Text = "Результаты";
            // 
            // btnCalculateDough
            // 
            this.btnCalculateDough.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(181)))));
            this.btnCalculateDough.FlatAppearance.BorderSize = 0;
            this.btnCalculateDough.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculateDough.ForeColor = System.Drawing.Color.White;
            this.btnCalculateDough.Location = new System.Drawing.Point(18, 196);
            this.btnCalculateDough.Name = "btnCalculateDough";
            this.btnCalculateDough.Size = new System.Drawing.Size(284, 40);
            this.btnCalculateDough.TabIndex = 7;
            this.btnCalculateDough.Text = "Рассчитать часть II";
            this.btnCalculateDough.UseVisualStyleBackColor = false;
            this.btnCalculateDough.Click += new System.EventHandler(this.btnCalculateDough_Click_1);
            // 
            // lblMixerUnit
            // 
            this.lblMixerUnit.AutoSize = true;
            this.lblMixerUnit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMixerUnit.Location = new System.Drawing.Point(175, 157);
            this.lblMixerUnit.Name = "lblMixerUnit";
            this.lblMixerUnit.Size = new System.Drawing.Size(24, 15);
            this.lblMixerUnit.TabIndex = 6;
            this.lblMixerUnit.Text = "т/ч";
            // 
            // numMixerProductivity
            // 
            this.numMixerProductivity.DecimalPlaces = 3;
            this.numMixerProductivity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numMixerProductivity.Increment = new decimal(new int[] {
            10,
            0,
            0,
            196608});
            this.numMixerProductivity.Location = new System.Drawing.Point(18, 152);
            this.numMixerProductivity.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numMixerProductivity.Name = "numMixerProductivity";
            this.numMixerProductivity.Size = new System.Drawing.Size(145, 25);
            this.numMixerProductivity.TabIndex = 5;
            this.numMixerProductivity.Value = new decimal(new int[] {
            15,
            0,
            0,
            131072});
            // 
            // lblMixerProductivity
            // 
            this.lblMixerProductivity.AutoSize = true;
            this.lblMixerProductivity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMixerProductivity.Location = new System.Drawing.Point(18, 128);
            this.lblMixerProductivity.Name = "lblMixerProductivity";
            this.lblMixerProductivity.Size = new System.Drawing.Size(209, 15);
            this.lblMixerProductivity.TabIndex = 4;
            this.lblMixerProductivity.Text = "Производительность тестомеса pтм:";
            // 
            // lblDoughShareUnit
            // 
            this.lblDoughShareUnit.AutoSize = true;
            this.lblDoughShareUnit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDoughShareUnit.Location = new System.Drawing.Point(175, 99);
            this.lblDoughShareUnit.Name = "lblDoughShareUnit";
            this.lblDoughShareUnit.Size = new System.Drawing.Size(17, 15);
            this.lblDoughShareUnit.TabIndex = 3;
            this.lblDoughShareUnit.Text = "%";
            // 
            // numDoughShare
            // 
            this.numDoughShare.DecimalPlaces = 2;
            this.numDoughShare.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numDoughShare.Location = new System.Drawing.Point(18, 94);
            this.numDoughShare.Name = "numDoughShare";
            this.numDoughShare.Size = new System.Drawing.Size(145, 25);
            this.numDoughShare.TabIndex = 2;
            this.numDoughShare.Value = new decimal(new int[] {
            55,
            0,
            0,
            0});
            // 
            // lblDoughShare
            // 
            this.lblDoughShare.AutoSize = true;
            this.lblDoughShare.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDoughShare.Location = new System.Drawing.Point(18, 70);
            this.lblDoughShare.Name = "lblDoughShare";
            this.lblDoughShare.Size = new System.Drawing.Size(138, 15);
            this.lblDoughShare.TabIndex = 1;
            this.lblDoughShare.Text = "Массовая доля теста aт:";
            // 
            // lblDoughFormula
            // 
            this.lblDoughFormula.AutoSize = true;
            this.lblDoughFormula.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDoughFormula.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.lblDoughFormula.Location = new System.Drawing.Point(18, 36);
            this.lblDoughFormula.Name = "lblDoughFormula";
            this.lblDoughFormula.Size = new System.Drawing.Size(144, 19);
            this.lblDoughFormula.TabIndex = 0;
            this.lblDoughFormula.Text = "Pтлт = aт · Pтлп / 100";
            // 
            // grpFilling
            // 
            this.grpFilling.BackColor = System.Drawing.Color.White;
            this.grpFilling.Controls.Add(this.lblCuttersCountResult);
            this.grpFilling.Controls.Add(this.lblCuttersCountCaption);
            this.grpFilling.Controls.Add(this.lblFillingLineResult);
            this.grpFilling.Controls.Add(this.lblFillingLineCaption);
            this.grpFilling.Controls.Add(this.lblFillingResults);
            this.grpFilling.Controls.Add(this.btnCalculateFilling);
            this.grpFilling.Controls.Add(this.lblCutterUnit);
            this.grpFilling.Controls.Add(this.numCutterProductivity);
            this.grpFilling.Controls.Add(this.lblCutterProductivity);
            this.grpFilling.Controls.Add(this.lblFillingShareResult);
            this.grpFilling.Controls.Add(this.lblFillingShareCaption);
            this.grpFilling.Controls.Add(this.lblFillingFormula);
            this.grpFilling.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpFilling.Location = new System.Drawing.Point(710, 184);
            this.grpFilling.Name = "grpFilling";
            this.grpFilling.Size = new System.Drawing.Size(320, 420);
            this.grpFilling.TabIndex = 4;
            this.grpFilling.TabStop = false;
            this.grpFilling.Text = "III. Линия подготовки фарша";
            // 
            // lblCuttersCountResult
            // 
            this.lblCuttersCountResult.AutoSize = true;
            this.lblCuttersCountResult.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblCuttersCountResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(115)))), ((int)(((byte)(64)))));
            this.lblCuttersCountResult.Location = new System.Drawing.Point(18, 373);
            this.lblCuttersCountResult.Name = "lblCuttersCountResult";
            this.lblCuttersCountResult.Size = new System.Drawing.Size(30, 25);
            this.lblCuttersCountResult.TabIndex = 11;
            this.lblCuttersCountResult.Text = "—";
            // 
            // lblCuttersCountCaption
            // 
            this.lblCuttersCountCaption.AutoSize = true;
            this.lblCuttersCountCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCuttersCountCaption.Location = new System.Drawing.Point(18, 351);
            this.lblCuttersCountCaption.Name = "lblCuttersCountCaption";
            this.lblCuttersCountCaption.Size = new System.Drawing.Size(126, 15);
            this.lblCuttersCountCaption.TabIndex = 10;
            this.lblCuttersCountCaption.Text = "Количество куттеров:";
            // 
            // lblFillingLineResult
            // 
            this.lblFillingLineResult.AutoSize = true;
            this.lblFillingLineResult.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblFillingLineResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(115)))), ((int)(((byte)(64)))));
            this.lblFillingLineResult.Location = new System.Drawing.Point(18, 313);
            this.lblFillingLineResult.Name = "lblFillingLineResult";
            this.lblFillingLineResult.Size = new System.Drawing.Size(30, 25);
            this.lblFillingLineResult.TabIndex = 9;
            this.lblFillingLineResult.Text = "—";
            // 
            // lblFillingLineCaption
            // 
            this.lblFillingLineCaption.AutoSize = true;
            this.lblFillingLineCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFillingLineCaption.Location = new System.Drawing.Point(18, 291);
            this.lblFillingLineCaption.Name = "lblFillingLineCaption";
            this.lblFillingLineCaption.Size = new System.Drawing.Size(164, 15);
            this.lblFillingLineCaption.TabIndex = 8;
            this.lblFillingLineCaption.Text = "Производительность линии:";
            // 
            // lblFillingResults
            // 
            this.lblFillingResults.AutoSize = true;
            this.lblFillingResults.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(92)))));
            this.lblFillingResults.Location = new System.Drawing.Point(18, 255);
            this.lblFillingResults.Name = "lblFillingResults";
            this.lblFillingResults.Size = new System.Drawing.Size(87, 19);
            this.lblFillingResults.TabIndex = 7;
            this.lblFillingResults.Text = "Результаты";
            // 
            // btnCalculateFilling
            // 
            this.btnCalculateFilling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(181)))));
            this.btnCalculateFilling.FlatAppearance.BorderSize = 0;
            this.btnCalculateFilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculateFilling.ForeColor = System.Drawing.Color.White;
            this.btnCalculateFilling.Location = new System.Drawing.Point(18, 196);
            this.btnCalculateFilling.Name = "btnCalculateFilling";
            this.btnCalculateFilling.Size = new System.Drawing.Size(284, 40);
            this.btnCalculateFilling.TabIndex = 6;
            this.btnCalculateFilling.Text = "Рассчитать часть III";
            this.btnCalculateFilling.UseVisualStyleBackColor = false;
            // 
            // lblCutterUnit
            // 
            this.lblCutterUnit.AutoSize = true;
            this.lblCutterUnit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCutterUnit.Location = new System.Drawing.Point(175, 157);
            this.lblCutterUnit.Name = "lblCutterUnit";
            this.lblCutterUnit.Size = new System.Drawing.Size(24, 15);
            this.lblCutterUnit.TabIndex = 5;
            this.lblCutterUnit.Text = "т/ч";
            // 
            // numCutterProductivity
            // 
            this.numCutterProductivity.DecimalPlaces = 3;
            this.numCutterProductivity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numCutterProductivity.Increment = new decimal(new int[] {
            10,
            0,
            0,
            196608});
            this.numCutterProductivity.Location = new System.Drawing.Point(18, 152);
            this.numCutterProductivity.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numCutterProductivity.Name = "numCutterProductivity";
            this.numCutterProductivity.Size = new System.Drawing.Size(145, 25);
            this.numCutterProductivity.TabIndex = 4;
            this.numCutterProductivity.Value = new decimal(new int[] {
            25,
            0,
            0,
            131072});
            // 
            // lblCutterProductivity
            // 
            this.lblCutterProductivity.AutoSize = true;
            this.lblCutterProductivity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCutterProductivity.Location = new System.Drawing.Point(18, 128);
            this.lblCutterProductivity.Name = "lblCutterProductivity";
            this.lblCutterProductivity.Size = new System.Drawing.Size(186, 15);
            this.lblCutterProductivity.TabIndex = 3;
            this.lblCutterProductivity.Text = "Производительность куттера pк:";
            // 
            // lblFillingShareResult
            // 
            this.lblFillingShareResult.AutoSize = true;
            this.lblFillingShareResult.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblFillingShareResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(64)))), ((int)(((byte)(92)))));
            this.lblFillingShareResult.Location = new System.Drawing.Point(18, 94);
            this.lblFillingShareResult.Name = "lblFillingShareResult";
            this.lblFillingShareResult.Size = new System.Drawing.Size(26, 21);
            this.lblFillingShareResult.TabIndex = 2;
            this.lblFillingShareResult.Text = "—";
            // 
            // lblFillingShareCaption
            // 
            this.lblFillingShareCaption.AutoSize = true;
            this.lblFillingShareCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFillingShareCaption.Location = new System.Drawing.Point(18, 70);
            this.lblFillingShareCaption.Name = "lblFillingShareCaption";
            this.lblFillingShareCaption.Size = new System.Drawing.Size(153, 15);
            this.lblFillingShareCaption.TabIndex = 1;
            this.lblFillingShareCaption.Text = "Массовая доля фарша aф:";
            // 
            // lblFillingFormula
            // 
            this.lblFillingFormula.AutoSize = true;
            this.lblFillingFormula.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFillingFormula.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.lblFillingFormula.Location = new System.Drawing.Point(18, 36);
            this.lblFillingFormula.Name = "lblFillingFormula";
            this.lblFillingFormula.Size = new System.Drawing.Size(198, 19);
            this.lblFillingFormula.TabIndex = 0;
            this.lblFillingFormula.Text = "Pтлф = (100 − aт) · Pтлп / 100";
            // 
            // btnCalculateAll
            // 
            this.btnCalculateAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(115)))), ((int)(((byte)(64)))));
            this.btnCalculateAll.FlatAppearance.BorderSize = 0;
            this.btnCalculateAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculateAll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCalculateAll.ForeColor = System.Drawing.Color.White;
            this.btnCalculateAll.Location = new System.Drawing.Point(710, 622);
            this.btnCalculateAll.Name = "btnCalculateAll";
            this.btnCalculateAll.Size = new System.Drawing.Size(195, 43);
            this.btnCalculateAll.TabIndex = 5;
            this.btnCalculateAll.Text = "Рассчитать всё";
            this.btnCalculateAll.UseVisualStyleBackColor = false;
            this.btnCalculateAll.Click += new System.EventHandler(this.btnCalculateAll_Click_1);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(920, 622);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 43);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // lblFooter
            // 
            this.lblFooter.AutoSize = true;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFooter.ForeColor = System.Drawing.Color.DimGray;
            this.lblFooter.Location = new System.Drawing.Point(20, 637);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(487, 15);
            this.lblFooter.TabIndex = 7;
            this.lblFooter.Text = "Количество оборудования рассчитывается с округлением результата до целого вверх.";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1050, 683);
            this.Controls.Add(this.lblFooter);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnCalculateAll);
            this.Controls.Add(this.grpFilling);
            this.Controls.Add(this.grpDough);
            this.Controls.Add(this.grpDumplings);
            this.Controls.Add(this.grpCommonData);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Пельменный цех — расчёт оборудования";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpCommonData.ResumeLayout(false);
            this.grpCommonData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numShiftHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDailyOutput)).EndInit();
            this.grpDumplings.ResumeLayout(false);
            this.grpDumplings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDumplingMachineProductivity)).EndInit();
            this.grpDough.ResumeLayout(false);
            this.grpDough.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMixerProductivity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDoughShare)).EndInit();
            this.grpFilling.ResumeLayout(false);
            this.grpFilling.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCutterProductivity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

    }

    #endregion

    private Label lblTitle;
    private GroupBox grpCommonData;
    private Label lblShiftsHint;
    private Label lblShiftHoursUnit;
    private NumericUpDown numShiftHours;
    private Label lblShiftHours;
    private Label lblDailyOutputUnit;
    private NumericUpDown numDailyOutput;
    private Label lblDailyOutput;
    private GroupBox grpDumplings;
    private Label lblDumplingMachinesResult;
    private Label lblDumplingMachinesCaption;
    private Label lblDumplingLineResult;
    private Label lblDumplingLineCaption;
    private Label lblDumplingResults;
    private Button btnCalculateDumplings;
    private Label lblDumplingMachineUnit;
    private NumericUpDown numDumplingMachineProductivity;
    private Label lblDumplingMachineProductivity;
    private Label lblDumplingFormula;
    private GroupBox grpDough;
    private Label lblMixersCountResult;
    private Label lblMixersCountCaption;
    private Label lblDoughLineResult;
    private Label lblDoughLineCaption;
    private Label lblDoughResults;
    private Button btnCalculateDough;
    private Label lblMixerUnit;
    private NumericUpDown numMixerProductivity;
    private Label lblMixerProductivity;
    private Label lblDoughShareUnit;
    private NumericUpDown numDoughShare;
    private Label lblDoughShare;
    private Label lblDoughFormula;
    private GroupBox grpFilling;
    private Label lblCuttersCountResult;
    private Label lblCuttersCountCaption;
    private Label lblFillingLineResult;
    private Label lblFillingLineCaption;
    private Label lblFillingResults;
    private Button btnCalculateFilling;
    private Label lblCutterUnit;
    private NumericUpDown numCutterProductivity;
    private Label lblCutterProductivity;
    private Label lblFillingShareResult;
    private Label lblFillingShareCaption;
    private Label lblFillingFormula;
    private Button btnCalculateAll;
    private Button btnClear;
    private Label lblFooter;
}
}
