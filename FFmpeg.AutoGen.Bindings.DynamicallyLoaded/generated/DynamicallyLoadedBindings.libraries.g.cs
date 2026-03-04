using System.Collections.Generic;

namespace FFmpeg.AutoGen.Bindings.DynamicallyLoaded;

public static unsafe partial class DynamicallyLoadedBindings
{
    public static Dictionary<string, int> LibraryVersionMap = new Dictionary<string, int>
    {
        {"avcodec", 62},
        {"avdevice", 62},
        {"avfilter", 11},
        {"avformat", 62},
        {"avutil", 60},
        {"libbz2", 1},
        {"libcjson", 1},
        {"libgcc_s_seh", 1},
        {"libiconv", 2},
        {"liblzma", 5},
        {"libmbedcrypto", 16},
        {"libopus", 0},
        {"libstdc++", 6},
        {"libSvtAv1Enc", 4},
        {"libvpl", 2},
        {"libvpx", 1},
        {"libwinpthread", 1},
        {"libx264", 165},
        {"libx265", 215},
        {"swresample", 6},
        {"swscale", 9},
    };
}
