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

        #region Части II и III — подготовка теста и фарша

        private bool CalculateDoughLine()
        {
            decimal dumplingLineProductivity;

            if (!TryGetDumplingLineProductivity(
                    out dumplingLineProductivity))
            {
                return false;
            }

            decimal doughShare = numDoughShare.Value;
            decimal mixerProductivity = numMixerProductivity.Value;

            if (doughShare <= 0 || doughShare >= 100)
            {
                ShowInputError(
                    "Массовая доля теста должна быть больше 0 и меньше 100 процентов.",
                    numDoughShare);
                return false;
            }

            if (mixerProductivity <= 0)
            {
                ShowInputError(
                    "Введите производительность тестомесильной машины больше нуля.",
                    numMixerProductivity);
                return false;
            }

            // Pтлт = aт * Pтлп / 100.
            decimal doughLineProductivity =
                doughShare * dumplingLineProductivity / 100m;

            int mixerCount = CalculateMachineCount(
                doughLineProductivity,
                mixerProductivity);

            lblDoughLineResult.Text =
                doughLineProductivity.ToString("0.###") + " т/ч";

            lblMixersCountResult.Text = mixerCount + " шт.";
            return true;
        }

        private bool CalculateFillingLine()
        {
            decimal dumplingLineProductivity;

            if (!TryGetDumplingLineProductivity(
                    out dumplingLineProductivity))
            {
                return false;
            }

            decimal doughShare = numDoughShare.Value;
            decimal cutterProductivity = numCutterProductivity.Value;

            if (doughShare <= 0 || doughShare >= 100)
            {
                ShowInputError(
                    "Массовая доля теста должна быть больше 0 и меньше 100 процентов.",
                    numDoughShare);
                return false;
            }

            if (cutterProductivity <= 0)
            {
                ShowInputError(
                    "Введите производительность куттера больше нуля.",
                    numCutterProductivity);
                return false;
            }

            // aф = 100 - aт.
            decimal fillingShare = 100m - doughShare;

            // Pтлф = aф * Pтлп / 100.
            decimal fillingLineProductivity =
                fillingShare * dumplingLineProductivity / 100m;

            int cutterCount = CalculateMachineCount(
                fillingLineProductivity,
                cutterProductivity);

            lblFillingShareResult.Text =
                fillingShare.ToString("0.##") + " %";

            lblFillingLineResult.Text =
                fillingLineProductivity.ToString("0.###") + " т/ч";

            lblCuttersCountResult.Text = cutterCount + " шт.";
            return true;
        }

        private void btnCalculateDough_Click(
            object sender,
            EventArgs e)
        {
            CalculateDoughLine();
        }

        private void btnCalculateFilling_Click(
            object sender,
            EventArgs e)
        {
            CalculateFillingLine();
        }

        private void btnCalculateAll_Click(
            object sender,
            EventArgs e)
        {
            if (!CalculateDumplingLine())
            {
                return;
            }

            if (!CalculateDoughLine())
            {
                return;
            }

            CalculateFillingLine();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            numDailyOutput.Value = 0;
            numShiftHours.Value = 0;
            numDumplingMachineProductivity.Value = 0;
            numDoughShare.Value = 0;
            numMixerProductivity.Value = 0;
            numCutterProductivity.Value = 0;

            lblDumplingLineResult.Text = "—";
            lblDumplingMachinesResult.Text = "—";
            lblDoughLineResult.Text = "—";
            lblMixersCountResult.Text = "—";
            lblFillingShareResult.Text = "—";
            lblFillingLineResult.Text = "—";
            lblCuttersCountResult.Text = "—";

            numDailyOutput.Focus();
        }

        #endregion

        private void btnCalculateDough_Click_1(object sender, EventArgs e)
        {

        }

        private void btnCalculateAll_Click_1(object sender, EventArgs e)
        {

        }
    }
}
