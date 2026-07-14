using System.IO.Ports;

namespace LactoSurControl_web.Services
{
    public class SerialPortService
    {
        private SerialPort? _serialPort;

        public bool IsConnected =>
            _serialPort != null && _serialPort.IsOpen;


        public bool Connect(string portName, int baudRate)
        {
            try
            {
                if (IsConnected)
                {
                    Disconnect();
                }


                _serialPort = new SerialPort(
                    portName,
                    baudRate,
                    Parity.None,
                    8,
                    StopBits.One
                );


                _serialPort.Open();

                return true;
            }
            catch
            {
                return false;
            }
        }


        public bool Disconnect()
        {
            try
            {
                if (_serialPort != null &&
                    _serialPort.IsOpen)
                {
                    _serialPort.Close();
                }


                _serialPort?.Dispose();

                _serialPort = null;

                return true;
            }
            catch
            {
                return false;
            }
        }


        public SerialPort? GetPort()
        {
            return _serialPort;
        }
    }
}
