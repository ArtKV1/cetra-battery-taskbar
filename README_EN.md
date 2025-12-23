# Asus Battery Status On Panel

en English | [🇷🇺 Русский](README_RU.md)

---

### Description

**Asus Battery Status On Panel** is a Windows application that displays the battery level of **ASUS ROG Cetra True Wireless** headphones directly on the taskbar as an overlay.

The application displays:
- **L** — left earbud battery level
- **R** — right earbud battery level
- **Case** — charging case battery level
- **⚡** — charging indicator (displayed when the device is charging)

### Features

- ✅ Display battery level of all headphone components (left, right, case)
- ✅ Charging status indication
- ✅ Semi-transparent overlay on the taskbar
- ✅ Does not appear in Windows task list

### Requirements

- Windows 10/11
- .NET 10.0 Runtime
- ASUS ROG Cetra True Wireless headphones (connected via 2.4 GHz dongle)

### Usage

1. Connect ASUS ROG Cetra True Wireless headphones to your computer via 2.4 GHz dongle
2. Run the `AsusBatteryStatusOnPanel.exe` application
3. A battery status overlay will appear on the taskbar

### Technical Details

The application uses the HID (Human Interface Device) protocol to read battery status data directly from the device. It connects to the ASUS device (Vendor ID: 0x0B05) and reads battery status reports.

