namespace AsusBatteryStatusOnPanel;

using HidLibrary;

public class AsusCetraBattery : IDisposable
{
    private readonly HidDevice _device;
    private bool _disposed = false;

    private byte _left = 0;
    private byte _right = 0;
    private byte _case = 0;
    private byte _chargeStatus = 0;
    private bool _isCaseCharging = false;

    public AsusCetraBattery()
    {
        _device = HidDevices
            .Enumerate(0x0B05)
            .First(d => d.Capabilities.InputReportByteLength == 64);

        _device.OpenDevice();
    }

    public (byte Left, byte Right, byte Case, byte ChargeStatus, bool isCaseCharging) Read()
    {
        if (_disposed)
            return (_left, _right, _case, _chargeStatus, _isCaseCharging);

        var start = Environment.TickCount;
        HidDeviceData report = _device.Read();

        if (report.Status != HidDeviceData.ReadStatus.Success && report.Data == null)
            return (_left, _right, _case, _chargeStatus, _isCaseCharging);

        byte reportId = report.Data[0];
        byte reportId2 = report.Data[1];
        byte reportId3 = report.Data[2];

        if (reportId != 0xCC || reportId2 != 0x12 || reportId3 != 0x9)
        {
            if (reportId3 == 0x8)
            {
                _chargeStatus = report.Data[5];

                if (report.Data[6] != 0)
                    _isCaseCharging = true;
                else
                    _isCaseCharging = false;

            }
            return (_left, _right, _case, _chargeStatus, _isCaseCharging);
        }

        _left = report.Data[5];
        _right = report.Data[6];
        _case = report.Data[7];

        return (_left, _right, _case, _chargeStatus, _isCaseCharging);
    }


    public void Dispose()
    {
        if (!_disposed)
        {
            _device?.CloseDevice();
            _disposed = true;
        }
    }
}
