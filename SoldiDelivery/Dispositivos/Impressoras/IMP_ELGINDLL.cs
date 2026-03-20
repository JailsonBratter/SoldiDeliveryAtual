using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


/// <summary>
/// Classe de acesso a DLL da impressora NF ELGIN
/// </summary>
public class IMP_ELGINDLL
{
    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtPrinterCreatorW", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtPrinterCreatorW(ref IntPtr phandle, [In()] [MarshalAs(UnmanagedType.LPTStr)] string model);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtPrinterDestroy", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtPrinterDestroy(IntPtr handle);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtPortOpenW", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtPortOpenW(IntPtr handle, [In()] [MarshalAs(UnmanagedType.LPTStr)] string ioSettings);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtPortClose", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtPortClose(IntPtr handle);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtPrintBarCodeW", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtPrintBarCodeW(IntPtr handle, int bcType, [In()] [MarshalAs(UnmanagedType.LPTStr)] string data, int width, int height, int alignment, int hriPosition);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtCutPaper", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtCutPaper(IntPtr handle, int cutMode, int distance);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtSetTextBold", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtSetTextBold(IntPtr handle, int bold);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtPrintTextW", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtPrintTextW(IntPtr handle, [In()] [MarshalAs(UnmanagedType.LPTStr)] string data, int alignment, int attribute, int textsize);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtSetTextPosition", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtSetTextPosition(IntPtr handle, int position);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtDirectIO", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtDirectIO(IntPtr handle, byte[] writeData, uint writeNum, byte[] readData, uint readNum, ref uint preadedNum);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtSetTextFont", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtSetTextFont(IntPtr handle, int font);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtPrinterInitialize", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtPrinterInitialize(IntPtr handle);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtPrintSymbolW", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtPrintSymbolW(IntPtr handle, int symbolType, [In()] [MarshalAs(UnmanagedType.LPTStr)] string symbomData, int errorLevel, int width, int height, int alignment);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtFeedLine", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtFeedLine(IntPtr handle, int lines);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtSetCharacterSet", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtSetCharacterSet(IntPtr handle, int CaracterSet);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtPrintImage", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtPrintImage(IntPtr handle, string filePath, int scaleMode);

    [DllImport(@"DLL\IMP ELGIN\HprtPrinter.dll", EntryPoint = "PrtSelectPageMode", CallingConvention = CallingConvention.Cdecl)]
    public static extern int PrtSelectPageMode(IntPtr handle);
}


