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
        lblTitle = new Label();
        grpCommonData = new GroupBox();
        lblShiftsHint = new Label();
        lblShiftHoursUnit = new Label();
        numShiftHours = new NumericUpDown();
        lblShiftHours = new Label();
        lblDailyOutputUnit = new Label();
        numDailyOutput = new NumericUpDown();
        lblDailyOutput = new Label();
        grpDumplings = new GroupBox();
        lblDumplingMachinesResult = new Label();
        lblDumplingMachinesCaption = new Label();
        lblDumplingLineResult = new Label();
        lblDumplingLineCaption = new Label();
        lblDumplingResults = new Label();
        btnCalculateDumplings = new Button();
        lblDumplingMachineUnit = new Label();
        numDumplingMachineProductivity = new NumericUpDown();
        lblDumplingMachineProductivity = new Label();
        lblDumplingFormula = new Label();
        grpDough = new GroupBox();
        lblMixersCountResult = new Label();
        lblMixersCountCaption = new Label();
        lblDoughLineResult = new Label();
        lblDoughLineCaption = new Label();
        lblDoughResults = new Label();
        btnCalculateDough = new Button();
        lblMixerUnit = new Label();
        numMixerProductivity = new NumericUpDown();
        lblMixerProductivity = new Label();
        lblDoughShareUnit = new Label();
        numDoughShare = new NumericUpDown();
        lblDoughShare = new Label();
        lblDoughFormula = new Label();
        grpFilling = new GroupBox();
        lblCuttersCountResult = new Label();
        lblCuttersCountCaption = new Label();
        lblFillingLineResult = new Label();
        lblFillingLineCaption = new Label();
        lblFillingResults = new Label();
        btnCalculateFilling = new Button();
        lblCutterUnit = new Label();
        numCutterProductivity = new NumericUpDown();
        lblCutterProductivity = new Label();
        lblFillingShareResult = new Label();
        lblFillingShareCaption = new Label();
        lblFillingFormula = new Label();
        btnCalculateAll = new Button();
        btnClear = new Button();
        lblFooter = new Label();
        grpCommonData.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numShiftHours).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numDailyOutput).BeginInit();
        grpDumplings.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numDumplingMachineProductivity).BeginInit();
        grpDough.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numMixerProductivity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numDoughShare).BeginInit();
        grpFilling.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numCutterProductivity).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(35, 64, 92);
        lblTitle.Location = new Point(20, 13);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(566, 32);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Расчёт оборудования пельменного цеха";
        // 
        // grpCommonData
        // 
        grpCommonData.BackColor = Color.White;
        grpCommonData.Controls.Add(lblShiftsHint);
        grpCommonData.Controls.Add(lblShiftHoursUnit);
        grpCommonData.Controls.Add(numShiftHours);
        grpCommonData.Controls.Add(lblShiftHours);
        grpCommonData.Controls.Add(lblDailyOutputUnit);
        grpCommonData.Controls.Add(numDailyOutput);
        grpCommonData.Controls.Add(lblDailyOutput);
        grpCommonData.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        grpCommonData.Location = new Point(20, 57);
        grpCommonData.Name = "grpCommonData";
        grpCommonData.Size = new Size(1010, 110);
        grpCommonData.TabIndex = 1;
        grpCommonData.TabStop = false;
        grpCommonData.Text = "Общие исходные данные";
        // 
        // lblShiftsHint
        // 
        lblShiftsHint.AutoSize = true;
        lblShiftsHint.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point);
        lblShiftsHint.ForeColor = Color.DimGray;
        lblShiftsHint.Location = new Point(20, 76);
        lblShiftsHint.Name = "lblShiftsHint";
        lblShiftsHint.Size = new Size(221, 15);
        lblShiftsHint.TabIndex = 6;
        lblShiftsHint.Text = "Мини-цех работает в две смены";
        // 
        // lblShiftHoursUnit
        // 
        lblShiftHoursUnit.AutoSize = true;
        lblShiftHoursUnit.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblShiftHoursUnit.Location = new Point(886, 37);
        lblShiftHoursUnit.Name = "lblShiftHoursUnit";
        lblShiftHoursUnit.Size = new Size(18, 19);
        lblShiftHoursUnit.TabIndex = 5;
        lblShiftHoursUnit.Text = "ч";
        // 
        // numShiftHours
        // 
        numShiftHours.DecimalPlaces = 1;
        numShiftHours.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        numShiftHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        numShiftHours.Location = new Point(755, 34);
        numShiftHours.Maximum = new decimal(new int[] { 24, 0, 0, 0 });
        numShiftHours.Name = "numShiftHours";
        numShiftHours.Size = new Size(120, 25);
        numShiftHours.TabIndex = 4;
        numShiftHours.Value = new decimal(new int[] { 8, 0, 0, 0 });
        // 
        // lblShiftHours
        // 
        lblShiftHours.AutoSize = true;
        lblShiftHours.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblShiftHours.Location = new Point(530, 37);
        lblShiftHours.Name = "lblShiftHours";
        lblShiftHours.Size = new Size(209, 19);
        lblShiftHours.TabIndex = 3;
        lblShiftHours.Text = "Продолжительность смены t:";
        // 
        // lblDailyOutputUnit
        // 
        lblDailyOutputUnit.AutoSize = true;
        lblDailyOutputUnit.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblDailyOutputUnit.Location = new Point(403, 37);
        lblDailyOutputUnit.Name = "lblDailyOutputUnit";
        lblDailyOutputUnit.Size = new Size(15, 19);
        lblDailyOutputUnit.TabIndex = 2;
        lblDailyOutputUnit.Text = "т";
        // 
        // numDailyOutput
        // 
        numDailyOutput.DecimalPlaces = 2;
        numDailyOutput.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        numDailyOutput.Increment = new decimal(new int[] { 10, 0, 0, 131072 });
        numDailyOutput.Location = new Point(272, 34);
        numDailyOutput.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numDailyOutput.Name = "numDailyOutput";
        numDailyOutput.Size = new Size(120, 25);
        numDailyOutput.TabIndex = 1;
        numDailyOutput.Value = new decimal(new int[] { 4, 0, 0, 0 });
        // 
        // lblDailyOutput
        // 
        lblDailyOutput.AutoSize = true;
        lblDailyOutput.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblDailyOutput.Location = new Point(20, 37);
        lblDailyOutput.Name = "lblDailyOutput";
        lblDailyOutput.Size = new Size(231, 19);
        lblDailyOutput.TabIndex = 0;
        lblDailyOutput.Text = "Суточная выработка продукции Qсут:";
        // 
        // grpDumplings
        // 
        grpDumplings.BackColor = Color.White;
        grpDumplings.Controls.Add(lblDumplingMachinesResult);
        grpDumplings.Controls.Add(lblDumplingMachinesCaption);
        grpDumplings.Controls.Add(lblDumplingLineResult);
        grpDumplings.Controls.Add(lblDumplingLineCaption);
        grpDumplings.Controls.Add(lblDumplingResults);
        grpDumplings.Controls.Add(btnCalculateDumplings);
        grpDumplings.Controls.Add(lblDumplingMachineUnit);
        grpDumplings.Controls.Add(numDumplingMachineProductivity);
        grpDumplings.Controls.Add(lblDumplingMachineProductivity);
        grpDumplings.Controls.Add(lblDumplingFormula);
        grpDumplings.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        grpDumplings.Location = new Point(20, 184);
        grpDumplings.Name = "grpDumplings";
        grpDumplings.Size = new Size(320, 420);
        grpDumplings.TabIndex = 2;
        grpDumplings.TabStop = false;
        grpDumplings.Text = "I. Линия изготовления пельменей";
        // 
        // lblDumplingMachinesResult
        // 
        lblDumplingMachinesResult.AutoSize = true;
        lblDumplingMachinesResult.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
        lblDumplingMachinesResult.ForeColor = Color.FromArgb(20, 115, 64);
        lblDumplingMachinesResult.Location = new Point(18, 373);
        lblDumplingMachinesResult.Name = "lblDumplingMachinesResult";
        lblDumplingMachinesResult.Size = new Size(24, 25);
        lblDumplingMachinesResult.TabIndex = 9;
        lblDumplingMachinesResult.Text = "—";
        // 
        // lblDumplingMachinesCaption
        // 
        lblDumplingMachinesCaption.AutoSize = true;
        lblDumplingMachinesCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblDumplingMachinesCaption.Location = new Point(18, 351);
        lblDumplingMachinesCaption.Name = "lblDumplingMachinesCaption";
        lblDumplingMachinesCaption.Size = new Size(143, 15);
        lblDumplingMachinesCaption.TabIndex = 8;
        lblDumplingMachinesCaption.Text = "Количество автоматов:";
        // 
        // lblDumplingLineResult
        // 
        lblDumplingLineResult.AutoSize = true;
        lblDumplingLineResult.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
        lblDumplingLineResult.ForeColor = Color.FromArgb(20, 115, 64);
        lblDumplingLineResult.Location = new Point(18, 313);
        lblDumplingLineResult.Name = "lblDumplingLineResult";
        lblDumplingLineResult.Size = new Size(24, 25);
        lblDumplingLineResult.TabIndex = 7;
        lblDumplingLineResult.Text = "—";
        // 
        // lblDumplingLineCaption
        // 
        lblDumplingLineCaption.AutoSize = true;
        lblDumplingLineCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblDumplingLineCaption.Location = new Point(18, 291);
        lblDumplingLineCaption.Name = "lblDumplingLineCaption";
        lblDumplingLineCaption.Size = new Size(161, 15);
        lblDumplingLineCaption.TabIndex = 6;
        lblDumplingLineCaption.Text = "Производительность линии:";
        // 
        // lblDumplingResults
        // 
        lblDumplingResults.AutoSize = true;
        lblDumplingResults.ForeColor = Color.FromArgb(35, 64, 92);
        lblDumplingResults.Location = new Point(18, 255);
        lblDumplingResults.Name = "lblDumplingResults";
        lblDumplingResults.Size = new Size(86, 19);
        lblDumplingResults.TabIndex = 5;
        lblDumplingResults.Text = "Результаты";
        // 
        // btnCalculateDumplings
        // 
        btnCalculateDumplings.BackColor = Color.FromArgb(52, 120, 181);
        btnCalculateDumplings.FlatAppearance.BorderSize = 0;
        btnCalculateDumplings.FlatStyle = FlatStyle.Flat;
        btnCalculateDumplings.ForeColor = Color.White;
        btnCalculateDumplings.Location = new Point(18, 196);
        btnCalculateDumplings.Name = "btnCalculateDumplings";
        btnCalculateDumplings.Size = new Size(284, 40);
        btnCalculateDumplings.TabIndex = 4;
        btnCalculateDumplings.Text = "Рассчитать часть I";
        btnCalculateDumplings.UseVisualStyleBackColor = false;
        btnCalculateDumplings.Click += btnCalculateDumplings_Click;
        // 
        // lblDumplingMachineUnit
        // 
        lblDumplingMachineUnit.AutoSize = true;
        lblDumplingMachineUnit.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblDumplingMachineUnit.Location = new Point(175, 157);
        lblDumplingMachineUnit.Name = "lblDumplingMachineUnit";
        lblDumplingMachineUnit.Size = new Size(26, 15);
        lblDumplingMachineUnit.TabIndex = 3;
        lblDumplingMachineUnit.Text = "т/ч";
        // 
        // numDumplingMachineProductivity
        // 
        numDumplingMachineProductivity.DecimalPlaces = 3;
        numDumplingMachineProductivity.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        numDumplingMachineProductivity.Increment = new decimal(new int[] { 10, 0, 0, 196608 });
        numDumplingMachineProductivity.Location = new Point(18, 152);
        numDumplingMachineProductivity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numDumplingMachineProductivity.Name = "numDumplingMachineProductivity";
        numDumplingMachineProductivity.Size = new Size(145, 25);
        numDumplingMachineProductivity.TabIndex = 2;
        numDumplingMachineProductivity.Value = new decimal(new int[] { 2, 0, 0, 65536 });
        // 
        // lblDumplingMachineProductivity
        // 
        lblDumplingMachineProductivity.AutoSize = true;
        lblDumplingMachineProductivity.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblDumplingMachineProductivity.Location = new Point(18, 115);
        lblDumplingMachineProductivity.MaximumSize = new Size(280, 0);
        lblDumplingMachineProductivity.Name = "lblDumplingMachineProductivity";
        lblDumplingMachineProductivity.Size = new Size(254, 30);
        lblDumplingMachineProductivity.TabIndex = 1;
        lblDumplingMachineProductivity.Text = "Производительность пельменного автомата pпа:";
        // 
        // lblDumplingFormula
        // 
        lblDumplingFormula.AutoSize = true;
        lblDumplingFormula.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblDumplingFormula.ForeColor = Color.FromArgb(65, 65, 65);
        lblDumplingFormula.Location = new Point(18, 36);
        lblDumplingFormula.Name = "lblDumplingFormula";
        lblDumplingFormula.Size = new Size(153, 57);
        lblDumplingFormula.TabIndex = 0;
        lblDumplingFormula.Text = "Pтлп = Qсут / (2 · t)\r\nnпа = ⌈Pтлп / pпа⌉\r\nОкругление вверх";
        // 
        // grpDough
        // 
        grpDough.BackColor = Color.White;
        grpDough.Controls.Add(lblMixersCountResult);
        grpDough.Controls.Add(lblMixersCountCaption);
        grpDough.Controls.Add(lblDoughLineResult);
        grpDough.Controls.Add(lblDoughLineCaption);
        grpDough.Controls.Add(lblDoughResults);
        grpDough.Controls.Add(btnCalculateDough);
        grpDough.Controls.Add(lblMixerUnit);
        grpDough.Controls.Add(numMixerProductivity);
        grpDough.Controls.Add(lblMixerProductivity);
        grpDough.Controls.Add(lblDoughShareUnit);
        grpDough.Controls.Add(numDoughShare);
        grpDough.Controls.Add(lblDoughShare);
        grpDough.Controls.Add(lblDoughFormula);
        grpDough.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        grpDough.Location = new Point(365, 184);
        grpDough.Name = "grpDough";
        grpDough.Size = new Size(320, 420);
        grpDough.TabIndex = 3;
        grpDough.TabStop = false;
        grpDough.Text = "II. Линия подготовки теста";
        // 
        // lblMixersCountResult
        // 
        lblMixersCountResult.AutoSize = true;
        lblMixersCountResult.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
        lblMixersCountResult.ForeColor = Color.FromArgb(20, 115, 64);
        lblMixersCountResult.Location = new Point(18, 373);
        lblMixersCountResult.Name = "lblMixersCountResult";
        lblMixersCountResult.Size = new Size(24, 25);
        lblMixersCountResult.TabIndex = 12;
        lblMixersCountResult.Text = "—";
        // 
        // lblMixersCountCaption
        // 
        lblMixersCountCaption.AutoSize = true;
        lblMixersCountCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblMixersCountCaption.Location = new Point(18, 351);
        lblMixersCountCaption.Name = "lblMixersCountCaption";
        lblMixersCountCaption.Size = new Size(147, 15);
        lblMixersCountCaption.TabIndex = 11;
        lblMixersCountCaption.Text = "Количество тестомесов:";
        // 
        // lblDoughLineResult
        // 
        lblDoughLineResult.AutoSize = true;
        lblDoughLineResult.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
        lblDoughLineResult.ForeColor = Color.FromArgb(20, 115, 64);
        lblDoughLineResult.Location = new Point(18, 313);
        lblDoughLineResult.Name = "lblDoughLineResult";
        lblDoughLineResult.Size = new Size(24, 25);
        lblDoughLineResult.TabIndex = 10;
        lblDoughLineResult.Text = "—";
        // 
        // lblDoughLineCaption
        // 
        lblDoughLineCaption.AutoSize = true;
        lblDoughLineCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblDoughLineCaption.Location = new Point(18, 291);
        lblDoughLineCaption.Name = "lblDoughLineCaption";
        lblDoughLineCaption.Size = new Size(161, 15);
        lblDoughLineCaption.TabIndex = 9;
        lblDoughLineCaption.Text = "Производительность линии:";
        // 
        // lblDoughResults
        // 
        lblDoughResults.AutoSize = true;
        lblDoughResults.ForeColor = Color.FromArgb(35, 64, 92);
        lblDoughResults.Location = new Point(18, 255);
        lblDoughResults.Name = "lblDoughResults";
        lblDoughResults.Size = new Size(86, 19);
        lblDoughResults.TabIndex = 8;
        lblDoughResults.Text = "Результаты";
        // 
        // btnCalculateDough
        // 
        btnCalculateDough.BackColor = Color.FromArgb(52, 120, 181);
        btnCalculateDough.FlatAppearance.BorderSize = 0;
        btnCalculateDough.FlatStyle = FlatStyle.Flat;
        btnCalculateDough.ForeColor = Color.White;
        btnCalculateDough.Location = new Point(18, 196);
        btnCalculateDough.Name = "btnCalculateDough";
        btnCalculateDough.Size = new Size(284, 40);
        btnCalculateDough.TabIndex = 7;
        btnCalculateDough.Text = "Рассчитать часть II";
        btnCalculateDough.UseVisualStyleBackColor = false;
        btnCalculateDough.Click += btnCalculateDough_Click;
        // 
        // lblMixerUnit
        // 
        lblMixerUnit.AutoSize = true;
        lblMixerUnit.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblMixerUnit.Location = new Point(175, 157);
        lblMixerUnit.Name = "lblMixerUnit";
        lblMixerUnit.Size = new Size(26, 15);
        lblMixerUnit.TabIndex = 6;
        lblMixerUnit.Text = "т/ч";
        // 
        // numMixerProductivity
        // 
        numMixerProductivity.DecimalPlaces = 3;
        numMixerProductivity.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        numMixerProductivity.Increment = new decimal(new int[] { 10, 0, 0, 196608 });
        numMixerProductivity.Location = new Point(18, 152);
        numMixerProductivity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numMixerProductivity.Name = "numMixerProductivity";
        numMixerProductivity.Size = new Size(145, 25);
        numMixerProductivity.TabIndex = 5;
        numMixerProductivity.Value = new decimal(new int[] { 15, 0, 0, 131072 });
        // 
        // lblMixerProductivity
        // 
        lblMixerProductivity.AutoSize = true;
        lblMixerProductivity.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblMixerProductivity.Location = new Point(18, 128);
        lblMixerProductivity.Name = "lblMixerProductivity";
        lblMixerProductivity.Size = new Size(218, 15);
        lblMixerProductivity.TabIndex = 4;
        lblMixerProductivity.Text = "Производительность тестомеса pтм:";
        // 
        // lblDoughShareUnit
        // 
        lblDoughShareUnit.AutoSize = true;
        lblDoughShareUnit.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblDoughShareUnit.Location = new Point(175, 99);
        lblDoughShareUnit.Name = "lblDoughShareUnit";
        lblDoughShareUnit.Size = new Size(17, 15);
        lblDoughShareUnit.TabIndex = 3;
        lblDoughShareUnit.Text = "%";
        // 
        // numDoughShare
        // 
        numDoughShare.DecimalPlaces = 2;
        numDoughShare.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        numDoughShare.Location = new Point(18, 94);
        numDoughShare.Name = "numDoughShare";
        numDoughShare.Size = new Size(145, 25);
        numDoughShare.TabIndex = 2;
        numDoughShare.Value = new decimal(new int[] { 55, 0, 0, 0 });
        // 
        // lblDoughShare
        // 
        lblDoughShare.AutoSize = true;
        lblDoughShare.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblDoughShare.Location = new Point(18, 70);
        lblDoughShare.Name = "lblDoughShare";
        lblDoughShare.Size = new Size(151, 15);
        lblDoughShare.TabIndex = 1;
        lblDoughShare.Text = "Массовая доля теста aт:";
        // 
        // lblDoughFormula
        // 
        lblDoughFormula.AutoSize = true;
        lblDoughFormula.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblDoughFormula.ForeColor = Color.FromArgb(65, 65, 65);
        lblDoughFormula.Location = new Point(18, 36);
        lblDoughFormula.Name = "lblDoughFormula";
        lblDoughFormula.Size = new Size(158, 19);
        lblDoughFormula.TabIndex = 0;
        lblDoughFormula.Text = "Pтлт = aт · Pтлп / 100";
        // 
        // grpFilling
        // 
        grpFilling.BackColor = Color.White;
        grpFilling.Controls.Add(lblCuttersCountResult);
        grpFilling.Controls.Add(lblCuttersCountCaption);
        grpFilling.Controls.Add(lblFillingLineResult);
        grpFilling.Controls.Add(lblFillingLineCaption);
        grpFilling.Controls.Add(lblFillingResults);
        grpFilling.Controls.Add(btnCalculateFilling);
        grpFilling.Controls.Add(lblCutterUnit);
        grpFilling.Controls.Add(numCutterProductivity);
        grpFilling.Controls.Add(lblCutterProductivity);
        grpFilling.Controls.Add(lblFillingShareResult);
        grpFilling.Controls.Add(lblFillingShareCaption);
        grpFilling.Controls.Add(lblFillingFormula);
        grpFilling.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        grpFilling.Location = new Point(710, 184);
        grpFilling.Name = "grpFilling";
        grpFilling.Size = new Size(320, 420);
        grpFilling.TabIndex = 4;
        grpFilling.TabStop = false;
        grpFilling.Text = "III. Линия подготовки фарша";
        // 
        // lblCuttersCountResult
        // 
        lblCuttersCountResult.AutoSize = true;
        lblCuttersCountResult.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
        lblCuttersCountResult.ForeColor = Color.FromArgb(20, 115, 64);
        lblCuttersCountResult.Location = new Point(18, 373);
        lblCuttersCountResult.Name = "lblCuttersCountResult";
        lblCuttersCountResult.Size = new Size(24, 25);
        lblCuttersCountResult.TabIndex = 11;
        lblCuttersCountResult.Text = "—";
        // 
        // lblCuttersCountCaption
        // 
        lblCuttersCountCaption.AutoSize = true;
        lblCuttersCountCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblCuttersCountCaption.Location = new Point(18, 351);
        lblCuttersCountCaption.Name = "lblCuttersCountCaption";
        lblCuttersCountCaption.Size = new Size(124, 15);
        lblCuttersCountCaption.TabIndex = 10;
        lblCuttersCountCaption.Text = "Количество куттеров:";
        // 
        // lblFillingLineResult
        // 
        lblFillingLineResult.AutoSize = true;
        lblFillingLineResult.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
        lblFillingLineResult.ForeColor = Color.FromArgb(20, 115, 64);
        lblFillingLineResult.Location = new Point(18, 313);
        lblFillingLineResult.Name = "lblFillingLineResult";
        lblFillingLineResult.Size = new Size(24, 25);
        lblFillingLineResult.TabIndex = 9;
        lblFillingLineResult.Text = "—";
        // 
        // lblFillingLineCaption
        // 
        lblFillingLineCaption.AutoSize = true;
        lblFillingLineCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblFillingLineCaption.Location = new Point(18, 291);
        lblFillingLineCaption.Name = "lblFillingLineCaption";
        lblFillingLineCaption.Size = new Size(161, 15);
        lblFillingLineCaption.TabIndex = 8;
        lblFillingLineCaption.Text = "Производительность линии:";
        // 
        // lblFillingResults
        // 
        lblFillingResults.AutoSize = true;
        lblFillingResults.ForeColor = Color.FromArgb(35, 64, 92);
        lblFillingResults.Location = new Point(18, 255);
        lblFillingResults.Name = "lblFillingResults";
        lblFillingResults.Size = new Size(86, 19);
        lblFillingResults.TabIndex = 7;
        lblFillingResults.Text = "Результаты";
        // 
        // btnCalculateFilling
        // 
        btnCalculateFilling.BackColor = Color.FromArgb(52, 120, 181);
        btnCalculateFilling.FlatAppearance.BorderSize = 0;
        btnCalculateFilling.FlatStyle = FlatStyle.Flat;
        btnCalculateFilling.ForeColor = Color.White;
        btnCalculateFilling.Location = new Point(18, 196);
        btnCalculateFilling.Name = "btnCalculateFilling";
        btnCalculateFilling.Size = new Size(284, 40);
        btnCalculateFilling.TabIndex = 6;
        btnCalculateFilling.Text = "Рассчитать часть III";
        btnCalculateFilling.UseVisualStyleBackColor = false;
        btnCalculateFilling.Click += btnCalculateFilling_Click;
        // 
        // lblCutterUnit
        // 
        lblCutterUnit.AutoSize = true;
        lblCutterUnit.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblCutterUnit.Location = new Point(175, 157);
        lblCutterUnit.Name = "lblCutterUnit";
        lblCutterUnit.Size = new Size(26, 15);
        lblCutterUnit.TabIndex = 5;
        lblCutterUnit.Text = "т/ч";
        // 
        // numCutterProductivity
        // 
        numCutterProductivity.DecimalPlaces = 3;
        numCutterProductivity.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        numCutterProductivity.Increment = new decimal(new int[] { 10, 0, 0, 196608 });
        numCutterProductivity.Location = new Point(18, 152);
        numCutterProductivity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numCutterProductivity.Name = "numCutterProductivity";
        numCutterProductivity.Size = new Size(145, 25);
        numCutterProductivity.TabIndex = 4;
        numCutterProductivity.Value = new decimal(new int[] { 25, 0, 0, 131072 });
        // 
        // lblCutterProductivity
        // 
        lblCutterProductivity.AutoSize = true;
        lblCutterProductivity.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblCutterProductivity.Location = new Point(18, 128);
        lblCutterProductivity.Name = "lblCutterProductivity";
        lblCutterProductivity.Size = new Size(195, 15);
        lblCutterProductivity.TabIndex = 3;
        lblCutterProductivity.Text = "Производительность куттера pк:";
        // 
        // lblFillingShareResult
        // 
        lblFillingShareResult.AutoSize = true;
        lblFillingShareResult.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        lblFillingShareResult.ForeColor = Color.FromArgb(35, 64, 92);
        lblFillingShareResult.Location = new Point(18, 94);
        lblFillingShareResult.Name = "lblFillingShareResult";
        lblFillingShareResult.Size = new Size(22, 21);
        lblFillingShareResult.TabIndex = 2;
        lblFillingShareResult.Text = "—";
        // 
        // lblFillingShareCaption
        // 
        lblFillingShareCaption.AutoSize = true;
        lblFillingShareCaption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblFillingShareCaption.Location = new Point(18, 70);
        lblFillingShareCaption.Name = "lblFillingShareCaption";
        lblFillingShareCaption.Size = new Size(163, 15);
        lblFillingShareCaption.TabIndex = 1;
        lblFillingShareCaption.Text = "Массовая доля фарша aф:";
        // 
        // lblFillingFormula
        // 
        lblFillingFormula.AutoSize = true;
        lblFillingFormula.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblFillingFormula.ForeColor = Color.FromArgb(65, 65, 65);
        lblFillingFormula.Location = new Point(18, 36);
        lblFillingFormula.Name = "lblFillingFormula";
        lblFillingFormula.Size = new Size(220, 19);
        lblFillingFormula.TabIndex = 0;
        lblFillingFormula.Text = "Pтлф = (100 − aт) · Pтлп / 100";
        // 
        // btnCalculateAll
        // 
        btnCalculateAll.BackColor = Color.FromArgb(20, 115, 64);
        btnCalculateAll.FlatAppearance.BorderSize = 0;
        btnCalculateAll.FlatStyle = FlatStyle.Flat;
        btnCalculateAll.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnCalculateAll.ForeColor = Color.White;
        btnCalculateAll.Location = new Point(710, 622);
        btnCalculateAll.Name = "btnCalculateAll";
        btnCalculateAll.Size = new Size(195, 43);
        btnCalculateAll.TabIndex = 5;
        btnCalculateAll.Text = "Рассчитать всё";
        btnCalculateAll.UseVisualStyleBackColor = false;
        btnCalculateAll.Click += btnCalculateAll_Click;
        // 
        // btnClear
        // 
        btnClear.BackColor = Color.FromArgb(105, 105, 105);
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        btnClear.ForeColor = Color.White;
        btnClear.Location = new Point(920, 622);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(110, 43);
        btnClear.TabIndex = 6;
        btnClear.Text = "Очистить";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += btnClear_Click;
        // 
        // lblFooter
        // 
        lblFooter.AutoSize = true;
        lblFooter.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblFooter.ForeColor = Color.DimGray;
        lblFooter.Location = new Point(20, 637);
        lblFooter.Name = "lblFooter";
        lblFooter.Size = new Size(529, 15);
        lblFooter.TabIndex = 7;
        lblFooter.Text = "Количество оборудования рассчитывается с округлением результата до целого вверх.";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1050, 683);
        Controls.Add(lblFooter);
        Controls.Add(btnClear);
        Controls.Add(btnCalculateAll);
        Controls.Add(grpFilling);
        Controls.Add(grpDough);
        Controls.Add(grpDumplings);
        Controls.Add(grpCommonData);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Пельменный цех — расчёт оборудования";
        grpCommonData.ResumeLayout(false);
        grpCommonData.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numShiftHours).EndInit();
        ((System.ComponentModel.ISupportInitialize)numDailyOutput).EndInit();
        grpDumplings.ResumeLayout(false);
        grpDumplings.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numDumplingMachineProductivity).EndInit();
        grpDough.ResumeLayout(false);
        grpDough.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numMixerProductivity).EndInit();
        ((System.ComponentModel.ISupportInitialize)numDoughShare).EndInit();
        grpFilling.ResumeLayout(false);
        grpFilling.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numCutterProductivity).EndInit();
        ResumeLayout(false);
        PerformLayout();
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
