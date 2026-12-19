using System;
using System.IO;
using System.IO.Ports;

namespace SmartCashDisbursementApp
{
    internal sealed class ArduinoRfidReader : IDisposable
    {
        private readonly SerialPort serialPort;
        private readonly object readLock = new();
        private bool disposed;

        internal static ArduinoRfidReader Shared { get; } = new ArduinoRfidReader();

        internal event Action<string>? CardScanned;
        internal event Action<char>? KeyPressed;

        private ArduinoRfidReader()
        {
            string? portName = Environment.GetEnvironmentVariable("SMARTCASH_RFID_PORT");
            if (string.IsNullOrWhiteSpace(portName))
                portName = "COM15";

            serialPort = new SerialPort(portName, 9600)
            {
                NewLine = "\n",
                ReadTimeout = 1000
            };
            serialPort.DataReceived += SerialPort_DataReceived;
        }

        internal string PortName => serialPort.PortName;
        internal bool IsOpen => serialPort.IsOpen;

        internal void Open()
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (!serialPort.IsOpen)
                serialPort.Open();
        }

        private void SerialPort_DataReceived(object? sender, SerialDataReceivedEventArgs e)
        {
            lock (readLock)
            {
                if (disposed || !serialPort.IsOpen)
                    return;

                while (serialPort.BytesToRead > 0)
                {
                    try
                    {
                        string line = serialPort.ReadLine().Trim();

                        // Keypad messages use an explicit prefix so they can never
                        // be mistaken for RFID UIDs.
                        if (line.StartsWith("KEY:", StringComparison.OrdinalIgnoreCase))
                        {
                            string keyText = line.Substring(4).Trim();
                            if (keyText.Length == 1 && IsSupportedKey(keyText[0]))
                                KeyPressed?.Invoke(keyText[0]);

                            continue;
                        }

                        // Keep accepting the existing raw RFID UID format.
                        string uid = RfidUidNormalizer.Normalize(line);
                        if (RfidUidNormalizer.IsValid(uid))
                            CardScanned?.Invoke(uid);
                    }
                    catch (TimeoutException)
                    {
                        return;
                    }
                    catch (ObjectDisposedException)
                    {
                        return;
                    }
                    catch (InvalidOperationException)
                    {
                        return;
                    }
                    catch (IOException)
                    {
                        return;
                    }
                }
            }
        }

        private static bool IsSupportedKey(char key)
        {
            return (key >= '0' && key <= '9')
                || key == 'A'
                || key == 'B'
                || key == 'C'
                || key == 'D'
                || key == '*'
                || key == '#';
        }

        public void Dispose()
        {
            lock (readLock)
            {
                if (disposed)
                    return;

                disposed = true;
                serialPort.DataReceived -= SerialPort_DataReceived;
                if (serialPort.IsOpen)
                    serialPort.Close();
                serialPort.Dispose();
            }
        }
    }
}