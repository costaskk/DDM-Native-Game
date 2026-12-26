using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

// Reads MP3, M4A and WMA with the decoders that are part of Windows. Everything is decoded before
// it is needed, so a clip starts on its mark like any other sound. Call it off the window's thread.
static class Decoder {
    [DllImport("mfplat.dll")] static extern int MFStartup(uint version,uint flags);
    [DllImport("mfplat.dll")] static extern int MFCreateMediaType(out IntPtr type);
    [DllImport("mfreadwrite.dll",CharSet=CharSet.Unicode)] static extern int MFCreateSourceReaderFromURL(string url,IntPtr attributes,out IntPtr reader);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int SetGuid(IntPtr self,ref Guid key,ref Guid value);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int GetUint(IntPtr self,ref Guid key,out uint value);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Select(IntPtr self,uint stream,int on);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int GetType2(IntPtr self,uint stream,out IntPtr type);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int SetType2(IntPtr self,uint stream,IntPtr none,IntPtr type);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int ReadSample(IntPtr self,uint stream,uint control,out uint actual,out uint flags,out long time,out IntPtr sample);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Join(IntPtr self,out IntPtr buffer);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Lock(IntPtr self,out IntPtr data,out int most,out int size);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] delegate int Unlock(IntPtr self);
    static T At<T>(IntPtr self,int slot) where T:class{return (T)(object)Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(Marshal.ReadIntPtr(self),slot*IntPtr.Size),typeof(T));}
    static void Free(ref IntPtr p){if(p!=IntPtr.Zero)Marshal.Release(p);p=IntPtr.Zero;}
    static Guid major=new Guid("48eba18e-f8c9-4687-bf11-0a74c9f96a8f"),minor=new Guid("f7e34c9a-42e8-4714-b74b-cb29d72c35e5"),
        audio=new Guid("73647561-0000-0010-8000-00aa00389b71"),pcm=new Guid("00000001-0000-0010-8000-00aa00389b71"),
        channels=new Guid("37e48bf5-645e-4c5b-89de-ada9e29b696a"),speed=new Guid("5faeeae7-0290-4c31-9e8a-c534f68d9dba"),depth=new Guid("f2deb57f-40fa-4764-aa33-ed4f2d1ff669");
    const uint First=0xFFFFFFFD,All=0xFFFFFFFE;
    // One channel of samples, or null when Windows cannot read the file.
    public static float[] Read(string path,double seconds,out int rate){
        rate=0;IntPtr reader=IntPtr.Zero,want=IntPtr.Zero,got=IntPtr.Zero;
        try{
            if(MFStartup(0x20070,1)<0||MFCreateSourceReaderFromURL(Path.GetFullPath(path),IntPtr.Zero,out reader)<0)return null;
            At<Select>(reader,4)(reader,All,0);if(At<Select>(reader,4)(reader,First,1)<0||MFCreateMediaType(out want)<0)return null;
            var set=At<SetGuid>(want,24);set(want,ref major,ref audio);set(want,ref minor,ref pcm);
            if(At<SetType2>(reader,7)(reader,First,IntPtr.Zero,want)<0||At<GetType2>(reader,6)(reader,First,out got)<0)return null;
            uint ch,hz,bits;var get=At<GetUint>(got,7);if(get(got,ref channels,out ch)<0||get(got,ref speed,out hz)<0||get(got,ref depth,out bits)<0||ch<1||ch>8||hz<4000||hz>384000||bits!=16)return null;
            var all=new List<float>();int most=(int)(seconds*hz);var read=At<ReadSample>(reader,9);
            while(all.Count<most){
                uint which,flags;long time;IntPtr sample,buffer=IntPtr.Zero;if(read(reader,First,0,out which,out flags,out time,out sample)<0)break;
                try{
                    if(sample!=IntPtr.Zero&&At<Join>(sample,41)(sample,out buffer)>=0){
                        IntPtr data;int room,size;if(At<Lock>(buffer,3)(buffer,out data,out room,out size)<0)break;
                        var part=new short[size/2];Marshal.Copy(data,part,0,part.Length);At<Unlock>(buffer,4)(buffer);
                        for(int i=0;i+ch<=part.Length;i+=(int)ch){double sum=0;for(int c=0;c<ch;c++)sum+=part[i+c];all.Add((float)(sum/ch/32768));}
                    }
                }finally{Free(ref buffer);Free(ref sample);}
                if((flags&3)!=0)break; // an error, or the end
            }
            rate=(int)hz;return all.ToArray();
        }
        // Some editions of Windows come without these decoders.
        catch(DllNotFoundException){return null;}catch(EntryPointNotFoundException){return null;}
        finally{Free(ref got);Free(ref want);Free(ref reader);}
    }
}
