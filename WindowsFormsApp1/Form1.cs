using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        #region Часть I — общие данные и линия изготовления пельменей

        // Pтлп = Qсут / (2 * t), поскольку мини-цех работает в две смены.
        private bool TryGetDumplingLineProductivity(out decimal lineProductivity)
        {
            lineProductivity = 0;

            decimal dailyOutput = numDailyOutput.Value;
            decimal shiftHours = numShiftHours.Value;

            if (dailyOutput <= 0)
            {
                ShowInputError(
                    "Введите суточную выработку больше нуля.",
                    numDailyOutput);
                return false;
            }

            if (shiftHours <= 0)
            {
                ShowInputError(
                    "Введите продолжительность смены больше нуля.",
                    numShiftHours);
                return false;
            }

            lineProductivity = dailyOutput / (2m * shiftHours);
            return true;
        }

        // Общая формула n = Pтл / pм с округлением вверх.
        private int CalculateMachineCount(
            decimal lineProductivity,
            decimal machineProductivity)
        {
            return (int)Math.Ceiling(lineProductivity / machineProductivity);
        }

        private bool CalculateDumplingLine()
        {
            decimal lineProductivity;

            if (!TryGetDumplingLineProductivity(out lineProductivity))
            {
                return false;
            }

            decimal machineProductivity =
                numDumplingMachineProductivity.Value;

            if (machineProductivity <= 0)
            {
                ShowInputError(
                    "Введите производительность пельменного автомата больше нуля.",
                    numDumplingMachineProductivity);
                return false;
            }

            int machineCount = CalculateMachineCount(
                lineProductivity,
                machineProductivity);

            lblDumplingLineResult.Text =
                lineProductivity.ToString("0.###") + " т/ч";

            lblDumplingMachinesResult.Text =
                machineCount + " шт.";

            return true;
        }


        private void btnCalculateDumplings_Click(
            object sender,
            EventArgs e)
        {
            CalculateDumplingLine();
        }

        private void ShowInputError(string message, Control control)
        {
            MessageBox.Show(
                message,
                "Ошибка исходных данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            control.Focus();
        }

        #endregion

        private void btnCalculateDough_Click_1(object sender, EventArgs e)
        {

        }

        private void btnCalculateAll_Click_1(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
