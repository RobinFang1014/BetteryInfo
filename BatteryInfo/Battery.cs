using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BatteryInfo
{
    public class BatteryInformation
    {
        public uint CurrentCapacity { get; set; }
        public int DesignedMaxCapacity { get; set; }
        public int FullChargeCapacity { get; set; }
        public uint Voltage { get; set; }
        public int DischargeRate { get; set; }
        public Win32.POWER_STATE PowerStatus { get; set; }
        public string DeviceName { get; set; }
        public string ManufactureName { get; set; }
        public string SerialNumber { get; set; }
    }

    public static class BatteryInfo
    {
        private static Dictionary<int, BatteryInformation> _batlist = null;
        private static Dictionary<int, IntPtr> BatteryHandleList = null;
        public  static Dictionary<int ,BatteryInformation> BATList { get { return _batlist; } }

        private static Win32.BATTERY_QUERY_INFORMATION queryInformation = new Win32.BATTERY_QUERY_INFORMATION();
        private static Win32.BATTERY_INFORMATION batteryInformation = new Win32.BATTERY_INFORMATION();
        private static Win32.BATTERY_WAIT_STATUS batteryWaitStatus = new Win32.BATTERY_WAIT_STATUS();        
        private static Win32.BATTERY_STATUS batteryStatus = new Win32.BATTERY_STATUS();

        private static IntPtr deviceHandle = IntPtr.Zero;
        private static IntPtr queryInfoPointer = IntPtr.Zero;
        private static IntPtr batteryInfoPointer = IntPtr.Zero;
        private static IntPtr batteryWaitStatusPointer = IntPtr.Zero;
        private static IntPtr batteryStatusPointer = IntPtr.Zero;
        private static IntPtr DeviceNamePointer = IntPtr.Zero;
        private static IntPtr ManufactureNamePointer = IntPtr.Zero;
        private static IntPtr SerialNumberPointer = IntPtr.Zero;

        public static bool InitBattery () {
            _batlist = new Dictionary<int, BatteryInformation>();
            BatteryHandleList = new Dictionary<int, IntPtr>();
            if (BatteryHandleList == null || _batlist == null) 
            {
                return false;
            }
            deviceHandle = SetupDiGetClassDevs( Win32.GUID_DEVCLASS_BATTERY, Win32.DEVICE_GET_CLASS_FLAGS.DIGCF_PRESENT | Win32.DEVICE_GET_CLASS_FLAGS.DIGCF_DEVICEINTERFACE);

            if (deviceHandle == IntPtr.Zero)
            {
                return false;
            }

            Win32.SP_DEVICE_INTERFACE_DATA deviceInterfaceData = new Win32.SP_DEVICE_INTERFACE_DATA();
            deviceInterfaceData.CbSize = Marshal.SizeOf(deviceInterfaceData);
            for (int ii = 0;
                SetupDiEnumDeviceInterfaces(deviceHandle, Win32.GUID_DEVCLASS_BATTERY, ii, ref deviceInterfaceData);
                ii++) 
            {
                Win32.SP_DEVICE_INTERFACE_DETAIL_DATA deviceDetailData = new Win32.SP_DEVICE_INTERFACE_DETAIL_DATA();
                deviceDetailData.CbSize = (IntPtr.Size == 8) ? 8 : 4 + Marshal.SystemDefaultCharSize;

                SetupDiGetDeviceInterfaceDetail(deviceHandle, ref deviceInterfaceData, ref deviceDetailData, Win32.DEVICE_INTERFACE_BUFFER_SIZE);

                IntPtr batteryHandle = CreateFile(deviceDetailData.DevicePath, FileAccess.ReadWrite, FileShare.ReadWrite, FileMode.Open, Win32.FILE_ATTRIBUTES.Normal);

                BatteryHandleList.Add(ii, batteryHandle);
            
            }
            int queryInfoSize = Marshal.SizeOf(queryInformation);
            queryInfoPointer = Marshal.AllocHGlobal(queryInfoSize);

            int deviceStrSize = 2048;
            DeviceNamePointer = Marshal.AllocHGlobal(deviceStrSize);

            int manufStrSize = 2048;
            ManufactureNamePointer = Marshal.AllocHGlobal(manufStrSize);

            int serialStrSize = 2048;
            SerialNumberPointer = Marshal.AllocHGlobal(serialStrSize);

            int batteryInfoSize = Marshal.SizeOf(batteryInformation);
            batteryInfoPointer = Marshal.AllocHGlobal(batteryInfoSize);

            int waitStatusSize = Marshal.SizeOf(batteryWaitStatus);
            batteryWaitStatusPointer = Marshal.AllocHGlobal(waitStatusSize);

            int batteryStatusSize = Marshal.SizeOf(batteryStatus);
            batteryStatusPointer = Marshal.AllocHGlobal(batteryStatusSize);

            return true;
        }

        public static int Refresh() {

            if (BatteryHandleList != null && BatteryHandleList.Count > 0)
            {
                for (int ii = 0; ii < BatteryHandleList.Count; ii++)
                {
                    if (BatteryHandleList[ii] == IntPtr.Zero) { return 0xF; }

                    BatteryInformation container = new BatteryInformation();
                    //
                    // IOCTL_BATTERY_QUERY_INFORMATION (BatteryTag)
                    //
                    try
                    {
                        DeviceIoControl(BatteryHandleList[ii], Win32.IOCTL_BATTERY_QUERY_TAG, ref queryInformation.BatteryTag);
                    } 
                    catch (Exception e)
                    {
                        continue; 
                    }
                    //
                    // IOCTL_BATTERY_QUERY_INFORMATION (Device Name)
                    //
                    queryInformation.InformationLevel = Win32.BATTERY_QUERY_INFORMATION_LEVEL.BatteryDeviceName;

                    Marshal.StructureToPtr(queryInformation, queryInfoPointer, false);

                    DeviceIoControl(BatteryHandleList[ii], Win32.IOCTL_BATTERY_QUERY_INFORMATION, queryInfoPointer, Marshal.SizeOf(queryInformation), DeviceNamePointer, 2048);

                    container.DeviceName = Marshal.PtrToStringUni(DeviceNamePointer);
                    //
                    // IOCTL_BATTERY_QUERY_INFORMATION (Manufautre Name)
                    //
                    queryInformation.InformationLevel = Win32.BATTERY_QUERY_INFORMATION_LEVEL.BatteryManufactureName;

                    Marshal.StructureToPtr(queryInformation, queryInfoPointer, false);

                    DeviceIoControl(BatteryHandleList[ii], Win32.IOCTL_BATTERY_QUERY_INFORMATION, queryInfoPointer, Marshal.SizeOf(queryInformation), ManufactureNamePointer, 2048);

                    container.ManufactureName = Marshal.PtrToStringUni(ManufactureNamePointer);
                    //
                    // IOCTL_BATTERY_QUERY_INFORMATION (Serial Number)
                    //
                    queryInformation.InformationLevel = Win32.BATTERY_QUERY_INFORMATION_LEVEL.BatterySerialNumber;

                    Marshal.StructureToPtr(queryInformation, queryInfoPointer, false);

                    DeviceIoControl(BatteryHandleList[ii], Win32.IOCTL_BATTERY_QUERY_INFORMATION, queryInfoPointer, Marshal.SizeOf(queryInformation), SerialNumberPointer, 2048);

                    container.SerialNumber = Marshal.PtrToStringUni(SerialNumberPointer);
                    //
                    // IOCTL_BATTERY_QUERY_INFORMATION (BatteryInformation)
                    //                
                    queryInformation.InformationLevel = Win32.BATTERY_QUERY_INFORMATION_LEVEL.BatteryInformation;

                    Marshal.StructureToPtr(queryInformation, queryInfoPointer, false);

                    Marshal.StructureToPtr(batteryInformation, batteryInfoPointer, false);

                    DeviceIoControl(BatteryHandleList[ii], Win32.IOCTL_BATTERY_QUERY_INFORMATION, queryInfoPointer, Marshal.SizeOf(queryInformation), batteryInfoPointer, Marshal.SizeOf(batteryInformation));

                    batteryInformation = (Win32.BATTERY_INFORMATION)Marshal.PtrToStructure(batteryInfoPointer, typeof(Win32.BATTERY_INFORMATION));

                    container.DesignedMaxCapacity = batteryInformation.DesignedCapacity;

                    container.FullChargeCapacity = batteryInformation.FullChargedCapacity;
                    //
                    //  IOCTL_BATTERY_QUERY_STATUS
                    //
                    batteryWaitStatus.BatteryTag = queryInformation.BatteryTag;

                    Marshal.StructureToPtr(batteryWaitStatus, batteryWaitStatusPointer, false);

                    Marshal.StructureToPtr(batteryStatus, batteryStatusPointer, false);

                    DeviceIoControl(BatteryHandleList[ii], Win32.IOCTL_BATTERY_QUERY_STATUS, batteryWaitStatusPointer, Marshal.SizeOf(batteryWaitStatus), batteryStatusPointer, Marshal.SizeOf(batteryStatus));

                    batteryStatus = (Win32.BATTERY_STATUS)Marshal.PtrToStructure(batteryStatusPointer, typeof(Win32.BATTERY_STATUS));

                    container.CurrentCapacity = batteryStatus.Capacity;

                    container.Voltage = batteryStatus.Voltage;

                    container.DischargeRate = batteryStatus.Rate;

                    container.PowerStatus = batteryStatus.PowerState;

                    if (_batlist != null)
                    {
                        if (_batlist.Count < BatteryHandleList.Count && !(_batlist.ContainsKey(ii)))
                        {
                            _batlist.Add(ii, container);
                        }
                        else
                        {
                            if (_batlist.ContainsKey(ii))
                            {
                                _batlist[ii] = container;

                            }
                        }
                    }
                }
            }
            return 0;
        }

        public static bool CloseBattery() {
            if (_batlist != null)
            {
                _batlist.Clear();
                _batlist = null;
            }
            if (BatteryHandleList != null && BatteryHandleList.Count > 0) 
            {
                for (int ii = 0; ii < BatteryHandleList.Count; ii++ )
                {
                    Win32.CloseHandle(BatteryHandleList[ii]);
                }
                BatteryHandleList.Clear();
            }
            Win32.SetupDiDestroyDeviceInfoList(deviceHandle);
            if (queryInfoPointer != IntPtr.Zero) {
                Marshal.FreeHGlobal(queryInfoPointer);
            }
            if (batteryInfoPointer != null) {
                Marshal.FreeHGlobal(batteryInfoPointer);
            }
            if (batteryWaitStatusPointer != null) {
                Marshal.FreeHGlobal(batteryWaitStatusPointer);
            }
            if (batteryStatusPointer != null) {
                Marshal.FreeHGlobal(batteryStatusPointer);
            }
            if (DeviceNamePointer != null) {
                Marshal.FreeHGlobal(DeviceNamePointer);
            }
            if (ManufactureNamePointer != null) {
                Marshal.FreeHGlobal(ManufactureNamePointer);
            }
            if (SerialNumberPointer != null) {
                Marshal.FreeHGlobal(SerialNumberPointer);
            }
            return true;
        }

        /*
        public static List<BatteryInformation> GetBatteryInformation()
        {
            List<BatteryInformation> BatteryItem = new List<BatteryInformation>();

            //IntPtr deviceDataPointer = IntPtr.Zero;
            IntPtr queryInfoPointer = IntPtr.Zero;
            IntPtr batteryInfoPointer = IntPtr.Zero;
            IntPtr batteryWaitStatusPointer = IntPtr.Zero;
            IntPtr batteryStatusPointer = IntPtr.Zero;
            IntPtr ManufactureNamePointer = IntPtr.Zero;
            IntPtr SerialNumberPointer = IntPtr.Zero;
            
            // One More Baterry mount on same class guid
            IntPtr deviceHandle = SetupDiGetClassDevs(
            Win32.GUID_DEVCLASS_BATTERY, Win32.DEVICE_GET_CLASS_FLAGS.DIGCF_PRESENT | Win32.DEVICE_GET_CLASS_FLAGS.DIGCF_DEVICEINTERFACE);

            if (deviceHandle == IntPtr.Zero)
            {
                return null;
            }

            Win32.SP_DEVICE_INTERFACE_DATA deviceInterfaceData = new Win32.SP_DEVICE_INTERFACE_DATA();
            deviceInterfaceData.CbSize = Marshal.SizeOf(deviceInterfaceData);
            for (int ii = 0;
                SetupDiEnumDeviceInterfaces(deviceHandle, Win32.GUID_DEVCLASS_BATTERY, ii, ref deviceInterfaceData);
                ii++)
            {

                //deviceDataPointer = Marshal.AllocHGlobal(Win32.DEVICE_INTERFACE_BUFFER_SIZE);
                //Win32.SP_DEVICE_INTERFACE_DETAIL_DATA deviceDetailData =
                //    (Win32.SP_DEVICE_INTERFACE_DETAIL_DATA)Marshal.PtrToStructure(deviceDataPointer, typeof(Win32.SP_DEVICE_INTERFACE_DETAIL_DATA));

                //toggle these two and see if naything changes... ^^^^^^^^^^^^
                Win32.SP_DEVICE_INTERFACE_DETAIL_DATA deviceDetailData = new Win32.SP_DEVICE_INTERFACE_DETAIL_DATA();
                deviceDetailData.CbSize = (IntPtr.Size == 8) ? 8 : 4 + Marshal.SystemDefaultCharSize;

                SetupDiGetDeviceInterfaceDetail(deviceHandle, ref deviceInterfaceData, ref deviceDetailData, Win32.DEVICE_INTERFACE_BUFFER_SIZE);

                IntPtr batteryHandle = CreateFile(deviceDetailData.DevicePath, FileAccess.ReadWrite, FileShare.ReadWrite, FileMode.Open, Win32.FILE_ATTRIBUTES.Normal);

                try
                {
                    //
                    // IOCTL_BATTERY_QUERY_INFORMATION (BatteryTag)
                    //

                    Win32.BATTERY_QUERY_INFORMATION queryInformation = new Win32.BATTERY_QUERY_INFORMATION();

                    DeviceIoControl(batteryHandle, Win32.IOCTL_BATTERY_QUERY_TAG, ref queryInformation.BatteryTag);

                    //
                    // IOCTL_BATTERY_QUERY_INFORMATION (Manufautre Name)
                    //

                    queryInformation.InformationLevel = Win32.BATTERY_QUERY_INFORMATION_LEVEL.BatteryManufactureName;

                    int queryInfoSize = Marshal.SizeOf(queryInformation);
                    queryInfoPointer = Marshal.AllocHGlobal(queryInfoSize);
                    Marshal.StructureToPtr(queryInformation, queryInfoPointer, false);

                    int manufStrSize = 2048;
                    ManufactureNamePointer = Marshal.AllocHGlobal(manufStrSize);

                    DeviceIoControl(batteryHandle, Win32.IOCTL_BATTERY_QUERY_INFORMATION, queryInfoPointer, queryInfoSize, ManufactureNamePointer, manufStrSize);

                    string Manufacture = Marshal.PtrToStringUni(ManufactureNamePointer);

                    //
                    // IOCTL_BATTERY_QUERY_INFORMATION (Serial Number)
                    //
                    queryInformation.InformationLevel = Win32.BATTERY_QUERY_INFORMATION_LEVEL.BatterySerialNumber;
                    Marshal.StructureToPtr(queryInformation, queryInfoPointer, false);

                    int serialStrSize = 2048;
                    SerialNumberPointer = Marshal.AllocHGlobal(serialStrSize);

                    DeviceIoControl(batteryHandle, Win32.IOCTL_BATTERY_QUERY_INFORMATION, queryInfoPointer, queryInfoSize, SerialNumberPointer, serialStrSize);

                    string SerialNumber = Marshal.PtrToStringUni(SerialNumberPointer);

                    //
                    // IOCTL_BATTERY_QUERY_INFORMATION (BatteryInformation)
                    //                
                    Win32.BATTERY_INFORMATION batteryInformation = new Win32.BATTERY_INFORMATION();
                    queryInformation.InformationLevel = Win32.BATTERY_QUERY_INFORMATION_LEVEL.BatteryInformation;
                    Marshal.StructureToPtr(queryInformation, queryInfoPointer, false);

                    int batteryInfoSize = Marshal.SizeOf(batteryInformation);

                    batteryInfoPointer = Marshal.AllocHGlobal(batteryInfoSize);
                    Marshal.StructureToPtr(batteryInformation, batteryInfoPointer, false);

                    DeviceIoControl(batteryHandle, Win32.IOCTL_BATTERY_QUERY_INFORMATION, queryInfoPointer, queryInfoSize, batteryInfoPointer, batteryInfoSize);

                    Win32.BATTERY_INFORMATION updatedBatteryInformation =
                        (Win32.BATTERY_INFORMATION)Marshal.PtrToStructure(batteryInfoPointer, typeof(Win32.BATTERY_INFORMATION));

                    //
                    //  IOCTL_BATTERY_QUERY_STATUS
                    //

                    Win32.BATTERY_WAIT_STATUS batteryWaitStatus = new Win32.BATTERY_WAIT_STATUS();
                    batteryWaitStatus.BatteryTag = queryInformation.BatteryTag;

                    Win32.BATTERY_STATUS batteryStatus = new Win32.BATTERY_STATUS();

                    int waitStatusSize = Marshal.SizeOf(batteryWaitStatus);
                    int batteryStatusSize = Marshal.SizeOf(batteryStatus);

                    batteryWaitStatusPointer = Marshal.AllocHGlobal(waitStatusSize);
                    Marshal.StructureToPtr(batteryWaitStatus, batteryWaitStatusPointer, false);

                    batteryStatusPointer = Marshal.AllocHGlobal(batteryStatusSize);
                    Marshal.StructureToPtr(batteryStatus, batteryStatusPointer, false);

                    DeviceIoControl(batteryHandle, Win32.IOCTL_BATTERY_QUERY_STATUS, batteryWaitStatusPointer, waitStatusSize, batteryStatusPointer, batteryStatusSize);

                    Win32.BATTERY_STATUS updatedStatus =
                        (Win32.BATTERY_STATUS)Marshal.PtrToStructure(batteryStatusPointer, typeof(Win32.BATTERY_STATUS));

                    //
                    //
                    //
                    
                    BatteryItem.Add(new BatteryInformation()
                    {
                        DesignedMaxCapacity = updatedBatteryInformation.DesignedCapacity,
                        FullChargeCapacity = updatedBatteryInformation.FullChargedCapacity,
                        CurrentCapacity = updatedStatus.Capacity,
                        Voltage = updatedStatus.Voltage,
                        DischargeRate = updatedStatus.Rate,
                        PowerStatus = updatedStatus.PowerState,
                        ManufactureName = Manufacture,
                        SerialNumber = SerialNumber
                    });

                }
                finally
                {
                    //Marshal.FreeHGlobal(deviceDataPointer);
                    Marshal.FreeHGlobal(queryInfoPointer);
                    Marshal.FreeHGlobal(batteryInfoPointer);
                    Marshal.FreeHGlobal(batteryStatusPointer);
                    Marshal.FreeHGlobal(batteryWaitStatusPointer);
                    Marshal.FreeHGlobal(ManufactureNamePointer);
                    Marshal.FreeHGlobal(SerialNumberPointer);
                }
                if (batteryHandle != IntPtr.Zero)
                {
                  Win32.CloseHandle(batteryHandle);
                }

                deviceInterfaceData = new Win32.SP_DEVICE_INTERFACE_DATA();
                deviceInterfaceData.CbSize = Marshal.SizeOf(deviceInterfaceData);

            }
            Win32.SetupDiDestroyDeviceInfoList(deviceHandle);
            return BatteryItem;
        }
        */


        private static bool DeviceIoControl(IntPtr deviceHandle, uint controlCode, ref uint output)
        {
            uint bytesReturned;
            uint junkInput = 0;
            bool retval = Win32.DeviceIoControl(
                deviceHandle, controlCode, ref junkInput, 0, ref output, (uint)Marshal.SizeOf(output), out bytesReturned, IntPtr.Zero);

            if (!retval)
            {
                int errorCode = Marshal.GetLastWin32Error();
                if (errorCode != 0)
                    throw Marshal.GetExceptionForHR(errorCode);
                else
                    throw new Exception(
                        "DeviceIoControl call failed but Win32 didn't catch an error.");
            }

            return retval;
        }

        private static bool DeviceIoControl(
            IntPtr deviceHandle, uint controlCode, IntPtr input, int inputSize, IntPtr output, int outputSize)
        {
            uint bytesReturned;
            bool retval = Win32.DeviceIoControl(
                deviceHandle, controlCode, input, (uint)inputSize, output, (uint)outputSize, out bytesReturned, IntPtr.Zero);

            if (!retval)
            {
                int errorCode = Marshal.GetLastWin32Error();
                if (errorCode != 0)
                    throw Marshal.GetExceptionForHR(errorCode);
                else
                    throw new Exception(
                        "DeviceIoControl call failed but Win32 didn't catch an error.");
            }

            return retval;
        }

        private static IntPtr SetupDiGetClassDevs(Guid guid, Win32.DEVICE_GET_CLASS_FLAGS flags)
        {
            IntPtr handle = Win32.SetupDiGetClassDevs(ref guid, null, IntPtr.Zero, flags);

            if (handle == IntPtr.Zero || handle.ToInt32() == -1)
            {
                int errorCode = Marshal.GetLastWin32Error();
                if (errorCode != 0)
                    throw Marshal.GetExceptionForHR(errorCode);
                else
                    throw new Exception("SetupDiGetClassDev call returned a bad handle.");
            }
            return handle;
        }

        private static bool SetupDiEnumDeviceInterfaces(
            IntPtr deviceInfoSet, Guid guid, int memberIndex, ref Win32.SP_DEVICE_INTERFACE_DATA deviceInterfaceData)
        {
            bool retval = Win32.SetupDiEnumDeviceInterfaces(
                deviceInfoSet, IntPtr.Zero, ref guid, (uint)memberIndex, ref deviceInterfaceData);

            if (!retval)
            {
                int errorCode = Marshal.GetLastWin32Error();
                if (errorCode != 0)
                {
                    if (errorCode == 259) return retval;
                        //throw new Exception("SetupDeviceInfoEnumerateDeviceInterfaces ran out of batteries to enumerate.");

                //    throw Marshal.GetExceptionForHR(errorCode);
                    throw new System.ComponentModel.Win32Exception(errorCode);
                }
                else
                    throw new Exception(
                        "SetupDeviceInfoEnumerateDeviceInterfaces call failed but Win32 didn't catch an error.");
            }
            return retval;
        }

        private static bool SetupDiDestroyDeviceInfoList(IntPtr deviceInfoSet)
        {
            bool retval = Win32.SetupDiDestroyDeviceInfoList(deviceInfoSet);

            if (!retval)
            {
                int errorCode = Marshal.GetLastWin32Error();
                if (errorCode != 0)
                    throw Marshal.GetExceptionForHR(errorCode);
                else
                    throw new Exception(
                        "SetupDiDestroyDeviceInfoList call failed but Win32 didn't catch an error.");
            }
            return retval;
        }

        private static bool SetupDiGetDeviceInterfaceDetail(
            IntPtr deviceInfoSet, ref Win32.SP_DEVICE_INTERFACE_DATA deviceInterfaceData, ref Win32.SP_DEVICE_INTERFACE_DETAIL_DATA deviceInterfaceDetailData, int deviceInterfaceDetailSize)
        {
            //int tmpSize = Marshal.SizeOf(deviceInterfaceDetailData);
            uint reqSize;
            bool retval = Win32.SetupDiGetDeviceInterfaceDetail(
                deviceInfoSet, ref deviceInterfaceData, ref deviceInterfaceDetailData, (uint)deviceInterfaceDetailSize, out reqSize, IntPtr.Zero);

            if (!retval)
            {
                int errorCode = Marshal.GetLastWin32Error();
                if (errorCode != 0)
                    throw Marshal.GetExceptionForHR(errorCode);
                else
                    throw new Exception(
                        "SetupDiGetDeviceInterfaceDetail call failed but Win32 didn't catch an error.");
            }
            return retval;
        }

        private static IntPtr CreateFile(
            string filename, FileAccess access, FileShare shareMode, FileMode creation, Win32.FILE_ATTRIBUTES flags)
        {
            IntPtr handle = Win32.CreateFile(
                filename, access, shareMode, IntPtr.Zero, creation, flags, IntPtr.Zero);

            if (handle == IntPtr.Zero || handle.ToInt32() == -1)
            {
                int errorCode = Marshal.GetLastWin32Error();
                if (errorCode != 0)
                    Marshal.ThrowExceptionForHR(errorCode);
                else
                    throw new Exception(
                        "SetupDiGetDeviceInterfaceDetail call failed but Win32 didn't catch an error.");
            }
            return handle;
        }

    }

    public static class Win32
    {
        internal static readonly Guid GUID_DEVCLASS_BATTERY = new Guid(0x72631E54, 0x78A4, 0x11D0, 0xBC, 0xF7, 0x00, 0xAA, 0x00, 0xB7, 0xB3, 0x2A);
        internal const uint IOCTL_BATTERY_QUERY_TAG = (0x00000029 << 16) | ((int)FileAccess.Read << 14) | (0x10 << 2) | (0);
        internal const uint IOCTL_BATTERY_QUERY_INFORMATION = (0x00000029 << 16) | ((int)FileAccess.Read << 14) | (0x11 << 2) | (0);
        internal const uint IOCTL_BATTERY_QUERY_STATUS = (0x00000029 << 16) | ((int)FileAccess.Read << 14) | (0x13 << 2) | (0);

        internal const int DEVICE_INTERFACE_BUFFER_SIZE = 120;


        [DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
        internal static extern IntPtr SetupDiGetClassDevs(
            ref Guid guid,
            [MarshalAs(UnmanagedType.LPTStr)] string enumerator,
            IntPtr hwnd,
            DEVICE_GET_CLASS_FLAGS flags);

        [DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
        internal static extern bool SetupDiDestroyDeviceInfoList(IntPtr deviceInfoSet);

        [DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
        internal static extern bool SetupDiEnumDeviceInterfaces(
            IntPtr hdevInfo,
            IntPtr devInfo,
            ref Guid guid,
            uint memberIndex,
            ref SP_DEVICE_INTERFACE_DATA devInterfaceData);

        [DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
        internal static extern bool SetupDiGetDeviceInterfaceDetail(
            IntPtr hdevInfo,
            ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData,
            ref SP_DEVICE_INTERFACE_DETAIL_DATA deviceInterfaceDetailData,
            uint deviceInterfaceDetailDataSize,
            out uint requiredSize,
            IntPtr deviceInfoData);

        [DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
        internal static extern bool SetupDiGetDeviceInterfaceDetail(
            IntPtr hdevInfo,
            ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData,
            IntPtr deviceInterfaceDetailData,
            uint deviceInterfaceDetailDataSize,
            out uint requiredSize,
            IntPtr deviceInfoData);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        internal static extern IntPtr CreateFile(
            string filename,
            [MarshalAs(UnmanagedType.U4)] FileAccess desiredAccess,
            [MarshalAs(UnmanagedType.U4)] FileShare shareMode,
            IntPtr securityAttributes,
            [MarshalAs(UnmanagedType.U4)] FileMode creationDisposition,
            [MarshalAs(UnmanagedType.U4)] FILE_ATTRIBUTES flags,
            IntPtr template);

        [DllImport("kernel32", SetLastError = true, CharSet = CharSet.Auto)]
        internal static extern Int32 CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        internal static extern bool DeviceIoControl(
            IntPtr handle,
            uint controlCode,
            [In] IntPtr inBuffer,
            uint inBufferSize,
            [Out] IntPtr outBuffer,
            uint outBufferSize,
            out uint bytesReturned,
            IntPtr overlapped);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        internal static extern bool DeviceIoControl(
            IntPtr handle,
            uint controlCode,
            ref uint inBuffer,
            uint inBufferSize,
            ref uint outBuffer,
            uint outBufferSize,
            out uint bytesReturned,
            IntPtr overlapped);

        [Flags]
        internal enum DEVICE_GET_CLASS_FLAGS : uint
        {
            DIGCF_DEFAULT = 0x00000001,
            DIGCF_PRESENT = 0x00000002,
            DIGCF_ALLCLASSES = 0x00000004,
            DIGCF_PROFILE = 0x00000008,
            DIGCF_DEVICEINTERFACE = 0x00000010
        }

        [Flags]
        internal enum LOCAL_MEMORY_FLAGS
        {
            LMEM_FIXED = 0x0000,
            LMEM_MOVEABLE = 0x0002,
            LMEM_NOCOMPACT = 0x0010,
            LMEM_NODISCARD = 0x0020,
            LMEM_ZEROINIT = 0x0040,
            LMEM_MODIFY = 0x0080,
            LMEM_DISCARDABLE = 0x0F00,
            LMEM_VALID_FLAGS = 0x0F72,
            LMEM_INVALID_HANDLE = 0x8000,
            LHND = (LMEM_MOVEABLE | LMEM_ZEROINIT),
            LPTR = (LMEM_FIXED | LMEM_ZEROINIT),
            NONZEROLHND = (LMEM_MOVEABLE),
            NONZEROLPTR = (LMEM_FIXED)
        }

        [Flags]
        internal enum FILE_ATTRIBUTES : uint
        {
            Readonly = 0x00000001,
            Hidden = 0x00000002,
            System = 0x00000004,
            Directory = 0x00000010,
            Archive = 0x00000020,
            Device = 0x00000040,
            Normal = 0x00000080,
            Temporary = 0x00000100,
            SparseFile = 0x00000200,
            ReparsePoint = 0x00000400,
            Compressed = 0x00000800,
            Offline = 0x00001000,
            NotContentIndexed = 0x00002000,
            Encrypted = 0x00004000,
            Write_Through = 0x80000000,
            Overlapped = 0x40000000,
            NoBuffering = 0x20000000,
            RandomAccess = 0x10000000,
            SequentialScan = 0x08000000,
            DeleteOnClose = 0x04000000,
            BackupSemantics = 0x02000000,
            PosixSemantics = 0x01000000,
            OpenReparsePoint = 0x00200000,
            OpenNoRecall = 0x00100000,
            FirstPipeInstance = 0x00080000
        }

        internal enum BATTERY_QUERY_INFORMATION_LEVEL
        {
            BatteryInformation = 0,
            BatteryGranularityInformation = 1,
            BatteryTemperature = 2,
            BatteryEstimatedTime = 3,
            BatteryDeviceName = 4,
            BatteryManufactureDate = 5,
            BatteryManufactureName = 6,
            BatteryUniqueID = 7,
            BatterySerialNumber =8
        }

        [Flags]
        public enum POWER_STATE : uint
        {
            BATTERY_POWER_ONLINE = 0x00000001,
            BATTERY_DISCHARGING = 0x00000002,
            BATTERY_CHARGING = 0x00000004,
            BATTERY_CRITICAL = 0x00000008
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        internal struct BATTERY_INFORMATION
        {
            public int Capabilities;
            public byte Technology;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] Reserved;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public byte[] Chemistry;

            public int DesignedCapacity;
            public int FullChargedCapacity;
            public int DefaultAlert1;
            public int DefaultAlert2;
            public int CriticalBias;
            public int CycleCount;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        internal struct SP_DEVICE_INTERFACE_DETAIL_DATA
        {
            public int CbSize;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
            public string DevicePath;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct SP_DEVICE_INTERFACE_DATA
        {
            public int CbSize;
            public Guid InterfaceClassGuid;
            public int Flags;
            public UIntPtr Reserved;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        internal struct BATTERY_QUERY_INFORMATION
        {
            public uint BatteryTag;
            public BATTERY_QUERY_INFORMATION_LEVEL InformationLevel;
            public int AtRate;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        internal struct BATTERY_STATUS
        {
            public POWER_STATE PowerState;
            public uint Capacity;
            public uint Voltage;
            public int Rate;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        internal struct BATTERY_WAIT_STATUS
        {
            public uint BatteryTag;
            public uint Timeout;
            public POWER_STATE PowerState;
            public uint LowCapacity;
            public uint HighCapacity;
        }
    }

}
