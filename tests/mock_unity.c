#include <windows.h>
#include <string.h>
#include "profiles.h"
static BYTE arena[0x2a1e000];
BOOL WINAPI DllMain(HINSTANCE module,DWORD reason,LPVOID reserved)
{
    if(reason==DLL_PROCESS_ATTACH){
        WCHAR image[MAX_PATH],*name,*scan;
        GetModuleFileNameW(NULL,image,MAX_PATH);name=image;
        for(scan=image;*scan;scan++)if(*scan==L'\\')name=scan+1;
        unsigned int p;int i;arena[0]=1;
        for(p=0;p<ENGINE_PROFILE_COUNT;p++)if(!lstrcmpiW(name,engine_profiles[p].exe)){
            const EngineProfile *profile=&engine_profiles[p];
            *(volatile LONG*)((BYTE*)module+profile->fps_rva)=60;
            for(i=0;i<4;i++)memcpy((BYTE*)module+profile->code[i].rva,profile->code[i].bytes,profile->code[i].length);
        }
    }
    return TRUE;
}
