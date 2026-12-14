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
                        string line = serialPort.ReadLine();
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