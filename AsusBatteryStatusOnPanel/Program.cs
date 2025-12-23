using System.Threading.Tasks;

namespace AsusBatteryStatusOnPanel;

class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        var form = new TaskbarTextForm();
        form.UpdateText($"L: 0% | R: 0% | Case: 0%");

        using var battery = new AsusCetraBattery();

        bool reading = false;

        var timer = new System.Windows.Forms.Timer();
        timer.Interval = 1000;
        timer.Tick += (s, e) =>
        {
            if (reading) return;

            reading = true;

            Task.Run(() =>
            {
                try
                {
                    var (left, right, @case, chargeStatus, isCaseCharging) = battery.Read();

                    string F(int v) => v < 0 ? "--" : $"{v}%";

                    string FormatBattery(string label, int value, bool charging, bool addSpace = true)
                    {
                        var suffix = charging ? "⚡" : "";
                        var space = addSpace ? "| " : "";
                        return $"{label}: {F(value)}{suffix}{space}";
                    }

                    string leftText() => FormatBattery("L", left, chargeStatus == 1 || chargeStatus == 17);
                    string rightText() => FormatBattery("R", right, chargeStatus >= 16);
                    string caseText() => FormatBattery("Case", @case, isCaseCharging, false);

                    form.UpdateText(leftText() + rightText() + caseText());
                }
                finally
                {
                    reading = false;
                }
            });
        };
        timer.Start();

        var timer2 = new System.Windows.Forms.Timer();
        timer2.Interval = 500;
        timer2.Tick += (s, e) =>
        {
            form.EnsureTopMost();
        };
        timer2.Start();

        form.FormClosed += (s, e) =>
        {
            timer.Stop();
            timer.Dispose();
            timer2.Stop();
            timer2.Dispose();
        };

        Application.Run(form);
    }
}