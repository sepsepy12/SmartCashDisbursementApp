using System;
using System.IO.Ports;

namespace SmartCashDisbursementApp
{
    internal sealed class ArduinoRfidReader : IDisposable
    {
        private readonly SerialPort serialPort;
        internal static ArduinoRfidReader Shared { get; } = new ArduinoRfidReader();

        internal event Action<string>? CardScanned;

        private ArduinoRfidReader()
        {
            string portName = Environment.GetEnvironmentVariable("SMARTCASH_RFID_PORT");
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
            if (!serialPort.IsOpen)
                serialPort.Open();
        }

        private void SerialPort_DataReceived(object? sender, SerialDataReceivedEventArgs e)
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
            }
            catch (InvalidOperationException)
            {
            }
            catch (IOException)
            {
            }
        }

        public void Dispose()
        {
            serialPort.DataReceived -= SerialPort_DataReceived;
            if (serialPort.IsOpen)
                serialPort.Close();
            serialPort.Dispose();
        }
    }
}