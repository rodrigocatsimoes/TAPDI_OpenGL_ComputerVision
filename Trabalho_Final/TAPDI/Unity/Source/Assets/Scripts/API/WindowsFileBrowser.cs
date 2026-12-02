using System;
using System.Runtime.InteropServices;

public class WindowsFileBrowser
{
    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    public struct OpenFileName
    {
        public int lStructSize;
        public IntPtr hwndOwner;
        public IntPtr hInstance;
        public String lpstrFilter;
        public String lpstrCustomFilter;
        public int nMaxCustFilter;
        public int nFilterIndex;
        public String lpstrFile;
        public int nMaxFile;
        public String lpstrFileTitle;
        public int nMaxFileTitle;
        public String lpstrInitialDir;
        public String lpstrTitle;
        public int Flags;
        public short nFileOffset;
        public short nFileExtension;
        public String lpstrDefExt;
        public IntPtr lCustData;
        public IntPtr lpfnHook;
        public String lpTemplateName;
        public IntPtr pvReserved;
        public int dwReserved;
        public int FlagsEx;
    }

    [DllImport("comdlg32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    private static extern bool GetOpenFileName(ref OpenFileName ofn);

    public static string OpenFile(string title, string filter)
    {
        OpenFileName ofn = new OpenFileName();
        ofn.lStructSize = Marshal.SizeOf(ofn);
        
        // Filter format: "Description\0*.extension\0"
        ofn.lpstrFilter = filter;
        
        ofn.lpstrFile = new string(new char[256]);
        ofn.nMaxFile = ofn.lpstrFile.Length;
        
        ofn.lpstrFileTitle = new string(new char[64]);
        ofn.nMaxFileTitle = ofn.lpstrFileTitle.Length;
        
        ofn.lpstrTitle = title;
        
        // Flags: ExplorerStyle | FileMustExist | PathMustExist | NoChangeDir
        ofn.Flags = 0x00080000 | 0x00001000 | 0x00000800 | 0x00000008; 

        ofn.hwndOwner = GetActiveWindow();

        if (GetOpenFileName(ref ofn))
        {
            return ofn.lpstrFile;
        }
        return null;
    }
}